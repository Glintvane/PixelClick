# PixelClick

[Русский](README.md) · [Download](https://github.com/Glintvane/PixelClick/releases/tag/v1.2.0)

Three pixel-art cursor themes for Windows 10 and 11: **Retro**, **Garland**, and **Frost**. Each theme has 17 standard Windows pointers. The optional PixelClick app adds a squeeze on click, a grab on drag, and a bounce on release.

Version 1.2.0 has not yet been tested on Windows 11.

![PixelClick: Retro, Garland and Frost in action](media/promo.en.gif)

<details>
<summary>Cover image</summary>

![Retro, Garland, and Frost cursor themes](preview.en.png)

</details>

Cursor feedback recovers after wake, unlock, display changes, or a temporary error. A manual pause stays in effect.

## Install without running an app

1. Download [PixelClick-Cursors-Only.zip](https://github.com/Glintvane/PixelClick/releases/download/v1.0.0/PixelClick-Cursors-Only.zip). It contains 51 Windows cursor files and an English text guide. No installer, executables, or scripts.
2. Extract it to a folder you want to keep. Press **Win + R**, type `main.cpl`, press **Enter**, and open **Pointers**.
3. If you've customized your pointers, use **Save As…** to keep your current scheme. Select a pointer role, choose **Browse…**, and select the corresponding file from one theme folder. Start with **Normal Select → Arrow.ani** and **Link Select → Hand.cur**. See the table below for the other roles.
4. Save the new scheme under a different name, then click **Apply**.

The native `.ani` animations still work. Click and drag reactions require the app and aren't included in this download. To undo, select your old scheme and click **Apply** before removing the extracted files.

<details>
<summary>All 17 Windows pointer roles</summary>

| Windows pointer role | File |
| --- | --- |
| Normal Select | `Arrow.ani` |
| Help Select | `Help.cur` |
| Working in Background | `AppStarting.ani` |
| Busy | `Wait.ani` |
| Precision Select | `Crosshair.cur` |
| Text Select | `IBeam.cur` |
| Handwriting | `NWPen.cur` |
| Unavailable | `No.cur` |
| Vertical Resize | `SizeNS.cur` |
| Horizontal Resize | `SizeWE.cur` |
| Diagonal Resize 1 | `SizeNWSE.cur` |
| Diagonal Resize 2 | `SizeNESW.cur` |
| Move | `SizeAll.cur` |
| Alternate Select | `UpArrow.cur` |
| Link Select | `Hand.cur` |
| Location Select | `Pin.cur` |
| Person Select | `Person.cur` |

</details>

## Install with click and drag reactions

1. Download [PixelClick-v1.2.0.zip](https://github.com/Glintvane/PixelClick/releases/download/v1.2.0/PixelClick-v1.2.0.zip) and extract the entire archive. Before upgrading from 1.1.1 or earlier, exit PixelClick from its tray menu. The GitHub-generated **Source code** downloads do not contain the compiled apps.
2. Run `AddThemes.exe`. On first install, launch now and launch at sign-in are on by default. Updates preserve your startup preference. Click **Install**. If you turned off launch after installation, open `PixelClick.exe`.
3. Right-click the mitten in the system tray and open **Themes**. Choose **Mini · Retro**, **Mini · Garland**, or **Mini · Frost**.

## Switch back to your previous pointers

Double-click the mitten to restore your previous pointers. Double-click again to bring back your last Mini theme with click and drag animations. If you haven't chosen a Mini theme yet, the first double-click from another scheme selects Retro. The tray menu also lets you switch schemes or pause animations separately.

The installer saves your current pointer settings if you're using a scheme outside Mini. Each time you switch from another scheme to Mini through the tray, PixelClick saves those settings again. It stores the file paths and last Mini selection in `HKCU\Software\PixelClick\Switch`. Keep the original cursor files in place.

If Mini was active during an upgrade and no previous pointers were saved, choose **Pointer settings…** in the tray menu or open **Win + R → main.cpl → Pointers**. Select the scheme you want to return to outside Mini, click **Apply**, then double-click the mitten. You only need to do this once. Use **Save As…** before changing schemes if you want to keep a custom set.

The installer, tray app, and newly installed scheme names use Russian if your Windows display language is Russian, and English otherwise. Existing schemes are not renamed or deleted. Right-click the mitten to toggle **Start when I sign in to Windows** or choose **Exit**. Exiting leaves the selected scheme in place. Apps with custom cursors can ignore the selected scheme, and very short clicks can be missed.

To uninstall, turn off startup and exit the app. In **Pointers**, apply your previous scheme and remove the PixelClick schemes you no longer want. Then remove the installer-created `%LOCALAPPDATA%\PixelCursors\Mini02` folder if nothing still uses it. You can also remove the `HKCU\Software\PixelClick\Switch` registry key to clear saved settings.

## Verify the download

Download from [GitHub Releases](https://github.com/Glintvane/PixelClick/releases/tag/v1.2.0). In PowerShell, from the folder containing the download, run:

```powershell
Get-FileHash -Algorithm SHA256 .\PixelClick-Cursors-Only.zip
# Or for the current app package:
Get-FileHash -Algorithm SHA256 .\PixelClick-v1.2.0.zip
```

Compare the hash against [SHA256SUMS.txt](SHA256SUMS.txt). A match verifies that the file is identical to the published download; it does not prove that the contents are safe. If the hash does not match or Windows warns you about a file, do not bypass the warning. You can inspect the contents before installing, or use the cursor-only package.

## What the optional app changes

- [AddThemes.cs](source/AddThemes.cs) copies the cursor files and the app to `%LOCALAPPDATA%\PixelCursors\Mini02` and registers three schemes under `HKEY_CURRENT_USER\Control Panel\Cursors\Schemes`. It doesn't switch your active scheme.
- [PixelClick.cs](source/PixelClick.cs) reads the primary mouse button, cursor type and position to choose which cursor to display. The source does not contain networking or activity logging.
- [SchemeSwitch.cs](source/SchemeSwitch.cs) saves and restores the current user’s 17 pointer assignments, scheme name and scheme source.
- [Startup.cs](source/Startup.cs) manages a `PixelClick.lnk` shortcut in the current user's Startup folder when that option is enabled.

If you'd rather build the programs yourself, review [source/build.cmd](source/build.cmd) and the C# files. On Windows with the .NET Framework 4.x C# compiler, run the script from a copy of the source tree without an existing `source\bin`. It builds two programs there; place them next to the `Mini` folder for installation. Building locally is an alternative to running the prebuilt EXEs, not a byte-for-byte verification of those EXEs.

To preview the themes without installing them, open `Mini.html` in a browser and try dragging the crystal. The code and build script are available under the [MIT License](LICENSE). The cursor style was inspired by [fishstiz's Cursors Extended](https://modrinth.com/mod/minecraft-cursor); PixelClick is a separate Windows project.
