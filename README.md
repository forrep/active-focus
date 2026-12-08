# ActiveFocus

English | [日本語](README.ja.md)

**See which window is active in Windows 11.**

ActiveFocus is a free, open-source desktop utility for Windows 11 that makes the active window easier to spot with a glow along its top edge. On a multi-monitor setup, it can also highlight the display containing the active window.

**[Download ActiveFocus for Windows 11 (x64)](https://github.com/forrep/active-focus/releases/latest)**

![The blue ActiveFocus glow follows keyboard focus as it switches between File Explorer and VS Code](docs/images/active-window-glow.webp)

## Spot the active window at a glance

Windows 11 can make it hard to tell which window has focus, especially when several are open side by side. ActiveFocus highlights the top of the active window so you can see where your next keystroke will go.

## Highlight options

- **Top glow** highlights the top edge of the window.
- **Full border** outlines all four edges of the window.
- **Active monitor** highlights the display containing the active window.

## Download and run

1. Open the [latest release](https://github.com/forrep/active-focus/releases/latest). Under **Assets**, download **`ActiveFocus-win-x64.zip`**.
2. Right-click the downloaded ZIP in File Explorer, choose **Extract All…**, and open the extracted folder.
3. Double-click **`ActiveFocus.exe`**. Right-click its icon in the taskbar notification area for **Settings…**, **Pause**, or **Exit**. If the icon is hidden, open the taskbar’s hidden icons menu.

To remove ActiveFocus, choose **Exit** and delete the extracted folder. To remove its saved settings and logs as well, delete `%LOCALAPPDATA%\ActiveFocus`.

## Settings

Right-click the tray icon and choose **Settings…**.

- **Apply** saves and applies your changes while keeping the dialog open.
- **Save** saves and applies your changes, then closes the dialog.
- **Cancel** discards edits made since the last Apply.

ActiveFocus creates `%LOCALAPPDATA%\ActiveFocus\settings.json` on first run. To edit it manually, open `%LOCALAPPDATA%\ActiveFocus` in File Explorer and restart ActiveFocus after editing.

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

Enter one name per line. Matching ignores case. An exact match in either list suppresses the highlight in both Active window and Active monitor modes.

Open **Foreground history…** in the **Exclusions** group to see which windows were recently in the foreground. Use the process names or window classes shown there to set up exclusions.

Turn on **Log focus changes** to record focus changes in `%LOCALAPPDATA%\ActiveFocus\activefocus.log`.

## Requirements, privacy, and limitations

- **Windows 11 (x64).** The portable ZIP includes the .NET runtime and runs without an installer or administrator rights. You start ActiveFocus manually.
- **Offline use.** Once downloaded, ActiveFocus works offline. The app sends no telemetry or personal data. Settings, session history, and optional focus logs are handled locally.
- **Unsigned download.** The release workflow does not sign the executable, so Windows may show a [Microsoft Defender SmartScreen warning](https://learn.microsoft.com/windows/apps/package-and-deploy/smartscreen-reputation). For an optional integrity check, download `ActiveFocus-win-x64.zip.sha256` from the same release and compare it with the output of `Get-FileHash .\ActiveFocus-win-x64.zip -Algorithm SHA256` in PowerShell.
- **Experimental.** Mixed-DPI displays and interactions with Windows shell surfaces such as Start and notifications still need broader testing.

## Build and test from source

Install the .NET 10 SDK on Windows and run these commands from the repository root:

```powershell
dotnet run --project src/ActiveFocus/ActiveFocus.csproj
dotnet test ActiveFocus.slnx --configuration Release
```

### Build the distribution package

```powershell
dotnet publish src/ActiveFocus/ActiveFocus.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -p:DebugType=None -p:DebugSymbols=false -o out/publish
```

Package the publish directory as a ZIP with `ActiveFocus.exe` and `LICENSE`. .NET may extract native runtime components at startup. Keep trimming disabled for this WinForms app.

## GitHub Actions

On pushes to `main`, pull requests, and manual runs, the workflow runs the tests on Windows before building the package. Artifacts are downloadable from the **Actions** tab. Pushing a `v*` tag creates a GitHub Release with the ZIP and its SHA-256 checksum if the build succeeds and the release job has permission to write repository contents.

### Tag a release

Update `<Version>` in [ActiveFocus.csproj](src/ActiveFocus/ActiveFocus.csproj) using `major.minor.patch` and merge the release changes into `main`. With the release commit checked out, run this from the repository root:

```powershell
$tag = powershell.exe -NoProfile -ExecutionPolicy RemoteSigned -File .\scripts\New-ReleaseTag.ps1
```

The script reads the committed version and creates an annotated tag on the current commit. When ready to publish, push it with `git push origin $tag`.

## Feedback and license

Report bugs or share suggestions in [GitHub Issues](https://github.com/forrep/active-focus/issues). For display issues, include your Windows version, monitor layout, and scaling settings.

ActiveFocus is licensed under the [MIT License](LICENSE).
