using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Platform.Storage;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using AssetsTools.NET;
using AssetsTools.NET.Extra;

namespace KHMoMVideoReplacer;

public partial class MainWindow : Window
{
    private string? _bundlePath;
    private string? _videoPath;
    private string? _outputPath;

    public MainWindow()
    {
        InitializeComponent();
    }

    private async void BrowseBundleClick(object? sender, RoutedEventArgs e)
    {
        var files = await StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
        {
            Title = "Select Bundle File",
            AllowMultiple = false,
            FileTypeFilter = new[]
            {
                new FilePickerFileType("All Files") { Patterns = new[] { "*" } }
            }
        });

        if (files.Count > 0)
        {
            _bundlePath = files[0].Path.LocalPath;
            BundlePathTextBox.Text = _bundlePath;
            
            // Auto-set output path
            if (string.IsNullOrEmpty(_outputPath))
            {
                string dir = Path.GetDirectoryName(_bundlePath) ?? "";
                string name = Path.GetFileNameWithoutExtension(_bundlePath);
                _outputPath = Path.Combine(dir, name + "_modified");
                OutputPathTextBox.Text = _outputPath;
            }
            
            UpdateReplaceButtonState();
        }
    }

    private async void BrowseVideoClick(object? sender, RoutedEventArgs e)
    {
        var files = await StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
        {
            Title = "Select Video File",
            AllowMultiple = false,
            FileTypeFilter = new[]
            {
                new FilePickerFileType("Video Files") { Patterns = new[] { "*.mp4", "*.webm" } },
                new FilePickerFileType("All Files") { Patterns = new[] { "*" } }
            }
        });

        if (files.Count > 0)
        {
            _videoPath = files[0].Path.LocalPath;
            VideoPathTextBox.Text = _videoPath;
            UpdateReplaceButtonState();
        }
    }

    private async void BrowseOutputClick(object? sender, RoutedEventArgs e)
    {
        var file = await StorageProvider.SaveFilePickerAsync(new FilePickerSaveOptions
        {
            Title = "Save Modified Bundle As",
            SuggestedFileName = _bundlePath != null ? 
                Path.GetFileNameWithoutExtension(_bundlePath) + "_modified" : 
                "bundle_modified"
        });

        if (file != null)
        {
            _outputPath = file.Path.LocalPath;
            OutputPathTextBox.Text = _outputPath;
        }
    }

    private void UpdateReplaceButtonState()
    {
        ReplaceButton.IsEnabled = !string.IsNullOrEmpty(_bundlePath) && 
                                   !string.IsNullOrEmpty(_videoPath);
    }

    private async void ReplaceVideoClick(object? sender, RoutedEventArgs e)
    {
        if (string.IsNullOrEmpty(_bundlePath) || string.IsNullOrEmpty(_videoPath))
            return;

        // Disable button and show progress
        ReplaceButton.IsEnabled = false;
        StatusSection.IsVisible = false;
        ProgressSection.IsVisible = true;
        ProgressText.Text = "Processing bundle...";

        try
        {
            await Task.Run(() => ReplaceVideo(_bundlePath, _videoPath, _outputPath!));

            // Success
            ProgressSection.IsVisible = false;
            StatusSection.IsVisible = true;
            StatusTitle.Text = "✓ Success!";
            StatusMessage.Text = $"Video replaced successfully!\n\n" +
                                $"Modified bundle saved to:\n{_outputPath}\n\n" +
                                $"You can now copy this file to your game directory.";
        }
        catch (Exception ex)
        {
            // Error
            ProgressSection.IsVisible = false;
            StatusSection.IsVisible = true;
            StatusTitle.Text = "✗ Error";
            StatusMessage.Text = $"Failed to replace video:\n\n{ex.Message}";
        }
        finally
        {
            ReplaceButton.IsEnabled = true;
        }
    }

    private void ReplaceVideo(string bundlePath, string videoPath, string outputPath)
    {
        AssetsManager am = new AssetsManager();
        BundleFileInstance bundleInst = am.LoadBundleFile(bundlePath);
        AssetBundleFile bundle = bundleInst.file;

        // Find the assets file and .resource file in the bundle
        string assetsFileName = "";
        string resourceFileName = "";
        
        foreach (var dirInfo in bundle.BlockAndDirInfo.DirectoryInfos)
        {
            string name = dirInfo.Name;
            if (!name.EndsWith(".resource") && !name.EndsWith(".resS"))
            {
                assetsFileName = name;
            }
            else
            {
                resourceFileName = name;
            }
        }

        if (string.IsNullOrEmpty(assetsFileName))
            throw new Exception("Could not find assets file in bundle");

        if (string.IsNullOrEmpty(resourceFileName))
            throw new Exception("Could not find .resource file in bundle");

        // Load the assets file from the bundle
        AssetsFileInstance afileInst = am.LoadAssetsFileFromBundle(bundleInst, 0);
        AssetsFile afile = afileInst.file;

        // Find the VideoClip asset
        AssetFileInfo? videoClipInfo = null;
        foreach (var assetInfo in afile.GetAssetsOfType(AssetClassID.VideoClip))
        {
            videoClipInfo = assetInfo;
            break;
        }

        if (videoClipInfo == null)
            throw new Exception("Could not find VideoClip in bundle");

        // Read the VideoClip data
        AssetTypeValueField baseField = am.GetBaseField(afileInst, videoClipInfo);
        
        // Read the new video file
        byte[] videoData = File.ReadAllBytes(videoPath);

        // Modify the VideoClip
        baseField["m_FrameCount"].AsULong = 99999; // Unlimited frames
        baseField["m_ExternalResources"]["m_Size"].AsULong = (ulong)videoData.Length;
        baseField["m_ExternalResources"]["m_Offset"].AsULong = 0;

        // Create replacers
        List<BundleReplacer> bundleReplacers = new List<BundleReplacer>();

        // 1. Replace the VideoClip asset in the assets file
        byte[] modifiedAssetData = baseField.WriteToByteArray();
        var assetReplacer = new AssetsReplacerFromMemory(
            videoClipInfo.PathId,
            videoClipInfo.TypeId,
            0xFFFF,
            modifiedAssetData
        );

        // Write modified assets file to memory
        MemoryStream assetsStream = new MemoryStream();
        AssetsFileWriter assetsWriter = new AssetsFileWriter(assetsStream);
        afile.Write(assetsWriter, 0, new List<AssetsReplacer> { assetReplacer });
        assetsStream.Position = 0;

        // 2. Replace the assets file in the bundle
        bundleReplacers.Add(new BundleReplacerFromStream(
            assetsFileName,
            assetsFileName,
            true,
            assetsStream,
            0,
            assetsStream.Length
        ));

        // 3. Replace the .resource file in the bundle with the new video
        MemoryStream videoStream = new MemoryStream(videoData);
        bundleReplacers.Add(new BundleReplacerFromStream(
            resourceFileName,
            resourceFileName,
            true,
            videoStream,
            0,
            videoData.Length
        ));

        // Save the modified bundle
        using (FileStream fs = File.Open(outputPath, FileMode.Create))
        using (AssetsFileWriter writer = new AssetsFileWriter(fs))
        {
            bundle.Write(writer, bundleReplacers);
        }
    }
}
