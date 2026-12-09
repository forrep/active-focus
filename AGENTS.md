# ActiveFocus development guide

ActiveFocus is a Windows 11 notification-area utility built with C#, .NET 10, and WinForms. The app is in `src/ActiveFocus`.

## Build and verify

Run these commands from the repository root on Windows with the .NET 10 SDK:

```powershell
dotnet build src/ActiveFocus/ActiveFocus.csproj
dotnet test ActiveFocus.slnx
dotnet run --project src/ActiveFocus/ActiveFocus.csproj
```

If a running instance locks the build output, use a separate output directory such as `out/build-check`. For changes to the overlay or settings UI, check the affected behavior on Windows 11. Use a separate build output when doing so would avoid interrupting an existing session.

## App behavior

- `GlowApp.cs` manages focus detection, the click-through Top Glow overlay, and the tray menu. Keep the overlay from taking keyboard focus or intercepting mouse input.
- `SettingsDialog.cs` implements the settings UI. **Apply** saves without closing, **Save** saves and closes, and **Cancel** discards edits made since the last apply.
- `Settings.cs` owns defaults, validation, and persistence. Settings live in `%LOCALAPPDATA%\ActiveFocus\settings.json`. Keep defaults, validation, the settings UI, and both READMEs aligned when changing a setting.

## Documentation and releases

- Keep user-facing instructions in `README.md` and `README.ja.md` in sync.
- Set the release version in `src/ActiveFocus/ActiveFocus.csproj` using `major.minor.patch`. After committing, use `scripts/New-ReleaseTag.ps1` to derive an annotated `v<Version>` tag from the current commit. The script prints the local tag.
- Use the publish command in the README to reproduce the self-contained Windows x64 package locally. Keep `LICENSE` alongside the executable in the ZIP.
- The workflow in `.github/workflows/build.yml` builds on pushes to `main`, pull requests, and manual runs. A push of a `v*` tag also creates a GitHub Release when the build succeeds.
