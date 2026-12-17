using TMPro;
using UnityEngine;

namespace HKMP.UI.Resources {
    public class FontManager {
        public static Font UIFontRegular;
        public static Font UIFontBold;
        public static TMP_FontAsset InGameNameFont;

        public static void LoadFonts() {
            Font chineseFont = null;
            Font chineseBoldFont = null;

            foreach (var font in UnityEngine.Resources.FindObjectsOfTypeAll<Font>()) {
                switch (font.name) {
                    case "TrajanPro-Regular":
                        UIFontRegular = font;
                        break;
                    case "TrajanPro-Bold":
                        UIFontBold = font;
                        break;
                    case "NotoSerifCJKsc-Regular":
                        chineseFont = font;
                        break;
                    case "chinese_body_bold":
                        chineseBoldFont = font;
                        break;
                }
            }

            // The legacy UI was hard-coded to Trajan Pro, which does not contain
            // Chinese glyphs. Prefer the game's bundled Noto CJK font for the
            // localized panel while keeping Trajan as a fallback.
            if (chineseFont != null) {
                UIFontRegular = chineseFont;
                UIFontBold = chineseBoldFont ?? chineseFont;
            }

            foreach (var textMeshProFont in UnityEngine.Resources.FindObjectsOfTypeAll<TMP_FontAsset>()) {
                var lowerName = textMeshProFont.name.ToLowerInvariant();
                switch (textMeshProFont.name) {
                    case "TrajanPro-Bold SDF":
                        if (InGameNameFont == null) {
                            InGameNameFont = textMeshProFont;
                        }
                        break;
                }

                if (lowerName.Contains("chinese")) {
                    InGameNameFont = textMeshProFont;
                }
            }

            global::HKMP.Logger.Info(
                typeof(FontManager),
                $"UI font: regular={UIFontRegular?.name ?? "missing"}, bold={UIFontBold?.name ?? "missing"}, name={InGameNameFont?.name ?? "missing"}"
            );
        }
        
    }
}
