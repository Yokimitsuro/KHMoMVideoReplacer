# KH MoM Video Replacer - Usage Guide

## 🎮 For Users

### Quick Start

1. **Download** the latest release (`KHMoMVideoReplacer.exe`)
2. **Double-click** to launch the application
3. **Follow the 3 steps** in the GUI:
   - Select your game bundle file
   - Select your replacement video
   - Click "Replace Video"
4. **Copy** the modified bundle to your game directory

### Video Format Requirements

Your video **MUST** meet these requirements:
- ✅ **Resolution**: 1920x1080
- ✅ **Frame Rate**: 30 FPS (exactly, not 29.97)
- ✅ **Video Codec**: H.264 (baseline profile recommended)
- ✅ **Audio Codec**: AAC
- ✅ **Container**: MP4

### Converting Videos

Use **ffmpeg** to convert any video to the correct format:

```bash
ffmpeg -i your_video.mp4 -c:v libx264 -profile:v baseline -level 3.0 -pix_fmt yuv420p -r 30 -s 1920x1080 -c:a aac -b:a 192k -movflags +faststart output.mp4
```

### Installing Modified Bundles

1. Locate your game directory:
   ```
   Steam\steamapps\common\KINGDOM HEARTS Melody of Memory\
   KINGDOM HEARTS Melody of Memory_Data\StreamingAssets\
   AssetBundles\world\languagecommon\memorymovie\
   ```

2. **Backup** the original bundle file

3. **Copy** your modified bundle (e.g., `memorialstory0000000_modified`)

4. **Rename** it to match the original (e.g., `memorialstory0000000`)

5. Launch the game and enjoy!

## 🛠️ For Developers

### Building the Application

**Prerequisites:**
- .NET 8.0 SDK
- Visual Studio 2022 or VS Code (optional)

**Build Commands:**

```bash
# Debug build
dotnet build -c Debug

# Release build
dotnet build -c Release

# Publish standalone (Windows)
dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true

# Publish standalone (Linux)
dotnet publish -c Release -r linux-x64 --self-contained true -p:PublishSingleFile=true

# Publish standalone (macOS)
dotnet publish -c Release -r osx-x64 --self-contained true -p:PublishSingleFile=true
```

### Project Structure

```
KHMoMVideoReplacer/
├── App.axaml              # Application definition
├── App.axaml.cs           # Application code-behind
├── MainWindow.axaml       # Main window UI (Avalonia XAML)
├── MainWindow.axaml.cs    # Main window logic
├── Program.cs             # Entry point
├── app.manifest           # Windows manifest
├── KHMoMVideoReplacer.csproj  # Project file
└── README.md              # Documentation
```

### How It Works

1. **Loads** the Unity bundle file using AssetsTools.NET
2. **Finds** the VideoClip asset inside the bundle
3. **Reads** your replacement video file
4. **Modifies** the VideoClip metadata:
   - Sets `m_FrameCount` to 99999 (unlimited)
   - Updates `m_Size` to match your video
   - Keeps `m_Offset` at 0
5. **Replaces** the `.resource` file inside the bundle
6. **Writes** the modified bundle to disk

### Dependencies

- **AssetsTools.NET**: For Unity asset manipulation
- **Avalonia UI**: Cross-platform UI framework
- **.NET 8.0**: Runtime platform

### Customization

To modify the UI:
1. Edit `MainWindow.axaml` for layout changes
2. Edit `MainWindow.axaml.cs` for logic changes
3. Rebuild the project

To change the video processing logic:
1. Locate the `ReplaceVideo` method in `MainWindow.axaml.cs`
2. Modify the asset manipulation code
3. Test thoroughly before distribution

## ❓ Troubleshooting

### Black Screen in Game

**Problem**: Video replaced but game shows black screen

**Solutions**:
- ✅ Verify video is exactly 1920x1080
- ✅ Confirm frame rate is 30fps (not 29.97)
- ✅ Use H.264 baseline profile
- ✅ Make sure audio codec is AAC

### Application Won't Start

**Problem**: Double-clicking exe does nothing

**Solutions**:
- ✅ Install .NET 8.0 Runtime (if using framework-dependent build)
- ✅ Run as administrator
- ✅ Check Windows Defender isn't blocking it

### "Could Not Find Bundle"

**Problem**: Error when selecting bundle file

**Solutions**:
- ✅ Make sure you selected the correct file
- ✅ Bundle must not be in use by another program
- ✅ Check file permissions

### "Failed to Replace Video"

**Problem**: Error during processing

**Solutions**:
- ✅ Ensure you have write permissions
- ✅ Close any programs that might be using the files
- ✅ Check available disk space
- ✅ Make sure video file is valid (not corrupted)

## 📝 Credits

- **Developer**: Yokimitsuro
- **AssetsTools.NET**: nesrak1
- **Avalonia UI**: AvaloniaUI team

## 📜 License

This tool is provided as-is for modding purposes.
Always respect game copyrights and terms of service.
