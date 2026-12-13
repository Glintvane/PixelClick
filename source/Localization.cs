using System;
using System.Runtime.InteropServices;

[assembly: System.Reflection.AssemblyVersion("1.1.1.0")]

internal static class L {
    [DllImport("kernel32.dll")]
    static extern ushort GetUserDefaultUILanguage();

    // LANGID contains the primary language in its low 10 bits (LANG_RUSSIAN = 0x19).
    internal static bool IsRussian(ushort langId) { return (langId & 0x3ff) == 0x19; }
    internal static readonly bool Russian = IsRussian(GetUserDefaultUILanguage());
    internal const string AppMutex = @"Local\PixelClick.Mini02.14A8";

    internal static string T(string ru, string en) { return Russian ? ru : en; }

    internal static string SchemeName(string theme, bool russian) {
        switch(theme) {
            case "Lights": return russian ? "Мини · Гирлянда" : "Mini · Garland";
            case "Retro":  return russian ? "Мини · Ретро" : "Mini · Retro";
            case "Frost":  return russian ? "Мини · Иней" : "Mini · Frost";
            default: throw new ArgumentOutOfRangeException("theme");
        }
    }

    internal static bool MatchesScheme(string name, string theme) {
        return String.Equals(name,SchemeName(theme,true),StringComparison.Ordinal)
            || String.Equals(name,SchemeName(theme,false),StringComparison.Ordinal);
    }
}
