# ActiveFocus

English | [日本語](README.ja.md)

ActiveFocus is a Windows 11 tray utility that shows which window has keyboard focus. It highlights the active window or monitor with a click-through overlay. The self-contained build runs without administrator rights or a separate .NET runtime installation.

![File Explorer with a blue ActiveFocus glow along the top edge of the active window](docs/images/active-window-glow.png)

## Run ActiveFocus

1. Open the repository’s **Releases** page on GitHub and select the latest release.
2. Under **Assets**, download `ActiveFocus-win-x64.zip`. The optional `ActiveFocus-win-x64.zip.sha256` file contains the checksum for verifying the download.
3. Extract the ZIP and run `ActiveFocus.exe`. Right-click the notification area icon to open Settings, pause, or exit.

The highlight hides while you drag or resize the active window or use an app in full-screen mode. It reappears when you finish or exit full screen.

## Build and run (Windows)

Install the .NET 10 SDK, then from the repository root:

```powershell
dotnet run --project src/ActiveFocus/ActiveFocus.csproj
```

## Run tests (Windows)

From the repository root, run the automated tests with the .NET 10 SDK:

```powershell
dotnet test ActiveFocus.slnx --configuration Release
```

## Publish

```powershell
dotnet publish src/ActiveFocus/ActiveFocus.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -p:DebugType=None -p:DebugSymbols=false -o out/publish
```

Distribute the publish directory as a ZIP (exe and LICENSE). Native runtime components may be extracted by .NET when the exe starts. No separate runtime installation is needed. Do not enable trimming for this WinForms app.

## Settings

ActiveFocus creates `%LOCALAPPDATA%\ActiveFocus\settings.json` on first run. Right-click the tray icon and choose **Settings…**. **Apply** stores and applies your changes while keeping the dialog open. **Save** also closes the dialog. **Cancel** discards edits made since the last Apply. To edit the JSON manually, open `%LOCALAPPDATA%\ActiveFocus` in File Explorer and restart ActiveFocus after editing. The same location is used with `dotnet run`.

| Setting | JSON key | Default | Description |
| --- | --- | --- | --- |
| **Highlight** | `Mode` | Active window | Active window (`Window`) highlights the focused window. Active monitor (`Monitor`) highlights the monitor containing it. |
| **Style** | `Style` | Top glow | Top glow (`Glow`) draws a fading band along the top edge. Full border (`Border`) draws a solid outline around all four edges. |
| **Color** | `Color` | `#397BFF` | Highlight color. Choose it with the color picker or enter a `#RRGGBB` value in JSON. |
| **Thickness (px)** | `Thickness` | 20 px | Height of the glow band or width of the border. Range 1–60 px. |
| **Glow opacity (%)** | `Opacity` | 70% | Maximum opacity of the glow. Range 1–100%. Applies to Top glow. |
| **Polling interval (ms)** | `Interval` | 100 ms | How often ActiveFocus checks for changes while the highlight is stable. Range 50–1,000 ms. Shorter intervals check more frequently. |
| **Glow corner radius (−1 for auto)** | `CornerRadius` | `-1` (auto) | Rounds the glow to match the active window’s top corners. Use `-1` for automatic detection, `0` for square corners, or `1`–`40` for a custom radius at 100% scaling. Applies when using Top glow with Active window. |
| **Focus delay (ms)** | `FocusDelay` | 0 ms | How long a newly detected target must remain active before highlighting begins. Range 0–2,000 ms. `0` adds no delay after detection. |
| **Glow fade-in (ms)** | `FadeIn` | 200 ms | Time for the glow to reach its configured opacity. Range 0–2,000 ms. `0` disables the fade-in. Applies to Top glow. |
| **Process names** | `ExcludedProcesses` | Empty | Exact process names as shown in Foreground history, without `.exe`. |
| **Window classes** | `ExcludedClasses` | Empty | Exact window class names as shown in Foreground history. |
| **Log focus changes** | `TraceFocus` | Off | Records process names, window handles (HWNDs), and window classes in the local log. Window titles are omitted. |

Enter one name per line. Matching ignores case. A match in either list suppresses the highlight in both Active window and Active monitor modes. Save or Apply to activate the rules.

Open **Foreground history…** in the **Exclusions** group to see the latest 100 detected foreground changes, newest first. The list updates live, including while highlighting is paused, and shows the time, process, window class, and HWND. History is kept in memory for the current session and works with **Log focus changes** turned off. Enable **Always on top** to keep the history visible while switching apps. Select individual cells and press **Ctrl+C** to copy them.

Errors and optional focus traces are written to `%LOCALAPPDATA%\ActiveFocus\activefocus.log`. The log rotates at about 2 MB.

## GitHub Actions

Push this directory's contents to a repository with a main branch. On Windows, the workflow runs the tests before building the package for pushes, pull requests, and manual runs. Artifacts are downloadable from Actions. Pushing a tag such as v0.1.0 creates a GitHub Release with the ZIP and its SHA-256 checksum, subject to repository policy allowing the workflow's release job to write contents. The initial binary is unsigned.

### Tag a release

Update `<Version>` in [ActiveFocus.csproj](src/ActiveFocus/ActiveFocus.csproj) using `major.minor.patch` and commit the release changes. From the repository root, run:

```powershell
$tag = powershell.exe -NoProfile -ExecutionPolicy RemoteSigned -File .\scripts\New-ReleaseTag.ps1
```

The script reads the committed version and creates an annotated tag (for example, `v0.1.0`) on the current commit. When ready to publish, push `main` and then push the tag with `git push origin $tag`.

## Limitations

ActiveFocus is experimental. Mixed-DPI displays and interactions with Windows shell surfaces such as Start and notifications still need broader testing. No startup installer is included.

## License

ActiveFocus is licensed under the [MIT License](LICENSE).
