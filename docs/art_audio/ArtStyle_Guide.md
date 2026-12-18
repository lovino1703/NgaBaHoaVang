# ART STYLE GUIDE — NGÃ BA HÓA VÀNG

> **Vai trò:** Tài liệu chuẩn hóa mỹ thuật & hậu kỳ cho Bước 6–7 (Art AI 2D + Shader/URP 2D Lights).  
> **Đối chiếu:** `docs/GDD.md` (Mục 5.2, 6.4), `RULES.md`, `docs/handoff/coder.md`.  
> **Đích xuất bản:** PC Windows — Unity 2022.3.16f1 LTS (URP 2D), chuẩn khung hình **16:9 (`1920x1080`)**.

---

## 1. ĐỊNH HƯỚNG PHONG CÁCH CHỦ ĐẠO

- **Phong cách:** **Tranh màu nước tối pha nét mực tàu & chất khắc gỗ dân gian Việt Nam cách điệu** (*Dark Vietnamese folk watercolor + sumi ink wash*).
- **Cảm giác thị giác:** Ấm áp gần gũi dưới ánh đèn dầu trong tiệm vàng mã cổ, tương phản với sương sông đêm lạnh lẽo ngoài ô cửa gỗ. U tịch, bí ẩn — **tuyệt đối không** dùng phong cách anime bóng bẩy, 3D render hay jumpscare máu me.
- **3 quy tắc đồng nhất cho quy trình Solo Dev + AI:**
  1. **Khóa 4 tông màu:** Mọi asset sinh ra đều chỉ nằm trong dải màu mục 2; không để màu neon, tím/hồng hiện đại hoặc xanh dương gắt lọt vào cảnh.
  2. **Đường nét & ánh sáng thống nhất:** Nét viền mực tàu khô không đều tay; nguồn sáng chính luôn chiếu từ **dưới–trái lên** (ánh đèn dầu trên quầy), phần lưng/viền hắt ánh lạnh sương đêm từ cửa sổ.
  3. **Hợp nhất bằng hậu kỳ trong Unity:** Mọi tranh sau khi tách nền đều đi qua cùng một lớp **Paper Grain Overlay** (`6–10%`), **URP 2D Color Grading** và **URP 2D Oil Lamp Light** để trông như cùng một họa sĩ vẽ.

---

## 2. BẢNG MÀU 4 TÔNG CHÍNH THỨC (LOCKED PALETTE)

Khớp trực tiếp với mã màu đã dùng trong `GameplayScene` (`Step2PrototypeSetupTool.cs`):

| Tông màu | Tên chuẩn | Mã HEX | Unity Color (`RGBA`) | Vai trò & Cách dùng |
| :--- | :--- | :---: | :---: | :--- |
| **1. Vàng giấy dó cũ** | `DoPaper` *(Chính)* | `#E6D5A9` | `(0.902, 0.835, 0.663, 1)` | Chữ thoại chính, trang Sổ Hóa Vàng, nền giấy bùa, Đò Giấy. |
| | `WarmGold` *(Nhấn ấm)* | `#E8C56E` | `(0.910, 0.773, 0.431, 1)` | Ánh đèn dầu, nến Dương Khí, từ khóa gợi ý, đốm sáng siêu thoát. |
| | `DoPaperDark` *(Bóng giấy)* | `#C2AD80` | `(0.760, 0.680, 0.500, 1)` | Trang phụ sổ, mép giấy ố, bóng đổ trên giấy vàng mã. |
| **2. Đỏ son** | `Vermilion` *(Chính)* | `#B83227` | `(0.722, 0.196, 0.153, 1)` | Nét chữ bùa, mực đỏ ông nội, từ khóa nguy hiểm, nút Trấn yểm, ấn triện. |
| | `DriedBlood` *(Sẫm)* | `#731A24` | `(0.450, 0.100, 0.140, 1)` | Nút Giao Đò Làm Lễ (Đêm 4), vết cháy ác linh, viền cảnh báo cao trào. |
| **3. Đen mực tàu** | `InkBlack` *(Chính)* | `#181A1B` | `(0.094, 0.102, 0.106, 1)` | Nét viền mực, nền hộp thoại (`alpha 0.94`), bóng `Normal`, chữ trên giấy dó. |
| | `WoodDark` *(Gỗ cũ)* | `#33251B` | `(0.200, 0.145, 0.105, 1)` | Khung ô cửa gỗ, mặt quầy tiệm, bìa sổ, hộp khay bùa. |
| **4. Xanh rêu / Sương sông** | `RiverMoss` *(Chính)* | `#25332F` | `(0.145, 0.200, 0.184, 1)` | Trời đêm ngoài ô cửa, vách tường ẩm, bầu không khí bến sông. |
| | `SpiritMist` *(Sương nhạt)* | `#8FA8A1` | `(0.561, 0.659, 0.631, 1)` | Hào quang vong linh thiện, bóng `FaintSpirit` (`alpha 0.45`), sương mù. |

- **Tỷ lệ phân bổ màu trên màn hình (60 – 25 – 10 – 5):** `60%` Đen mực & Gỗ tối (tạo khung tối tập trung vào khách) · `25%` Xanh rêu/Sương sông (chiều sâu đêm & không khí ẩm) · `10%` Vàng giấy dó & Đèn dầu (khu vực đọc chữ, mặt khách, mặt bàn) · `5%` Đỏ son (chỉ dùng cho điểm nhấn bùa chú, cảnh báo, cao trào).

### Biến thiên ánh sáng URP 2D theo 5 Đêm (`NightConfigSO`)

| Đêm | Âm lịch | `ambientLightColor` (HEX) | `ambientLightIntensity` | `oilLampIntensity` | `rainIntensity` | Không khí thị giác |
| :-: | :--- | :---: | :---: | :---: | :---: | :--- |
| **1** | 11/7 | `#3D4A4D` | `0.55` | `1.25` | `0.25` | Tiệm ấm nhẹ, mưa lất phất, sương loãng. |
| **2** | 12/7 | `#2F403C` | `0.48` | `1.20` | `0.45` | Sương xanh rêu dày hơn, mưa rõ hạt, đèn hơi chập chờn. |
| **3** | 13/7 | `#283534` | `0.42` | `1.15` | `0.60` | Bóng đổ sâu hơn, sắc lạnh tăng mạnh khi gặp khách đặc biệt. |
| **4** | 14/7 | `#242B2D` | `0.36` | `1.35` *(flicker mạnh)* | `0.80` | Áp lực cao nhất, tương phản đèn dầu – bóng tối gắt, bão gần tới. |
| **5** | 15/7 | `#1E2E2C` *(dịu ấm khi siêu thoát)* | `0.38` | `1.30` | `0.70` | Huyền ảo; mỗi oán linh lên Đò Siêu Thoát tăng nhẹ ánh vàng góc phải. |

---

## 3. KÍCH THƯỚC, TỈ LỆ SPRITE & IMPORT CHUẨN UNITY 2D (16:9)

- **Canvas chuẩn:** `1920 x 1080` (`UI Scale Mode: Scale With Screen Size`, `Match: 0.5`).
- **Pixels Per Unit (PPU):** `100` cho mọi sprite 2D.
- **Định dạng file:** `.png` (RGBA 32-bit, trong suốt sạch với sprite tách nền; RGB 24-bit không alpha với BG/CG toàn màn hình).

| Nhóm Asset | Kích thước chuẩn (px) | Tỉ lệ | Pivot / Căn khung | Khớp vị trí trong `GameplayScene` |
| :--- | :---: | :---: | :--- | :--- |
| **Background toàn màn / MainMenu** | `1920 x 1080` | `16:9` | Center `(0.5, 0.5)` | `ShopBackground` / `MainMenuScene` |
| **Lớp Khung cửa gỗ & Mặt bàn** | `1920 x 1080` | `16:9` | Center `(0.5, 0.5)` | Khớp anchor ô cửa `X: 0.24..0.76`, bàn `Y: 0..0.36` |
| **Chân dung khách (`Base` & `Revealed`)** | `720 x 960` | `3:4` | Bottom Center `(0.5, 0)` | `CustomerRoot` (`X: 0.36..0.64`, `Y: 0.36..0.85`). Mắt ở `65–72%` chiều cao, chừa `8%` mép trên cho `NamePlate`. |
| **Bóng khách trên vách (`shadowSprite`)** | `520 x 840` | `~5:8` | Bottom Center `(0.5, 0)` | `WallShadow` (`X: 0.56..0.72`, `Y: 0.38..0.84`). Xuất màu **trắng/xám trung tính hoặc đen thuần** để code tint màu không lệch sắc. |
| **Vật phẩm đặt quầy (`counterItem`)** | `512 x 384` | `4:3` | Center `(0.5, 0.5)` | `CounterItemSlot` (`X: 0.41..0.59`, `Y: 0.22..0.35`). Chừa `15%` lề dưới cho nhãn tên. |
| **6 Lá Bùa (`TalismanDataSO.icon`)** | `256 x 512` | `1:2` | Center `(0.5, 0.5)` | `TalismanTray_Left` & `InterNightShopUI` (`preserveAspect = true`). |
| **Icon 4 Món lễ & Vật chứng** | `256 x 256` | `1:1` | Center `(0.5, 0.5)` | `OfferingPickerPopup` & `LedgerUI`. |
| **Chiếc Đò Giấy (`FerryBoatSlot`)** | `640 x 360` | `16:9` | Bottom Center `(0.5, 0)` | `FerryBoatSlot` (`X: 0.78..0.96`, `Y: 0.22..0.35`). |
| **Đốm sáng / Hình nhân trên Đò** | `128 x 128` | `1:1` | Center `(0.5, 0.5)` | `SpiritOrb_1..N` trên thân Đò Siêu Thoát. |
| **Nến Dương Khí (HUD)** | `96 x 144` | `2:3` | Bottom Center `(0.5, 0)` | `TopHUD` (`Candle_1..4`). |
| **UI Icons nhỏ (Hương Hỏa, Sổ, Hộ Thân)** | `128 x 128` | `1:1` | Center `(0.5, 0.5)` | `TopHUD` & nút chức năng. |
| **UI Panels 9-Slice (Khung thoại, Sổ, Nút)** | `512 x 256` hoặc `512 x 512` | `2:1` / `1:1` | Center + `Sprite Border` | Viền gỗ/giấy dó kéo giãn không méo góc. |
| **CG Ending (`EndingSlideData.cgSprite`)** | `1920 x 1080` | `16:9` | Center `(0.5, 0.5)` | `EndingScene`. **Chừa `20%` cạnh dưới tối dịu** để đặt phụ đề dẫn chuyện. |
| **Thumbnail Ending Gallery** | `640 x 360` | `16:9` | Center `(0.5, 0.5)` | Crop/resize trực tiếp từ CG key-art của từng Ending. |
| **Shader / VFX Texture (Noise, Grain, Mask)** | `512 x 512` | `1:1` | Center `(0.5, 0.5)` | Seamless tile cho Paper Grain, Burn Dissolve, Kính Chiếu. |

### Cấu hình Texture Importer chuẩn trong Unity
- **Mọi Sprite nhân vật / UI / Bùa / Vật phẩm / CG:** `Texture Type: Sprite (2D and UI)` · `Pixels Per Unit: 100` · `Generate Mip Maps: OFF` · `Filter Mode: Bilinear` · `Wrap Mode: Clamp` · `sRGB: ON`.
- **Max Size & Compression:** BG/CG `2048` (`Normal Quality`) · Chân dung `1024` (`High Quality`) · Bùa/Vật phẩm/UI `512` (`High Quality`) · Icon nhỏ `256` (`None` nếu bị nhòe viền mảnh).
- **Shader Noise / Mask (`FX_*`):** `Texture Type: Default` · `sRGB: OFF` · `Wrap Mode: Repeat` (trừ `KinhChieu_Mask` để `Clamp`).

---

## 4. BỘ PROMPT MẪU ĐỒNG NHẤT PHONG CÁCH (AI PROMPT KIT)

> **Nguyên tắc dùng:** Luôn ghép `[MÔ TẢ ĐỐI TƯỢNG]` + **`MASTER STYLE SUFFIX`**, và dán cố định **`MASTER NEGATIVE PROMPT`** cho mọi lần sinh ảnh.

### 4.1. Master Style Suffix & Master Negative Prompt (Khóa cố định)

**`MASTER STYLE SUFFIX`** *(copy nguyên khối vào cuối mọi prompt)*:
```text
dark Vietnamese folk watercolor painting blended with sumi ink brush lineart and subtle woodblock print texture, strict 4-color muted palette of aged cream Do paper (#E6D5A9), vermilion red (#B83227), sumi ink black (#181A1B), and damp river moss green (#25332F), moody warm oil lamp rim light from bottom-left, hand-painted brush strokes, textured handmade paper grain, eerie quiet spiritual atmosphere, 2D indie narrative mystery game illustration
```

**`MASTER NEGATIVE PROMPT`** *(copy nguyên khối vào ô Negative)*:
```text
anime, chibi, 3D render, CGI, glossy plastic, photorealistic photography, neon colors, purple, cyan, bright saturated rainbow colors, flat corporate vector art, western gothic vampire, gore splatter, modern clothing logos, watermark, readable text, blurry, cropped head, extra fingers, distorted face
```

---

### 4.2. 7 Template Prompt Thực Chiến (Điền `[...]` để sản xuất ngay)

#### (1) Chân dung khách — `Base` (`720x960`, tỉ lệ `3:4`)
```text
Half-body front-facing 2D game character portrait of [TUỔI, GIỚI TÍNH, NGHỀ NGHIỆP VIỆT NAM, TRANG PHỤC TRUYỀN THỐNG/BÌNH DÂN], [BIỂU CẢM & ĐẶC ĐIỂM NHỎ], standing behind a wooden counter looking slightly toward viewer, centered composition with headroom above head, isolated on solid flat dark #25332F background for clean cutout, [MASTER STYLE SUFFIX]
```
- **Quy tắc tạo `Revealed` (khách bị vạch trần / soi Kính Chiếu):** **Không tạo prompt mới từ đầu.** Dùng **Img2Img / Inpaint** trực tiếp từ ảnh `Base` (denoise `0.35–0.50`) và chỉ đổi chi tiết ẩn: thêm bùn sông đen & rong rêu ở cổ áo/cổ tay, mắt trũng/biểu cảm hoảng loạn, nứt lớp da giả, ánh đỏ son hắt lên mặt — đảm bảo khi swap `baseSprite -> revealedSprite` nhân vật không bị "nhảy" vị trí.

#### (2) Bóng trên vách — `Shadow` (`520x840`)
```text
Minimalist single-color ink silhouette shadow cast on an old wall of [DÁNG NGƯỜI THƯỜNG / DÁNG MỜ SƯƠNG VONG THIỆN / HÌNH BÓNG MÉO MÓ DỊ DẠNG KÉO DÀI MÓNG VUỐT], rough dry sumi ink watercolor edges, pure dark silhouette on flat solid white background for alpha extraction, no facial details, no color
```

#### (3) Vật phẩm trên quầy & 4 Món lễ vàng mã (`512x384` / `256x256`)
```text
Single 2D game inventory item illustration of [TÊN VẬT PHẨM VIỆT NAM CŨ, Vd: stack of traditional Vietnamese votive joss paper money and incense sticks], slightly angled top-down 3/4 view, clear ink outline, centered with margin, isolated on solid flat white background for clean cutout, [MASTER STYLE SUFFIX]
```

#### (4) 6 Lá Bùa (`256x512`, tỉ lệ `1:2` dọc)
```text
Vertical rectangular traditional Vietnamese paper talisman charm, straight front-facing 2D flat view, aged crinkled yellow Do paper (#E6D5A9) with slightly charred torn edges, hand-brushed vermilion red (#B83227) and sumi ink (#181A1B) mystical folk symbol of [BIỂU TƯỢNG RIÊNG CỦA LÁ BÙA], centered isolated on solid dark #181A1B background, no modern letters, [MASTER STYLE SUFFIX]
```

#### (5) Chiếc Đò Giấy (`640x360`, tỉ lệ `16:9`)
- **Đò Giấy Không Người (Đêm 1–4):**
```text
Side-angle 2D game prop of an empty handmade Vietnamese votive paper ferry boat crafted from aged yellow Do paper and thin bamboo strips, weathered fragile look, tiny vermilion red ink seal on the bow, no passengers, lonely eerie aura, isolated on solid flat #181A1B background, [MASTER STYLE SUFFIX]
```
- **Đò Siêu Thoát (Đêm 5 — Img2Img từ Đò Không Người):**
```text
Same handmade Vietnamese paper ferry boat transformed into a sacred liberation vessel, adorned with a softly glowing warm gold lotus lantern (#E8C56E) at the bow and a vermilion paper ferry tag, gentle warm serene light radiating from the boat, isolated on solid flat #181A1B background, [MASTER STYLE SUFFIX]
```

#### (6) Nền Quầy Hàng / Main Menu (`1920x1080`, tỉ lệ `16:9`)
```text
Wide 16:9 interior background of an old rural Vietnamese votive paper shop at night during seventh lunar month, dark weathered wooden counter in foreground bottom third, central open wooden window looking out at a misty dark river pier in light rain, hanging yellow paper lanterns, warm flickering oil lamp glow on the left counter, muted dark moody composition leaving clean space in center window, [MASTER STYLE SUFFIX]
```

#### (7) 5 CG Ending (`1920x1080`, tỉ lệ `16:9`)
```text
Cinematic 16:9 storybook ending illustration of [MÔ TẢ CẢNH KẾT CỤ THỂ], atmospheric depth, bottom 20 percent subtly darkened for subtitle readability, emotional Vietnamese folk painting mood, [MASTER STYLE SUFFIX]
```
*(Riêng **True Ending — Slide cuối `Chuyến Đò Bình Yên`**: nới nhẹ ánh bình minh vàng ấm `#E8C56E` + giấy dó sáng `#E6D5A9` trên nền sương sớm `#8FA8A1`, giữ nguyên nét màu nước & mực tàu để tạo cảm giác giải tỏa nhưng vẫn cùng một thế giới mỹ thuật).*

---

## 5. QUY TRÌNH HẬU KỲ NHANH (5 PHÚT/BATCH ĐỂ ĐỒNG BỘ 100%)

1. **Tách nền sạch (Cutout):** Tách nền bằng công cụ tách nền AI hoặc Photoshop; xử lý viền trắng/xám thừa (*Defringe / Contract Selection 1px*) để không bị lộ viền khi đặt lên nền đêm `#181A1B`.
2. **Chuẩn hóa kích thước & căn lề:** Resize hàng loạt theo đúng bảng Mục 3; kiểm tra nhanh tất cả chân dung khách bằng 1 file khung mẫu `720x960` có đường gióng tầm mắt (`68%`) để khách đứng đều nhau qua ô cửa.
3. **Đồng bộ màu tự động trong Unity (không cần chỉnh màu tay từng ảnh):**
   - Đặt 1 `Global Volume` (URP) với `Color Adjustments` (`Saturation: -10`, `Contrast: +8`, `Color Filter` ám ấm nhẹ `#F7EFE0`) + `Vignette` (`Intensity: 0.32`, màu `#121514`).
   - Đặt 1 `RawImage` phủ toàn màn hình (`Raycast Target = OFF`) dùng `FX_PaperGrain_Tile.png` chế độ tint trắng `alpha 0.06–0.09` để mọi sprite và UI đều ăn chung vân giấy dó.
   - Gắn `Light 2D (Point Light)` màu `#E8C56E` tại vị trí đèn dầu bên trái bàn với script rung nhẹ cường độ (`±8%` theo sóng sin/Perlin).
