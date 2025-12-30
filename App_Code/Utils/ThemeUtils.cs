using System;
using System.Collections.Generic;

namespace Pageflakes.Utils
{
    public static class ThemeUtils
    {
        public static object CleanTheme(object theme)
        {
            if (theme == null)
                return null;

            // Le thème est désérialisé comme Dictionary<string, object>
            var dict = theme as Dictionary<string, object>;
            if (dict == null)
                return theme;

            // Nettoyage des champs simples
            FixEmptyObject(dict, "ThemeName");
            FixEmptyObject(dict, "CSS");
            FixEmptyObject(dict, "ThemeShortcut");
            FixEmptyObject(dict, "ThemeHandlerUrl");
            FixEmptyObject(dict, "PreviewHandlerUrl");

            // Nettoyage de Properties = {}
            if (dict.ContainsKey("Properties"))
            {
                var props = dict["Properties"];
                var p = props as Dictionary<string, object>;
                if (p != null && p.Count == 0)
                    dict["Properties"] = null;
            }

            // Nettoyage de PreviewGraphics = {}
            if (dict.ContainsKey("PreviewGraphics"))
            {
                var pg = dict["PreviewGraphics"];
                var p = pg as Dictionary<string, object>;
                if (p != null && p.Count == 0)
                    dict["PreviewGraphics"] = null;
            }

            return dict;
        }

        private static void FixEmptyObject(Dictionary<string, object> dict, string key)
        {
            if (!dict.ContainsKey(key))
                return;

            var value = dict[key];

            // ASP.NET désérialise {} en Dictionary<string, object>
            var empty = value as Dictionary<string, object>;
            if (empty != null && empty.Count == 0)
            {
                dict[key] = ""; // remplacer {} par string vide
            }
        }
    }
}
