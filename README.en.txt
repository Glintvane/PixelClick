PixelClick 1.3.0 | Retro, Garland, and Frost for Windows 10 and 11
This build has not yet been tested on Windows 11.

Run PixelClick-Setup.exe. This single file includes the app and all three
themes. PixelClick-v1.3.0.zip contains the same installer, source code,
and Mini.html for previewing the themes in your browser.

Choose a theme from the previews and click Install. On a fresh install,
Retro is selected and both launch options are checked. PixelClick starts
after installation and when you sign in to Windows. To update, choose Exit
from the tray menu and run the new installer, then click Update. It keeps your startup setting.

Right-click the mitten in the system tray and open Themes to switch
themes. To start the app manually, press Win + R and enter
%LOCALAPPDATA%\PixelCursors\Mini02\PixelClick.exe.

The installer, tray menus, and new scheme names use Russian when the
Windows display language is Russian, and English otherwise. Changing
regional formats or keyboard layout does not change this choice.
Existing scheme names are not renamed or removed during installation.

Double-click the mitten to restore your previous pointers. Double-click
again to bring back your last Mini theme with click and drag animations.
If you haven't chosen a Mini theme yet, the first double-click from
another scheme selects Retro. Right-click to switch schemes, pause
animations separately, change startup settings, or exit the app.
Exiting leaves the selected scheme in place.

The installer saves your current pointers if you're using a scheme
outside Mini. Each time you switch from another scheme to Mini through
the tray, PixelClick saves those settings again. It stores file paths
and the last Mini selection in HKCU\Software\PixelClick\Switch.
Keep the original cursor files in place.

If Mini was active during an upgrade and no previous pointers were saved,
choose Pointer settings… in the tray menu or press Win + R and enter
main.cpl. On the Pointers tab, select your usual non-Mini scheme, click
Apply, then double-click the mitten. You only need to do this once.
Use Save As… before changing schemes if you want to keep a custom set.

The app reads the primary mouse button and cursor state to show click
and drag reactions. It does not keep a log or connect to a network.

Cursor feedback recovers after wake, unlock, display changes, or a
temporary error. A manual pause stays in effect.

Uninstall PixelClick

Right-click the mitten in the system tray, choose Uninstall PixelClick…, and
confirm twice. If Mini is active, PixelClick restores your saved pointers.
It leaves unrelated files in place.

Uninstallation stops if Mini is active without a saved set of pointers or if
the current scheme mixes Mini with other cursors. Open Win + R → main.cpl →
Pointers, select a standard Windows scheme, click Apply, then try again.

Build from source

Run source\build.cmd from a complete copy of the repository without an
existing source\bin folder. You need the .NET Framework 4.x C# compiler.
Run source\bin\PixelClick-Setup.exe to install for your Windows account.
https://github.com/Glintvane/PixelClick/blob/main/README.en.md
