# Kingdom Hearts: Melody of Memory - Video Replacer

A standalone GUI tool for replacing videos in Kingdom Hearts: Melody of Memory bundles.

**Developed by Yokimitsuro**

## ✨ Features

- **🖥️ User-friendly GUI** - No command line required
- **🎯 Simple 3-step process** - Select bundle, select video, replace
- **📦 Standalone** - No need to install UABEA
- **✅ Automatic processing** - Handles all technical details automatically
- **⚡ Fast** - Processes bundles in seconds

## ⚠️ Prerequisites

**IMPORTANT**: Before using this tool, you must decrypt your game files first.

Kingdom Hearts: Melody of Memory uses encrypted asset bundles.

The tool will **NOT work** with encrypted bundles.

## 🚀 How to Use

1. **Launch the application** - Double-click `KHMoMVideoReplacer.exe`

2. **Select Bundle File** - Click "Browse" and choose your **decrypted** game bundle file
   - Example: `memorialstory0000000` (must be decrypted first)

3. **Select Video File** - Click "Browse" and choose your replacement video
   - Must be `.mp4` format
   - **Requirements**: 1920x1080 resolution, 30fps, H.264 codec

4. **Click "Replace Video"** - The tool will automatically:
   - Update frame count to unlimited (99999)
   - Update video size
   - Replace the .resource file with your video
   - Save the modified bundle

5. **Install** - Copy the modified bundle to your game directory:
   ```
   KINGDOM HEARTS Melody of Memory_Data\
   StreamingAssets\AssetBundles\world\
   languagecommon\memorymovie\
   ```

## 📋 Video Requirements

Your replacement video must meet these specifications:

- **Resolution**: 1920x1080 (Full HD)
- **Frame Rate**: 30 FPS
- **Video Codec**: H.264 (baseline profile)
- **Audio Codec**: AAC
- **Container**: MP4

### Converting Videos with ffmpeg

If your video doesn't meet the requirements, convert it:

```bash
ffmpeg -i input.mp4 -c:v libx264 -profile:v baseline -level 3.0 -pix_fmt yuv420p -r 30 -s 1920x1080 -c:a aac -b:a 192k -movflags +faststart output.mp4
```

## 🏗️ Building from Source

### Prerequisites

- .NET 8.0 SDK
- Windows, macOS, or Linux

### Build Steps

```bash
cd KHMoMVideoReplacer
dotnet build -c Release
```

The executable will be in:
```
bin\Release\net8.0\KHMoMVideoReplacer.exe
```

### Publish (Single File)

To create a single standalone executable:

```bash
dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true
```

## ⚠️ Important Notes

- **Always backup original files** before replacing them
- The tool creates a new file with `_modified` suffix - original is not touched
- If the game shows a black screen:
  - Check video format (must be H.264 baseline)
  - Verify resolution (must be 1920x1080)
  - Confirm frame rate (must be exactly 30fps)

## 🛠️ Technical Details

This tool:
- Uses AssetsTools.NET for bundle manipulation
- Built with Avalonia UI for cross-platform support
- Automatically sets `m_FrameCount` to 99999 for unlimited video length
- Replaces the `.resource` file inside the bundle
- Preserves all other bundle data

## 📝 Credits

- **Developer**: Yokimitsuro
- **Based on**: AssetsTools.NET by nesrak1
- **UI Framework**: Avalonia UI

## 🤝 Support

If you encounter issues:
1. Verify your video meets all requirements
2. Check that the bundle file is valid
3. Make sure you have write permissions in the output directory

## 📜 License

This tool is provided as-is for modding purposes.
