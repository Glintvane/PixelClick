# PixelClick

[Русский](README.md) · [Download](https://github.com/Glintvane/PixelClick/releases/tag/v1.0.0)

Three pixel-art cursor themes for Windows 10: **Retro**, **Garland**, and **Frost**. Each theme has 17 standard Windows pointers. The optional PixelClick app adds a squeeze on click, a grab on drag, and a bounce on release.

![Retro, Garland, and Frost cursor themes](preview.png)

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

1. Download [PixelClick.zip](https://github.com/Glintvane/PixelClick/releases/download/v1.0.0/PixelClick.zip) and extract the entire archive. The GitHub-generated **Source code** downloads do not contain the compiled apps.
2. Run `AddThemes.exe`. The two checkboxes, enabled by default, control **launch after installation** and **launch at Windows sign-in**. Clear either checkbox to opt out. Click **Установить** (**Install**).
3. In **Win + R → main.cpl → Pointers**, save your current scheme if needed, select **Мини · Ретро** (Retro), **Мини · Гирлянда** (Garland), or **Мини · Иней** (Frost), and click **Apply**.

The original installer and app menus are in Russian. Double-click the mitten in the system tray to pause or resume reactions. Right-click it to toggle **Запускать при входе в Windows** (start at sign-in) or choose **Выход** (Exit). Apps with custom cursors can ignore the selected scheme, and very short clicks can be missed.

To uninstall, turn off startup and exit the app. In **Pointers**, apply your previous scheme and remove the three PixelClick schemes. Then remove the installer-created `%LOCALAPPDATA%\PixelCursors\Mini02` folder if nothing still uses it.

## Verify the download

Download from [GitHub Releases](https://github.com/Glintvane/PixelClick/releases/tag/v1.0.0). In PowerShell, from the folder containing the download, run:

```powershell
Get-FileHash -Algorithm SHA256 .\PixelClick-Cursors-Only.zip
# Or for the original app package:
Get-FileHash -Algorithm SHA256 .\PixelClick.zip
```

Compare the hash against [SHA256SUMS.txt](SHA256SUMS.txt). A match verifies that the file is identical to the published download; it does not prove that the contents are safe. If the hash does not match or Windows warns you about a file, do not bypass the warning. You can inspect the contents before installing, or use the cursor-only package.

## What the optional app changes

- [AddThemes.cs](source/AddThemes.cs) copies the cursor files and the app to `%LOCALAPPDATA%\PixelCursors\Mini02` and registers three schemes under `HKEY_CURRENT_USER\Control Panel\Cursors\Schemes`. It doesn't switch your active scheme.
- [PixelClick.cs](source/PixelClick.cs) reads the primary mouse button, cursor type and position to choose which cursor to display. The source does not contain networking or activity logging.
- [Startup.cs](source/Startup.cs) manages a `PixelClick.lnk` shortcut in the current user's Startup folder when that option is enabled.

If you'd rather build the programs yourself, review [source/build.cmd](source/build.cmd) and the C# files. On Windows with the .NET Framework 4.x C# compiler, run the script from a copy of the source tree without an existing `source\bin`. It builds two programs there; place them next to the `Mini` folder for installation. Building locally is an alternative to running the prebuilt EXEs, not a byte-for-byte verification of those EXEs.

To preview the themes without installing them, open `Mini.html` in a browser and try dragging the crystal. The code and build script are available under the [MIT License](LICENSE). The cursor style was inspired by [fishstiz's Cursors Extended](https://modrinth.com/mod/minecraft-cursor); PixelClick is a separate Windows project.
