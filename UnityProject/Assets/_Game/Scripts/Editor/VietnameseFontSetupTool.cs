#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using TMPro;
using UnityEngine.TextCore.LowLevel;

namespace NgaBaHoaVang.Editor
{
    /// <summary>
    /// Công cụ Editor tự động tạo TMP_FontAsset hỗ trợ đầy đủ tiếng Việt từ font Palatino Linotype và Segoe UI,
    /// đồng thời đăng ký vào TMP_Settings (Default + Fallback) để không bao giờ bị rơi về LiberationSans SDF.
    /// Chạy từ menu: NgaBaHoaVang -> 1. Tao TMP Font Tieng Viet.
    /// </summary>
    public static class VietnameseFontSetupTool
    {
        private const string FontFolder = "Assets/_Game/Art/Fonts";
        private const string TmpEssentialPackagePath =
            "Packages/com.unity.textmeshpro/Package Resources/TMP Essential Resources.unitypackage";

        // Bảng ký tự tiếng Việt đầy đủ + dấu câu phổ biến để pre-populate sẵn vào atlas
        private const string VietnameseCharacters =
            "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789" +
            " !\"#$%&'()*+,-./:;<=>?@[\\]^_`{|}~–—…“”‘’•·▼►«»" +
            "ÀÁÂÃÈÉÊÌÍÒÓÔÕÙÚÝàáâãèéêìíòóôõùúý" +
            "ĂăĐđĨĩŨũƠơƯư" +
            "ẠạẢảẤấẦầẨẩẪẫẬậẮắẰằẲẳẴẵẶặ" +
            "ẸẹẺẻẼẽẾếỀềỂểỄễỆệ" +
            "ỈỉỊị" +
            "ỌọỎỏỐốỒồỔổỖỗỘộỚớỜờỞởỠỡỢợ" +
            "ỤụỦủỨứỪừỬửỮữỰự" +
            "ỲỳỴỵỶỷỸỹ";

        [MenuItem("NgaBaHoaVang/1. Tao TMP Font Tieng Viet")]
        public static void GenerateVietnameseTmpFonts()
        {
            Shader sdfShader = Shader.Find("TextMeshPro/Mobile/Distance Field");
            if (sdfShader == null)
            {
                string fullPkgPath = Path.GetFullPath(TmpEssentialPackagePath);
                if (File.Exists(fullPkgPath))
                {
                    Debug.Log("[NgaBaHoaVang] Chưa có TMP Essential Resources -> Đang tự động import...");
                    AssetDatabase.ImportPackage(fullPkgPath, false);
                    EditorUtility.DisplayDialog(
                        "Đang nạp TMP Essential Resources",
                        "Dự án mới chưa import shader của TextMeshPro nên công cụ đã tự động nạp 'TMP Essential Resources'.\n\n" +
                        "Sau khi Unity nạp xong (khoảng 2-3 giây), bạn hãy bấm lại:\nNgaBaHoaVang -> 1. Tao TMP Font Tieng Viet.",
                        "Đã hiểu");
                }
                else
                {
                    EditorUtility.DisplayDialog(
                        "Thiếu TMP Essential Resources",
                        "Hãy vào menu Window -> TextMeshPro -> Import TMP Essential Resources trước, sau đó chạy lại công cụ này.",
                        "OK");
                }
                return;
            }

            ShaderUtilities.GetShaderPropertyIDs();

            TMP_FontAsset serif = CreateFontAsset(
                $"{FontFolder}/PalatinoLinotype-Regular.ttf",
                $"{FontFolder}/VietnameseSerif_SDF.asset");

            TMP_FontAsset serifBold = CreateFontAsset(
                $"{FontFolder}/PalatinoLinotype-Bold.ttf",
                $"{FontFolder}/VietnameseSerifBold_SDF.asset");

            TMP_FontAsset uiFont = CreateFontAsset(
                $"{FontFolder}/SegoeUI-Regular.ttf",
                $"{FontFolder}/VietnameseUI_SDF.asset");

            // Gắn fallback lẫn nhau để ký tự đặc biệt nào thiếu ở font này sẽ tự lấy ở font kia
            if (serif != null && uiFont != null)
            {
                serif.fallbackFontAssetTable = new List<TMP_FontAsset> { uiFont };
                EditorUtility.SetDirty(serif);
            }
            if (serifBold != null && uiFont != null)
            {
                serifBold.fallbackFontAssetTable = new List<TMP_FontAsset> { uiFont, serif };
                EditorUtility.SetDirty(serifBold);
            }
            if (uiFont != null && serif != null)
            {
                uiFont.fallbackFontAssetTable = new List<TMP_FontAsset> { serif };
                EditorUtility.SetDirty(uiFont);
            }

            RegisterFontsInTmpSettings(serif, uiFont);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[NgaBaHoaVang] Đã tạo xong bộ 3 TMP Font Asset tiếng Việt và cấu hình mặc định trong TMP Settings.");
        }

        /// <summary>
        /// Đăng ký font tiếng Việt làm Default & Global Fallback trong Assets/TextMesh Pro/Resources/TMP Settings.asset.
        /// </summary>
        public static void RegisterFontsInTmpSettings(TMP_FontAsset primaryFont, TMP_FontAsset secondaryFont)
        {
            TMP_Settings settings = AssetDatabase.LoadAssetAtPath<TMP_Settings>("Assets/TextMesh Pro/Resources/TMP Settings.asset");
            if (settings == null) return;

            SerializedObject so = new SerializedObject(settings);
            if (primaryFont != null)
            {
                SerializedProperty defaultFontProp = so.FindProperty("m_defaultFontAsset");
                if (defaultFontProp != null)
                {
                    defaultFontProp.objectReferenceValue = primaryFont;
                }
            }

            SerializedProperty fallbackProp = so.FindProperty("m_fallbackFontAssets");
            if (fallbackProp != null && fallbackProp.isArray)
            {
                fallbackProp.ClearArray();
                int idx = 0;
                if (primaryFont != null)
                {
                    fallbackProp.InsertArrayElementAtIndex(idx);
                    fallbackProp.GetArrayElementAtIndex(idx++).objectReferenceValue = primaryFont;
                }
                if (secondaryFont != null)
                {
                    fallbackProp.InsertArrayElementAtIndex(idx);
                    fallbackProp.GetArrayElementAtIndex(idx).objectReferenceValue = secondaryFont;
                }
            }

            so.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(settings);
        }

        private static TMP_FontAsset CreateFontAsset(string ttfPath, string outputAssetPath)
        {
            Font sourceFont = AssetDatabase.LoadAssetAtPath<Font>(ttfPath);
            if (sourceFont == null)
            {
                Debug.LogError($"[VietnameseFontSetupTool] Không tìm thấy font tại {ttfPath}");
                return null;
            }

            TMP_FontAsset fontAsset = TMP_FontAsset.CreateFontAsset(
                sourceFont,
                samplingPointSize: 48,
                atlasPadding: 6,
                renderMode: GlyphRenderMode.SDFAA,
                atlasWidth: 1024,
                atlasHeight: 1024,
                atlasPopulationMode: AtlasPopulationMode.Dynamic,
                enableMultiAtlasSupport: true);

            if (fontAsset == null)
            {
                Debug.LogError($"[VietnameseFontSetupTool] Không thể tạo TMP_FontAsset từ {ttfPath}");
                return null;
            }

            fontAsset.name = Path.GetFileNameWithoutExtension(outputAssetPath);

            fontAsset.TryAddCharacters(VietnameseCharacters, out string missingChars);
            if (!string.IsNullOrEmpty(missingChars))
            {
                Debug.LogWarning($"[VietnameseFontSetupTool] Ký tự chưa có trong {ttfPath}: {missingChars}");
            }

            if (AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(outputAssetPath) != null)
            {
                AssetDatabase.DeleteAsset(outputAssetPath);
            }

            AssetDatabase.CreateAsset(fontAsset, outputAssetPath);

            if (fontAsset.material != null)
            {
                fontAsset.material.name = fontAsset.name + " Material";
                AssetDatabase.AddObjectToAsset(fontAsset.material, fontAsset);
            }

            if (fontAsset.atlasTextures != null)
            {
                for (int i = 0; i < fontAsset.atlasTextures.Length; i++)
                {
                    Texture2D tex = fontAsset.atlasTextures[i];
                    if (tex != null)
                    {
                        tex.name = $"{fontAsset.name} Atlas {i}";
                        AssetDatabase.AddObjectToAsset(tex, fontAsset);
                    }
                }
            }

            EditorUtility.SetDirty(fontAsset);
            return fontAsset;
        }
    }
}
#endif
