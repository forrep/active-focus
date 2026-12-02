# ActiveFocus

ActiveFocus is a Windows 11 tray utility that shows which window has keyboard focus. It highlights the active window or monitor with a click-through overlay. The self-contained build runs without administrator rights or a separate .NET runtime installation.

## Run ActiveFocus

Extract the Windows x64 ZIP and run `ActiveFocus.exe`. Right-click the notification area icon to open Settings, pause, or exit.

## Build and run (Windows)

Install the .NET 10 SDK, then from the repository root:

```powershell
dotnet run --project src/ActiveFocus/ActiveFocus.csproj
```

## Publish

```powershell
dotnet publish src/ActiveFocus/ActiveFocus.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -p:DebugType=None -p:DebugSymbols=false -o out/publish
```

Distribute the publish directory as a ZIP (exe and LICENSE). Native runtime components may be extracted by .NET when the exe starts. No separate runtime installation is needed. Do not enable trimming for this WinForms app.

## Settings

ActiveFocus creates `%LOCALAPPDATA%\ActiveFocus\settings.json` on first run. Right-click the tray icon and choose **Settings…**. **Apply** stores and applies your changes while keeping the dialog open. **Save** also closes the dialog. **Cancel** discards edits made since the last Apply. To edit the JSON manually, open `%LOCALAPPDATA%\ActiveFocus` in File Explorer and restart ActiveFocus after editing. The same location is used with `dotnet run`. The initial defaults are Window / Glow / blue / 20 px / 70% / 0 ms delay / 200 ms fade. Enable TraceFocus to record process names, HWNDs and classes (not window titles). Errors and optional traces are written locally to `%LOCALAPPDATA%\ActiveFocus\activefocus.log`. Logging is best effort; old logs rotate at about 2 MB.

## GitHub Actions

Push this directory's contents to a repository with a main branch. The workflow builds on Windows for pushes, pull requests and manual runs. Artifacts are downloadable from Actions. Pushing a tag such as v0.1.0 creates a GitHub Release with the ZIP and its SHA-256 checksum, subject to repository policy allowing the workflow's release job to write contents. The initial binary is unsigned.

## Limitations

ActiveFocus is experimental. Mixed-DPI displays and interactions with Windows shell surfaces such as Start and notifications still need broader testing. No startup installer is included.

## License

ActiveFocus is licensed under the [MIT License](LICENSE).
