#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using NgaBaHoaVang.VFX;

namespace NgaBaHoaVang.Editor
{
    /// <summary>
    /// Công cụ Editor nhỏ cho Bước 7 (VFX & URP 2D Lighting):
    /// 1) Tự sinh các Texture procedural seamless (512x512) và 3 Material mẫu trong Assets/_Game/Shaders/.
    /// 2) Gắn nhanh lớp phủ Paper Grain + Vignette và đèn dầu URP 2D (OilLampFlicker2D) vào Scene đang mở.
    /// </summary>
    public static class Step7VfxSetupTool
    {
        private const string ShaderRoot = "Assets/_Game/Shaders";
        private const string TexturesDir = ShaderRoot + "/Textures";
        private const string MaterialsDir = ShaderRoot + "/Materials";
        private const string ArtMaterialsDir = "Assets/_Game/Art/Materials";

        // R2-M1: Hợp nhất 3 texture FX_* về 1 nguồn duy nhất trong Assets/_Game/Art/Materials/
        private const string BurnNoisePath = ArtMaterialsDir + "/FX_BurnDissolve_Noise.png";
        private const string PaperGrainPath = ArtMaterialsDir + "/FX_PaperGrain_Tile.png";
        private const string KinhChieuMaskPath = ArtMaterialsDir + "/FX_KinhChieu_Mask.png";
        private const string LampGlowSpritePath = TexturesDir + "/FX_OilLamp_RadialGlow.png";

        private const string MatBurnPath = MaterialsDir + "/MAT_TalismanBurn.mat";
        private const string MatKinhChieuPath = MaterialsDir + "/MAT_KinhChieuReveal.mat";
        private const string MatPaperOverlayPath = MaterialsDir + "/MAT_PaperGrainVignette.mat";

        private const string ShaderBurnName = "NgaBaHoaVang/2D/TalismanBurnDissolve";
        private const string ShaderKinhChieuName = "NgaBaHoaVang/2D/KinhChieuReveal";
        private const string ShaderPaperOverlayName = "NgaBaHoaVang/2D/PaperGrainVignetteOverlay";

        // Bảng màu chuẩn từ ArtStyle_Guide.md
        private static readonly Color ColInkBlack = new Color(0.094f, 0.102f, 0.106f, 1f);     // #181A1B
        private static readonly Color ColVignetteDark = new Color(0.071f, 0.082f, 0.078f, 1f); // #121514
        private static readonly Color ColRiverMoss = new Color(0.145f, 0.200f, 0.184f, 1f);    // #25332F
        private static readonly Color ColNight1Ambient = new Color(0.239f, 0.290f, 0.302f, 1f);// #3D4A4D
        private static readonly Color ColDoPaper = new Color(0.902f, 0.835f, 0.663f, 1f);      // #E6D5A9
        private static readonly Color ColWarmFilter = new Color(0.969f, 0.937f, 0.878f, 1f);   // #F7EFE0
        private static readonly Color ColWarmGold = new Color(0.910f, 0.773f, 0.431f, 1f);     // #E8C56E

        [MenuItem("NgaBaHoaVang/7a. Tao Texture & Material VFX Buoc 7")]
        public static void BuildStep7TexturesAndMaterials()
        {
            if (!BuildAssetsInternal(showDialog: true))
            {
                return;
            }
        }

        [MenuItem("NgaBaHoaVang/7b. Gan Nhanh PaperGrain & OilLamp Vao Scene Dang Mo")]
        public static void AttachOverlayAndOilLampToOpenScene()
        {
            if (!BuildAssetsInternal(showDialog: false))
            {
                return;
            }

            Scene activeScene = SceneManager.GetActiveScene();
            if (!activeScene.IsValid())
            {
                EditorUtility.DisplayDialog("Lỗi Scene", "Không tìm thấy Scene đang mở.", "OK");
                return;
            }

            Material overlayMat = AssetDatabase.LoadAssetAtPath<Material>(MatPaperOverlayPath);
            Sprite lampGlowSprite = AssetDatabase.LoadAssetAtPath<Sprite>(LampGlowSpritePath);

            // 1. Gắn lớp phủ Paper Grain + Vignette và quầng sáng đèn dầu UI (chạy OilLampFlicker2D trực tiếp trên OilLampGlow_UI)
            Graphic uiGlowGraphic = null;
            Canvas targetCanvas = FindPrimaryCanvas();
            if (targetCanvas != null)
            {
                SetupPaperGrainOverlayOnCanvas(targetCanvas, overlayMat);
                uiGlowGraphic = SetupUiOilLampGlowOnCanvas(targetCanvas, lampGlowSprite);
            }

            // 2. R2-M1: Gắn OilLampFlicker2D trực tiếp trên OilLampGlow_UI và vô hiệu hóa cụm _Lighting2D thừa trên Canvas Overlay
            SetupUiOnlyOilLampFlicker(uiGlowGraphic);

            EditorSceneManager.MarkSceneDirty(activeScene);

            string canvasNote = targetCanvas != null
                ? $"- Đã gắn duy nhất 'PaperGrainVignetteOverlay' (tắt PaperGrainOverlay trùng lặp) và 'OilLampGlow_UI' gắn sẵn OilLampFlicker2D vào Canvas '{targetCanvas.name}'."
                : "- Scene chưa có Canvas UI.";

            EditorUtility.DisplayDialog(
                "Đã gắn nhanh VFX Bước 7!",
                canvasNote + "\n\n" +
                "Hãy bấm Play (▶) kiểm thử ánh đèn dầu rung + lớp phủ giấy dó, sau đó nhấn Ctrl+S để lưu Scene.",
                "OK");
        }

        private static bool BuildAssetsInternal(bool showDialog)
        {
            Shader burnShader = Shader.Find(ShaderBurnName);
            Shader kinhChieuShader = Shader.Find(ShaderKinhChieuName);
            Shader overlayShader = Shader.Find(ShaderPaperOverlayName);

            if (burnShader == null || kinhChieuShader == null || overlayShader == null)
            {
                EditorUtility.DisplayDialog(
                    "Chưa nạp xong Shader Bước 7",
                    "Không tìm thấy 1 trong 3 shader trong Assets/_Game/Shaders/.\n" +
                    "Hãy chờ Unity compile xong (hoặc kiểm tra Console) rồi chạy lại menu này.",
                    "OK");
                return false;
            }

            Directory.CreateDirectory(TexturesDir);
            Directory.CreateDirectory(MaterialsDir);
            Directory.CreateDirectory(ArtMaterialsDir);

            // 1. Dùng sẵn 3 texture FX_* trong Art/Materials/ (chỉ sinh mới nếu chưa có) + sinh FX_OilLamp_RadialGlow
            Texture2D burnNoiseTex = AssetDatabase.LoadAssetAtPath<Texture2D>(BurnNoisePath) ?? GenerateBurnNoiseTexture(BurnNoisePath, 512);
            Texture2D paperGrainTex = AssetDatabase.LoadAssetAtPath<Texture2D>(PaperGrainPath) ?? GeneratePaperGrainTexture(PaperGrainPath, 512);
            Texture2D kinhChieuMaskTex = AssetDatabase.LoadAssetAtPath<Texture2D>(KinhChieuMaskPath) ?? GenerateKinhChieuMaskTexture(KinhChieuMaskPath, 512);
            if (AssetDatabase.LoadAssetAtPath<Sprite>(LampGlowSpritePath) == null)
            {
                GenerateOilLampGlowSprite(LampGlowSpritePath, 256);
            }

            // 2. Tạo/cập nhật 3 Material chuẩn bảng 4 tông màu GDD
            CreateOrUpdateBurnMaterial(burnShader, burnNoiseTex);
            CreateOrUpdateKinhChieuMaterial(kinhChieuShader, kinhChieuMaskTex);
            CreateOrUpdatePaperOverlayMaterial(overlayShader, paperGrainTex);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            if (showDialog)
            {
                EditorUtility.DisplayDialog(
                    "Hoàn tất tạo Texture & Material Bước 7!",
                    "Đã tạo sẵn trong Assets/_Game/Shaders/:\n" +
                    "- Textures/: FX_BurnDissolve_Noise, FX_PaperGrain_Tile, FX_KinhChieu_Mask, FX_OilLamp_RadialGlow\n" +
                    "- Materials/: MAT_TalismanBurn, MAT_KinhChieuReveal, MAT_PaperGrainVignette\n\n" +
                    "Bạn có thể chạy tiếp menu '7b. Gan Nhanh PaperGrain & OilLamp Vao Scene Dang Mo' hoặc xem README_Step7_VFX.md.",
                    "OK");
            }

            return true;
        }

        // ============================================================
        // 1. TẠO 3 MATERIAL MẪU
        // ============================================================

        private static void CreateOrUpdateBurnMaterial(Shader shader, Texture2D noiseTex)
        {
            Material mat = LoadOrCreateMaterial(MatBurnPath, shader);
            mat.SetColor("_Color", Color.white);
            mat.SetFloat("_DissolveAmount", 0f);
            mat.SetTexture("_NoiseTex", noiseTex);
            mat.SetFloat("_UseNoiseTex", 1f);
            mat.SetFloat("_NoiseScale", 4.5f);
            mat.SetFloat("_DirectionWeight", 0.45f);
            mat.SetVector("_BurnDirection", new Vector4(0.15f, 1.0f, 0f, 0f));
            mat.SetFloat("_FlameScrollSpeed", 2.0f);
            mat.SetColor("_CharColor", ColInkBlack);
            mat.SetFloat("_CharWidth", 0.095f);
            mat.SetColor("_BurnColorOuter", new Color(0.75f, 0.12f, 0.14f, 1f));
            mat.SetColor("_BurnColorMid", new Color(1.75f, 0.36f, 0.22f, 1f));
            mat.SetColor("_BurnColorHot", new Color(2.15f, 1.48f, 0.62f, 1f));
            mat.SetFloat("_BurnEdgeWidth", 0.075f);
            mat.SetFloat("_AshSoftness", 0.012f);
            mat.SetFloat("_EmberPulse", 0.25f);
            EditorUtility.SetDirty(mat);
        }

        private static void CreateOrUpdateKinhChieuMaterial(Shader shader, Texture2D maskTex)
        {
            Material mat = LoadOrCreateMaterial(MatKinhChieuPath, shader);
            mat.SetColor("_Color", Color.white);
            mat.SetFloat("_RevealOnlyMode", 0f);
            mat.SetVector("_LensCenter", new Vector4(0.5f, 0.58f, 0f, 0f));
            mat.SetFloat("_LensRadius", 0.24f);
            mat.SetFloat("_LensSoftness", 0.045f);
            mat.SetFloat("_AspectRatio", 0.75f); // Chuẩn chân dung 720x960 (3:4)
            mat.SetFloat("_LensActive", 1f);
            mat.SetTexture("_MaskTex", maskTex);
            mat.SetFloat("_UseMaskTex", 0.65f);
            mat.SetFloat("_BrushRoughness", 0.025f);
            mat.SetFloat("_PulseSpeed", 1.6f);
            mat.SetColor("_RimColor", new Color(1.35f, 1.05f, 0.52f, 1f));
            mat.SetColor("_RimAccentColor", new Color(1.15f, 0.28f, 0.20f, 1f));
            mat.SetFloat("_RimWidth", 0.020f);
            mat.SetFloat("_RimIntensity", 0.85f);
            mat.SetColor("_InnerTint", new Color(1.05f, 0.99f, 0.88f, 1f));
            mat.SetFloat("_OuterDim", 0.14f);
            EditorUtility.SetDirty(mat);
        }

        private static void CreateOrUpdatePaperOverlayMaterial(Shader shader, Texture2D grainTex)
        {
            Material mat = LoadOrCreateMaterial(MatPaperOverlayPath, shader);
            mat.SetColor("_Color", Color.white);
            mat.SetTexture("_GrainTex", grainTex);
            mat.SetFloat("_UseGrainTex", 1f);
            mat.SetVector("_GrainTiling", new Vector4(2.5f, 1.4f, 0f, 0f));
            mat.SetFloat("_GrainIntensity", 0.070f);
            mat.SetFloat("_GrainContrast", 0.85f);
            mat.SetColor("_GrainBrightColor", ColDoPaper);
            mat.SetColor("_GrainDarkColor", ColInkBlack);
            mat.SetFloat("_GrainDriftSpeed", 0f);
            mat.SetColor("_VignetteColor", ColVignetteDark);
            mat.SetFloat("_VignetteIntensity", 0.32f);
            mat.SetFloat("_VignetteRadius", 0.56f);
            mat.SetFloat("_VignetteSmoothness", 0.52f);
            mat.SetFloat("_VignetteRoundness", 0.72f);
            mat.SetColor("_WarmFilterColor", ColWarmFilter);
            mat.SetFloat("_WarmWashStrength", 0.012f);
            mat.SetColor("_MistTintColor", ColRiverMoss);
            mat.SetFloat("_MistCornerStrength", 0.065f);
            EditorUtility.SetDirty(mat);
        }

        private static Material LoadOrCreateMaterial(string path, Shader shader)
        {
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null)
            {
                mat = new Material(shader);
                AssetDatabase.CreateAsset(mat, path);
            }
            else if (mat.shader != shader)
            {
                mat.shader = shader;
            }
            return mat;
        }

        // ============================================================
        // 2. GẮN NHANH VÀO SCENE ĐANG MỞ (OVERLAY + URP 2D LIGHTS)
        // ============================================================

        private static Canvas FindPrimaryCanvas()
        {
            Canvas[] canvases = Object.FindObjectsOfType<Canvas>(true);
            foreach (Canvas c in canvases)
            {
                if (c != null && c.isRootCanvas)
                {
                    return c;
                }
            }
            return canvases.Length > 0 ? canvases[0] : null;
        }

        private static void SetupPaperGrainOverlayOnCanvas(Canvas canvas, Material overlayMat)
        {
            Transform existing = canvas.transform.Find("PaperGrainVignetteOverlay");
            GameObject overlayObj = existing != null
                ? existing.gameObject
                : new GameObject("PaperGrainVignetteOverlay", typeof(RectTransform), typeof(RawImage));

            if (existing == null)
            {
                overlayObj.transform.SetParent(canvas.transform, false);
            }

            RectTransform rt = overlayObj.GetComponent<RectTransform>();
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;

            RawImage rawImg = overlayObj.GetComponent<RawImage>();
            if (rawImg == null)
            {
                rawImg = overlayObj.AddComponent<RawImage>();
            }
            rawImg.texture = null;
            rawImg.color = Color.white;
            rawImg.material = overlayMat;
            rawImg.raycastTarget = false;

            // Đặt trên cùng Canvas để đồng nhất màu & vân giấy cho cả nhân vật lẫn UI
            overlayObj.transform.SetAsLastSibling();

            // R2-M1 (Phương án A): Tắt PaperGrainOverlay cũ để chỉ còn duy nhất 1 lớp overlay toàn màn hình
            Transform legacyGrain = canvas.transform.Find("PaperGrainOverlay");
            if (legacyGrain != null)
            {
                legacyGrain.gameObject.SetActive(false);
                EditorUtility.SetDirty(legacyGrain.gameObject);
            }
        }

        private static Graphic SetupUiOilLampGlowOnCanvas(Canvas canvas, Sprite glowSprite)
        {
            Transform existing = canvas.transform.Find("OilLampGlow_UI");
            GameObject glowObj = existing != null
                ? existing.gameObject
                : new GameObject("OilLampGlow_UI", typeof(RectTransform), typeof(Image));

            if (existing == null)
            {
                glowObj.transform.SetParent(canvas.transform, false);
            }

            RectTransform rt = glowObj.GetComponent<RectTransform>();
            // Đặt vùng quầng sáng đèn dầu ở góc dưới-trái mặt quầy (cạnh khay bùa, khớp hướng sáng ArtStyle_Guide)
            rt.anchorMin = new Vector2(0.14f, 0.14f);
            rt.anchorMax = new Vector2(0.46f, 0.66f);
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;

            Image img = glowObj.GetComponent<Image>();
            if (img == null)
            {
                img = glowObj.AddComponent<Image>();
            }
            img.sprite = glowSprite;
            img.color = new Color(ColWarmGold.r, ColWarmGold.g, ColWarmGold.b, 0.22f);
            img.preserveAspect = true;
            img.raycastTarget = false;

            // Đặt ngay sau CustomerStageLayer (nếu có) để ánh sáng phủ ấm lên quầy/khách mà không che chữ hội thoại
            Transform stageLayer = canvas.transform.Find("CustomerStageLayer");
            if (stageLayer != null)
            {
                glowObj.transform.SetSiblingIndex(stageLayer.GetSiblingIndex() + 1);
            }
            else
            {
                glowObj.transform.SetSiblingIndex(Mathf.Max(0, canvas.transform.childCount - 2));
            }

            return img;
        }

        private static void SetupUiOnlyOilLampFlicker(Graphic uiGlowGraphic)
        {
            if (uiGlowGraphic != null)
            {
                OilLampFlicker2D flicker = uiGlowGraphic.GetComponent<OilLampFlicker2D>();
                if (flicker == null)
                {
                    flicker = uiGlowGraphic.gameObject.AddComponent<OilLampFlicker2D>();
                }

                SerializedObject so = new SerializedObject(flicker);
                SerializedProperty propLamp = so.FindProperty("oilLampLight");
                SerializedProperty propAmbient = so.FindProperty("ambientGlobalLight");
                SerializedProperty propUiGlow = so.FindProperty("uiLampGlowGraphic");
                if (propLamp != null) propLamp.objectReferenceValue = null;
                if (propAmbient != null) propAmbient.objectReferenceValue = null;
                if (propUiGlow != null) propUiGlow.objectReferenceValue = uiGlowGraphic;
                so.ApplyModifiedPropertiesWithoutUndo();
                EditorUtility.SetDirty(flicker);
            }

            // Vô hiệu hóa cụm _Lighting2D thừa vì Canvas dùng Screen Space - Overlay
            GameObject lightingRoot = GameObject.Find("_Lighting2D");
            if (lightingRoot != null)
            {
                lightingRoot.SetActive(false);
                EditorUtility.SetDirty(lightingRoot);
            }
        }

        // ============================================================
        // 3. SINH TEXTURE PROCEDURAL SEAMLESS (512x512)
        // ============================================================

        private static Texture2D GenerateBurnNoiseTexture(string assetPath, int size)
        {
            Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false, true);
            Color32[] pixels = new Color32[size * size];

            for (int y = 0; y < size; y++)
            {
                float v = (float)y / size;
                for (int x = 0; x < size; x++)
                {
                    float u = (float)x / size;
                    float n = TileableFbm(u, v, basePeriod: 6, octaves: 5, seed: 19);
                    // Kéo tương phản mượt trên toàn dải [0..1] để vết cháy giấy sắc nét, tự nhiên
                    n = SmoothStep01(0.12f, 0.88f, n);
                    byte b = (byte)Mathf.Clamp(Mathf.RoundToInt(n * 255f), 0, 255);
                    pixels[y * size + x] = new Color32(b, b, b, 255);
                }
            }

            tex.SetPixels32(pixels);
            tex.Apply();
            SavePngAndConfigure(tex, assetPath, TextureImporterType.Default, sRgb: false, TextureWrapMode.Repeat);
            Object.DestroyImmediate(tex);

            return AssetDatabase.LoadAssetAtPath<Texture2D>(assetPath);
        }

        private static Texture2D GeneratePaperGrainTexture(string assetPath, int size)
        {
            Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false, true);
            Color32[] pixels = new Color32[size * size];

            for (int y = 0; y < size; y++)
            {
                float v = (float)y / size;
                for (int x = 0; x < size; x++)
                {
                    float u = (float)x / size;
                    // Vân giấy dó thủ công mềm mịn: mảng bột giấy + thớ sợi dài ngang/dọc + độ nhám nhẹ (không tạo hạt nhiễu gắt)
                    float mottling = TileableFbm(u, v, basePeriod: 4, octaves: 4, seed: 109);
                    float fiberH = TileableValueNoise(u * 8f, v * 52f, 8, 52, 57);
                    float fiberV = TileableValueNoise(u * 48f, v * 8f, 48, 8, 83);
                    float fineTooth = TileableValueNoise(u * 44f, v * 44f, 44, 44, 31);

                    float combined = mottling * 0.44f + fiberH * 0.22f + fiberV * 0.19f + fineTooth * 0.15f;
                    // Giữ tương phản mềm quanh 0.5 để lớp giấy dó hài hòa trên nền đen mực tàu
                    float centered = Mathf.Clamp01(0.5f + (combined - 0.5f) * 0.95f);
                    byte b = (byte)Mathf.Clamp(Mathf.RoundToInt(centered * 255f), 0, 255);
                    pixels[y * size + x] = new Color32(b, b, b, 255);
                }
            }

            tex.SetPixels32(pixels);
            tex.Apply();
            SavePngAndConfigure(tex, assetPath, TextureImporterType.Default, sRgb: false, TextureWrapMode.Repeat);
            Object.DestroyImmediate(tex);

            return AssetDatabase.LoadAssetAtPath<Texture2D>(assetPath);
        }

        private static Texture2D GenerateKinhChieuMaskTexture(string assetPath, int size)
        {
            Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false, true);
            Color32[] pixels = new Color32[size * size];

            for (int y = 0; y < size; y++)
            {
                float v = (float)y / (size - 1);
                for (int x = 0; x < size; x++)
                {
                    float u = (float)x / (size - 1);
                    float dx = (u - 0.5f) * 2f;
                    float dy = (v - 0.5f) * 2f;
                    float dist = Mathf.Sqrt(dx * dx + dy * dy);
                    float angle = Mathf.Atan2(dy, dx);

                    // Nhiễu nét cọ mực quanh chu vi vòng tròn
                    float angleNorm = (angle + Mathf.PI) / (Mathf.PI * 2f);
                    float brushEdge = TileableValueNoise(angleNorm * 14f, 0.5f, 14, 4, 211)
                                    * 0.65f + TileableValueNoise(angleNorm * 28f, 1.5f, 28, 4, 307) * 0.35f;
                    float radius = 0.84f + (brushEdge - 0.5f) * 0.11f;
                    float mask = 1f - SmoothStep01(radius - 0.11f, radius + 0.05f, dist);

                    byte b = (byte)Mathf.Clamp(Mathf.RoundToInt(mask * 255f), 0, 255);
                    pixels[y * size + x] = new Color32(b, b, b, 255);
                }
            }

            tex.SetPixels32(pixels);
            tex.Apply();
            SavePngAndConfigure(tex, assetPath, TextureImporterType.Default, sRgb: false, TextureWrapMode.Clamp);
            Object.DestroyImmediate(tex);

            return AssetDatabase.LoadAssetAtPath<Texture2D>(assetPath);
        }

        private static void GenerateOilLampGlowSprite(string assetPath, int size)
        {
            Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            Color32[] pixels = new Color32[size * size];

            for (int y = 0; y < size; y++)
            {
                float v = (float)y / (size - 1);
                for (int x = 0; x < size; x++)
                {
                    float u = (float)x / (size - 1);
                    float dx = (u - 0.5f) * 2f;
                    float dy = (v - 0.5f) * 2f;
                    float dist = Mathf.Clamp01(Mathf.Sqrt(dx * dx + dy * dy));
                    // Quầng sáng đèn dầu mềm tự nhiên (falloff bậc 2.2)
                    float falloff = Mathf.Pow(1f - dist, 2.2f);
                    byte a = (byte)Mathf.Clamp(Mathf.RoundToInt(falloff * 255f), 0, 255);
                    pixels[y * size + x] = new Color32(255, 255, 255, a);
                }
            }

            tex.SetPixels32(pixels);
            tex.Apply();
            SavePngAndConfigure(tex, assetPath, TextureImporterType.Sprite, sRgb: true, TextureWrapMode.Clamp);
            Object.DestroyImmediate(tex);
        }

        private static void SavePngAndConfigure(
            Texture2D tex,
            string assetPath,
            TextureImporterType importerType,
            bool sRgb,
            TextureWrapMode wrapMode)
        {
            byte[] png = tex.EncodeToPNG();
            File.WriteAllBytes(assetPath, png);

            AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceUpdate);
            TextureImporter importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
            if (importer != null)
            {
                importer.textureType = importerType;
                importer.sRGBTexture = sRgb;
                importer.mipmapEnabled = false;
                importer.filterMode = FilterMode.Bilinear;
                importer.wrapMode = wrapMode;
                importer.maxTextureSize = 512;
                importer.textureCompression = TextureImporterCompression.Uncompressed;
                importer.SaveAndReimport();
            }
        }

        private static float SmoothStep01(float edge0, float edge1, float x)
        {
            float t = Mathf.Clamp01((x - edge0) / Mathf.Max(0.00001f, edge1 - edge0));
            return t * t * (3f - 2f * t);
        }

        private static float TileableFbm(float u, float v, int basePeriod, int octaves, int seed)
        {
            float sum = 0f;
            float amp = 0.5f;
            float norm = 0f;
            int period = basePeriod;

            for (int i = 0; i < octaves; i++)
            {
                sum += amp * TileableValueNoise(u * period, v * period, period, period, seed + i * 37);
                norm += amp;
                period *= 2;
                amp *= 0.5f;
            }

            return norm > 0f ? sum / norm : 0.5f;
        }

        private static float TileableValueNoise(float x, float y, int periodX, int periodY, int seed)
        {
            int x0 = Mathf.FloorToInt(x);
            int y0 = Mathf.FloorToInt(y);
            float tx = x - x0;
            float ty = y - y0;
            float sx = tx * tx * (3f - 2f * tx);
            float sy = ty * ty * (3f - 2f * ty);

            int ix0 = Mod(x0, periodX);
            int ix1 = Mod(x0 + 1, periodX);
            int iy0 = Mod(y0, periodY);
            int iy1 = Mod(y0 + 1, periodY);

            float v00 = Hash2D(ix0, iy0, seed);
            float v10 = Hash2D(ix1, iy0, seed);
            float v01 = Hash2D(ix0, iy1, seed);
            float v11 = Hash2D(ix1, iy1, seed);

            float nx0 = Mathf.Lerp(v00, v10, sx);
            float nx1 = Mathf.Lerp(v01, v11, sx);
            return Mathf.Lerp(nx0, nx1, sy);
        }

        private static int Mod(int value, int period)
        {
            int r = value % period;
            return r < 0 ? r + period : r;
        }

        private static float Hash2D(int x, int y, int seed)
        {
            unchecked
            {
                uint h = (uint)(x * 374761393 + y * 668265263 + seed * 1442695041);
                h = (h ^ (h >> 13)) * 1274126177u;
                h ^= h >> 16;
                return (h & 0x00FFFFFFu) / 16777215f;
            }
        }
    }
}
#endif
