# HƯỚNG DẪN GẮN NHANH VFX & URP 2D LIGHTING — BƯỚC 7

> **Phạm vi:** Toàn bộ Shader, Material, Texture procedural và Editor tool nằm trong `Assets/_Game/Shaders/`, kèm `Assets/_Game/Scripts/VFX/OilLampFlicker2D.cs`.  
> **Tương thích:** Unity `2022.3.16f1 LTS` · URP 2D `14.0.9` · hỗ trợ cả **Unity UI (`Image`/`RawImage`, `ScreenSpaceOverlay`)** lẫn **2D `SpriteRenderer`**.

---

## 1. Khởi tạo nhanh trong 2 cú bấm (Editor Tool)

Mở Unity Editor, chờ compile xong rồi chạy 2 menu sau trên thanh menu:

1. **`NgaBaHoaVang -> 7a. Tao Texture & Material VFX Buoc 7`**
   - Tự tạo 4 texture mẫu trong `Assets/_Game/Shaders/Textures/`:
     - `FX_BurnDissolve_Noise.png` (`512x512`, seamless, `sRGB = OFF`, `Repeat`)
     - `FX_PaperGrain_Tile.png` (`512x512`, seamless vân giấy dó, `sRGB = OFF`, `Repeat`)
     - `FX_KinhChieu_Mask.png` (`512x512`, mask tròn nét cọ, `sRGB = OFF`, `Clamp`)
     - `FX_OilLamp_RadialGlow.png` (`256x256`, Sprite quầng sáng đèn dầu cho UI)
   - Tự tạo 3 Material đã chỉnh sẵn bảng 4 tông màu GDD trong `Assets/_Game/Shaders/Materials/`:
     - `MAT_TalismanBurn.mat`
     - `MAT_KinhChieuReveal.mat`
     - `MAT_PaperGrainVignette.mat`

2. **`NgaBaHoaVang -> 7b. Gan Nhanh PaperGrain & OilLamp Vao Scene Dang Mo`**
   - Mở `GameplayScene.unity` (và lặp lại cho `MainMenuScene.unity`, `EndingScene.unity` nếu muốn đồng nhất Paper Grain + Vignette cả 3 Scene).
   - Menu tự thêm:
     - `PaperGrainVignetteOverlay` (`RawImage` phủ full màn hình ở trên cùng Canvas, **`Raycast Target = OFF`**).
     - `OilLampGlow_UI` (quầng sáng đèn dầu ấm góc trái quầy, **`Raycast Target = OFF`** — hiện ngay trên `ScreenSpaceOverlay` Canvas).
     - `_Lighting2D/GlobalLight_2D` (tự tái dùng nếu Scene đã có) + `_Lighting2D/OilLamp_Light2D` (`Light2D` Point màu `#E8C56E` gắn sẵn `OilLampFlicker2D`).
   - Bấm **Play (▶)** để kiểm tra, rồi nhấn **`Ctrl + S`** để lưu Scene.

---

## 2. Cách gắn & tinh chỉnh từng hiệu ứng

### (1) Đốt cháy lá bùa — `MAT_TalismanBurn.mat` (`NBHV_TalismanBurnDissolve.shader`)
- **Gắn nhanh:** Kéo `MAT_TalismanBurn.mat` vào ô **Material** của UI `Image` lá bùa (hoặc `SpriteRenderer` lá bùa).
- **Test ngay trong Inspector:** Kéo thanh **`_DissolveAmount`** từ `0` → `1` để xem giấy bùa cháy lan từ đáy lên với 3 tầng màu: xém **Đen mực tàu** (`#181A1B`) → lửa **Đỏ son** (`#B83227` / `#731A24`) → đầu than **Vàng ấm** (`#E8C56E`).
- **Gợi ý điều khiển bằng code (khi đốt bùa):**
  - Tạo bản sao material riêng cho lá bùa đang cháy (`var mat = new Material(image.material); image.material = mat;`) để không làm cháy chung các lá bùa khác.
  - Tăng `mat.SetFloat("_DissolveAmount", t)` từ `0f` lên `1f` trong `0.6–0.9s`.
  - Có thể truyền `mat.SetColor("_BurnColorHot", talismanData.burnGlowColor * 2f)` để mỗi lá bùa ánh sắc riêng theo `TalismanDataSO`.

### (2) Soi Kính Chiếu — `MAT_KinhChieuReveal.mat` (`NBHV_KinhChieuReveal.shader`)
Hỗ trợ **2 cách gắn** (chọn 1 trong 2 tùy bố cục):

- **Cách A — 1 lớp ảnh duy nhất (trực tiếp lên `CustomerPortrait`):**
  1. Kéo `MAT_KinhChieuReveal.mat` vào `CustomerPortrait` (`Image`).
  2. Để `_RevealOnlyMode = OFF`.
  3. Gán texture `revealedSprite.texture` vào ô **`_RevealTex`**.
  4. Kéo `_LensCenter` (`X, Y` trong `0..1`) và `_LensRadius` (`0.20–0.30`) để soi vùng ẩn.

- **Cách B — 2 lớp ảnh xếp chồng (không cần đổi logic `CustomerStageUI`):**
  1. Tạo 1 `Image` con nằm đè lên `CustomerPortrait` (Stretch Full), gán sprite `revealedSprite`.
  2. Gán `MAT_KinhChieuReveal.mat` (hoặc duplicate thành `MAT_KinhChieuReveal_Overlay.mat`) và bật **`_RevealOnlyMode = ON`**.
  3. Tắt `Raycast Target` trên `Image` con. Chỉ phần ảnh bên trong vòng tròn `_LensCenter` / `_LensRadius` sẽ hiện ra cùng viền vàng–đỏ son.

- **Lưu ý tỉ lệ khung hình:** `_AspectRatio = 0.75` là chuẩn cho chân dung `720x960` (`3:4`). Nếu soi **vật phẩm trên quầy** (`512x384`, tỉ lệ `4:3`), chỉnh `_AspectRatio = 1.333` để vòng tròn soi luôn tròn đều.
- **Thuộc tính điều khiển từ code:**
  - `mat.SetVector("_LensCenter", new Vector4(uvX, uvY, 0f, 0f));`
  - `mat.SetFloat("_LensRadius", radius);`
  - `mat.SetFloat("_LensActive", 1f);` *(đặt `0f` để tắt sạch vòng soi)*

### (3) Lớp phủ Paper Grain + Vignette — `MAT_PaperGrainVignette.mat`
- **Thông số mặc định khớp `ArtStyle_Guide.md` (đã hiệu chỉnh cho Linear Color Space):**
  - `_GrainIntensity = 0.070`, `_GrainContrast = 0.85` (vân giấy dó dịu mịn, không gây nhiễu hạt trên nền tối `#181A1B`).
  - `_VignetteIntensity = 0.32`, `_VignetteColor = #121514`.
  - `_WarmWashStrength = 0.012` (`#F7EFE0` thiên góc đèn dầu dưới–trái) + `_MistCornerStrength = 0.065` (`#25332F` sương xanh rêu góc trên–phải).
- **Khi có bộ Art AI chính thức (Bước 6):** Nếu muốn đổi sang texture vẽ tay/scan thật, chỉ cần kéo file vào `_GrainTex` (giữ `sRGB = OFF`, `Wrap Mode = Repeat`). Nếu ảnh AI hơi gắt màu, tăng nhẹ `_WarmWashStrength` lên `0.045–0.06`.
- **Gắn thủ công không cần Editor tool:** Tạo `UI -> Raw Image` tên `PaperGrainVignetteOverlay` ở cuối Canvas, `Stretch Full`, tắt `Raycast Target`, gán `MAT_PaperGrainVignette.mat` vào `Material`.

### (4) Ánh sáng đèn dầu URP 2D — `OilLampFlicker2D.cs`
- **Gắn thủ công:**
  1. Tạo `Light -> Spot Light 2D` (đổi `Light Type` thành `Point`, góc `360°`, màu `#E8C56E`, `Intensity = 1.25`, `Outer Radius = 6.5`, `Falloff = 0.65`) đặt ở góc trái quầy hàng.
  2. Gắn component **`OilLampFlicker2D`** (`Assets/_Game/Scripts/VFX/OilLampFlicker2D.cs`) lên GameObject đèn dầu đó.
  3. *(Tùy chọn)* Kéo `GlobalLight_2D` vào ô `Ambient Global Light` để tự đổi sắc môi trường 5 đêm theo `NightConfigSO`.
  4. *(Tùy chọn cho Canvas Overlay)* Kéo `OilLampGlow_UI` (`Image` quầng sáng mềm, `Raycast Target = OFF`) vào ô `Ui Lamp Glow Graphic` để thấy ánh đèn rung ấm trực tiếp trên giao diện hiện tại.
- **Tích hợp sẵn với cốt truyện 5 đêm:** Script tự nghe `GameEvents.OnNightStarted` và đọc `NightConfigSO.oilLampIntensity` + `rainIntensity` (đêm mưa bão như Đêm 4 ngọn bấc sẽ chập chờn mạnh hơn).
- **Hiệu ứng Bùa Soi Bóng:** Gọi `oilLampFlicker.TriggerFlare(1.45f, 0.9f)` khi kích hoạt Bùa Soi Bóng để bấc đèn dầu bùng sáng nhẹ đổ bóng lên vách.
- **Lưu ý URP 2D Lighting trên Sprite/UI:** Các `SpriteRenderer` dùng vật liệu `Sprite-Lit-Default` sẽ nhận trực tiếp ánh sáng từ `OilLamp_Light2D` & `GlobalLight_2D`. Với `GameplayCanvas` đang ở `ScreenSpaceOverlay`, quầng `OilLampGlow_UI` đảm bảo hiệu ứng đèn dầu rung vẫn hiện rõ ngay lập tức mà không cần đổi chế độ Canvas.
