using System;
using System.IO;
using System.Diagnostics;
using System.Windows.Forms;

internal static class PointerSettings {
    internal static void Open() {
        try {
            string system = Environment.SystemDirectory;
            if (!Path.IsPathRooted(system)) throw new IOException();
            // The second Mouse Properties tab normally contains the schemes.
            var start = new ProcessStartInfo(Path.Combine(system, "control.exe"), "main.cpl,,1") {
                WorkingDirectory = system, UseShellExecute = false
            };
            using (var process = Process.Start(start)) {
                if (process == null) throw new IOException();
            }
        } catch (Exception) {
            MessageBox.Show(L.T("Не удалось открыть свойства мыши. Нажмите Win + R, введите main.cpl и откройте «Указатели».",
                                "Could not open Mouse Properties. Press Win + R, enter main.cpl and select Pointers."),
                            "PixelClick", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
