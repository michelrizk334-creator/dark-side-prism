# Dark Side Prism — Windows screensaver

For Windows 10/11 x64. Uses the built-in Microsoft Edge WebView2 runtime (normally installed on Windows 11). No wallpaper app required.

## Download and install

1. Open [GitHub Actions](https://github.com/michelrizk334-creator/dark-side-prism/actions/workflows/screensaver.yml).
2. Open a successful **Build Windows screensaver** run and download the **DarkSidePrism-Windows-x64** artifact (GitHub may require sign-in).
3. Extract the whole ZIP into a permanent folder, such as Documents/DarkSidePrism. Keep all DLLs and configuration files beside the .scr; do not run it inside the ZIP.
4. Right-click DarkSidePrism.scr, choose Test (on Windows 11, Show more options first). Move the mouse or press a key to exit.
5. Right-click the same file and choose Install. In Windows Screen Saver Settings, choose the idle delay and check **On resume, display logon screen** if desired. Click Apply.
6. To remove it, select None in Screen Saver Settings before deleting the folder.

Windows may warn about an unsigned downloaded executable. Review the source and build it yourself if you prefer. This project does not replace the Windows lock screen or handle your password; Windows handles locking and authentication.

## Build from source

On a Windows x64 computer with a .NET SDK and the .NET Framework 4.8 developer pack, clone the repository and run the following from its root in PowerShell:

```powershell
& .\screensaver\build.ps1
```

The output is in screensaver/out. Keep the entire output folder together.

The build embeds the current index.html, including the ASCII animation, optical illusions and rolling source code. No network connection is needed for rendering. To update the artwork, download a new build or rebuild after a website change. The website and screensaver are separate deployments.

The screensaver uses /s for full screen, /p for Windows preview and /c for configuration information. It is designed to exit on user input. Reduced-motion preferences are respected. If WebView2 is missing, install Microsoft's official runtime: https://developer.microsoft.com/microsoft-edge/webview2/

## Validation

The automated job compiles the project; it does not test Windows idle activation, multi-monitor rendering, or password-protected resume. Those require testing on a real Windows desktop.
