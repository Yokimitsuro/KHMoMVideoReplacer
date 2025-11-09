@echo off
echo ========================================
echo Publishing KH MoM Video Replacer
echo ========================================
echo.

echo Building standalone executable...
dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true

echo.
echo ========================================
echo Build complete!
echo.
echo Executable location:
echo bin\Release\net8.0\win-x64\publish\KHMoMVideoReplacer.exe
echo.
echo You can distribute this single .exe file
echo ========================================
pause
