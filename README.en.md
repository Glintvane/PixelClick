# PixelClick

[Русский](README.md) · [Download](https://github.com/Glintvane/PixelClick/releases/tag/v1.3.0)

Three pixel-art cursor themes for Windows 10 and 11: **Retro**, **Garland**, and **Frost**. Each theme has 17 standard Windows pointers. The optional PixelClick app adds a squeeze on click, a grab on drag, and a bounce on release.

Version 1.3.0 has not yet been tested on Windows 11.

![PixelClick: Retro, Garland and Frost in action](media/promo.en.gif)

<details>
<summary>Cover image</summary>

![Retro, Garland, and Frost cursor themes](preview.en.png)

</details>

Cursor feedback recovers after wake, unlock, display changes, or a temporary error. A manual pause stays in effect.

## Install with click and drag reactions

1. Download and run [PixelClick-Setup.exe](https://github.com/Glintvane/PixelClick/releases/download/v1.3.0/PixelClick-Setup.exe). This single file includes the app and all three themes.
2. Choose a theme from the previews and click **Install**. On a fresh install, Retro is selected and both launch options are checked. PixelClick starts after installation and when you sign in to Windows.
3. To change themes, right-click the mitten in the system tray and open **Themes**. If you turned off launch after installation, press **Win + R** and enter `%LOCALAPPDATA%\PixelCursors\Mini02\PixelClick.exe`.

To update, choose **Exit** from the tray menu and run the new installer, then click Update. It keeps your startup preference.

The [PixelClick-v1.3.0.zip](https://github.com/Glintvane/PixelClick/releases/download/v1.3.0/PixelClick-v1.3.0.zip) archive includes the same installer, the source code, and the `Mini.html` preview. [Verify the download](#verify-the-download).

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

## Switch back to your previous pointers

Double-click the mitten to restore your previous pointers. Double-click again to bring back your last Mini theme with click and drag animations. If you haven't chosen a Mini theme yet, the first double-click from another scheme selects Retro. The tray menu also lets you switch schemes or pause animations separately.

The installer saves your current pointer settings if you're using a scheme outside Mini. Each time you switch from another scheme to Mini through the tray, PixelClick saves those settings again. It stores the file paths and last Mini selection in `HKCU\Software\PixelClick\Switch`. Keep the original cursor files in place.

If Mini was active during an upgrade and no previous pointers were saved, choose **Pointer settings…** in the tray menu or open **Win + R → main.cpl → Pointers**. Select the scheme you want to return to outside Mini, click **Apply**, then double-click the mitten. You only need to do this once. Use **Save As…** before changing schemes if you want to keep a custom set.

The installer, tray app, and newly installed scheme names use Russian if your Windows display language is Russian, and English otherwise. Existing schemes are not renamed or deleted. Right-click the mitten to toggle **Start when I sign in to Windows** or choose **Exit**. Exiting leaves the selected scheme in place. Apps with custom cursors can ignore the selected scheme, and very short clicks can be missed.

## Uninstall PixelClick

Right-click the mitten in the system tray, choose **Uninstall PixelClick…**, and confirm twice. If Mini is active, PixelClick restores your saved pointers. It leaves unrelated files in place.

Uninstallation stops if Mini is active without a saved set of pointers or if the current scheme mixes Mini with other cursors. Open **Win + R → main.cpl → Pointers**, select a standard Windows scheme, click **Apply**, then try again.

## Verify the download

Download from [GitHub Releases](https://github.com/Glintvane/PixelClick/releases/tag/v1.3.0). In PowerShell, from the folder containing the download, run:

```powershell
Get-FileHash -Algorithm SHA256 .\PixelClick-Cursors-Only.zip
Get-FileHash -Algorithm SHA256 .\PixelClick-Setup.exe
Get-FileHash -Algorithm SHA256 .\PixelClick-v1.3.0.zip
```

Compare the hash against [SHA256SUMS.txt](SHA256SUMS.txt). A match verifies that the file is identical to the published download; it does not prove that the contents are safe. If the hash does not match or Windows warns you about a file, do not bypass the warning. You can inspect the contents before installing, or use the cursor-only package.

## What the optional app changes

- The installer copies the cursor files and the app to `%LOCALAPPDATA%\PixelCursors\Mini02` and registers three schemes under `HKEY_CURRENT_USER\Control Panel\Cursors\Schemes`. It applies the theme you choose.
- [PixelClick.cs](source/PixelClick.cs) reads the primary mouse button, cursor type and position to choose which cursor to display. The source does not contain networking or activity logging.
- [SchemeSwitch.cs](source/SchemeSwitch.cs) saves and restores the current user’s 17 pointer assignments, scheme name and scheme source.
- [Startup.cs](source/Startup.cs) manages a `PixelClick.lnk` shortcut in the current user's Startup folder when that option is enabled.

To build on Windows, run [source/build.cmd](source/build.cmd) from a complete copy of the repository with no existing `source/bin` directory. You need the .NET Framework 4.x C# compiler. Run `source/bin/PixelClick-Setup.exe` to install.

To preview the themes without installing them, open `Mini.html` in a browser and try dragging the crystal. The code and build script are available under the [MIT License](LICENSE). The cursor style was inspired by [fishstiz's Cursors Extended](https://modrinth.com/mod/minecraft-cursor); PixelClick is a separate Windows project.
