PixelClick 1.2.0 | Retro, Garland, and Frost for Windows 10 and 11
This build has not yet been tested on Windows 11.

Extract the entire archive. Before upgrading from 1.1.1 or earlier, exit
PixelClick from the system tray. Run AddThemes.exe. On first install,
launch now and launch at sign-in are on by default. Updates preserve
your startup preference. Click Install. If you turned off launch after
installation, open PixelClick.exe. Right-click the mitten in the system
tray and choose Mini · Retro, Mini · Garland, or Mini · Frost under Themes.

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

To uninstall, turn off startup and exit the app. In the Pointers tab,
apply your prior scheme and remove the PixelClick schemes you no longer
want. You can then remove %LOCALAPPDATA%\PixelCursors\Mini02 if none of
your remaining schemes use it. You can also remove the registry key
HKCU\Software\PixelClick\Switch to clear saved settings.
The installer uses your Windows account
only. Source and build instructions are available here:
https://github.com/Glintvane/PixelClick/blob/main/README.en.md

Cursor feedback recovers after wake, unlock, display changes, or a temporary error. A manual pause stays in effect.
