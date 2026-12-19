# IMAGE PROMPTS PACK — NGÃ BA HÓA VÀNG

> **Mục đích:** Bộ Prompt AI thực chiến để sản xuất toàn bộ Art 2D cho **Bước 6** — khóa cứng phong cách **màu nước tối pha mực tàu / khắc gỗ dân gian Việt Nam** trong **4 tông màu GDD**, khớp 100% kịch bản 50 khách (`docs/story/Night1..5_Customers.md`) và 16 khung CG của 5 Ending (`docs/story/Endings.md`).  
> **Tối ưu khối lượng Solo Dev:** Toàn bộ 50 lượt khách được phủ kín bằng **10 nhân vật cốt truyện độc bản** + **14 mẫu Archetype dùng chung thông minh** (**tổng 42 file chân dung** thay vì 100 file, đảm bảo **không có bất kỳ đêm nào bị trùng mặt khách trong cùng một đêm**).

---

## 0. KHỐI PROMPT KHÓA PHONG CÁCH (BẮT BUỘC DÁN KÈM MỌI LẦN SINH ẢNH)

### 0.1. `MASTER STYLE SUFFIX` *(Nối vào cuối mọi Positive Prompt, trừ ảnh Bóng vách)*
```text
dark Vietnamese folk watercolor painting blended with sumi ink brush lineart and subtle woodblock print texture, strict 4-color muted palette of aged cream Do paper (#E6D5A9), vermilion red (#B83227), sumi ink black (#181A1B), and damp river moss green (#25332F), moody warm oil lamp rim light (#E8C56E) from bottom-left, hand-painted dry brush strokes, textured handmade paper grain, eerie quiet spiritual atmosphere, 2D indie narrative mystery game art
```

### 0.2. `MASTER NEGATIVE PROMPT` *(Khóa cố định cho mọi ảnh)*
```text
anime, chibi, 3D render, Unreal Engine, CGI, glossy plastic, photorealistic photography, neon colors, purple, magenta, cyan, bright saturated rainbow colors, flat vector clipart, western medieval gothic, gore blood splatter, modern brand logos, watermark, signature, readable text, letters, blurry, cropped head, extra fingers, deformed hands, multiple heads
```

### 0.3. Quy tắc Kỹ thuật để không bị "nhảy hình" trong Unity
1. **Tạo biến thể `Revealed` (sau khi soi/vạch trần) và `Đò Siêu Thoát`:** **Tuyệt đối không sinh Text-to-Image mới từ đầu.** Luôn lấy ảnh `Base` đưa vào **Img2Img / Inpaint** (`Denoising Strength: 0.35 – 0.48`), giữ nguyên tư thế, khung vai và vị trí đầu để khi `CustomerStageUI` đổi `baseSprite -> revealedSprite` nhân vật biến đổi mượt tại chỗ.
2. **Tách nền (Cutout):** Các prompt nhân vật, bùa, vật phẩm đều đặt trên nền đơn sắc tương phản (`#25332F` hoặc `#181A1B` hoặc trắng phẳng) để tách alpha sạch trong 1 click, sau đó co vùng chọn `1px` (*Defringe*) khử viền sáng.

---

## 1. BACKGROUND QUẦY HÀNG & MAIN MENU (`Assets/_Game/Art/Backgrounds/`)

> **Thông số chuẩn:** `1920 x 1080 px` (`16:9`), PPU `100`. Các lớp `WindowFrame` và `CounterDesk` xuất `.png` có kênh Alpha trong suốt.

| Tên file chuẩn | Kích thước | Vai trò trong Scene |
| :--- | :---: | :--- |
| `BG_Shop_NightSky.png` | `1920x1080` | Bến Cũ đêm mưa sương nhìn qua ô cửa (`WindowNightSky`, đổi tint nhẹ qua 5 đêm). |
| `BG_Shop_InnerWall.png` | `1920x1080` | Vách tiệm cũ, chừa mảng tường trống bên phải ô cửa (`X: 0.56..0.72`) để hiện `WallShadow`. |
| `BG_Shop_WindowFrame.png` | `1920x1080` | Khung cửa gỗ mở giữa màn hình (`X: 0.24..0.76`, `Y: 0.36..0.88`), đục rỗng lòng cửa. |
| `BG_Shop_CounterDesk.png` | `1920x1080` | Mặt bàn gỗ cổ tiền cảnh (`Y: 0..0.36`), phần trên `Y > 0.36` trong suốt hoàn toàn. |
| `BG_Shop_OilLamp.png` | `256x384` | Đèn dầu cổ đặt góc trái mặt bàn — tâm điểm gắn `URP 2D Point Light`. |
| `BG_MainMenu.png` | `1920x1080` | Cảnh mặt tiền Tiệm Vàng Mã Ngã Ba cuối ngõ sát Bến Cũ cho `MainMenuScene`. |

### Prompts chi tiết

**1.1. `BG_Shop_NightSky.png` (Lớp đáy ngoài ô cửa)**
```text
Wide 16:9 atmospheric exterior background viewed from inside a window, an abandoned old wooden river ferry pier in rural Vietnam at night during seventh lunar month, thick creeping river moss green fog (#25332F) over dark rippling river water (#181A1B), thin bamboo poles and wet stone steps disappearing into mist, light rain streaks, no people, empty center focus, [MASTER STYLE SUFFIX]
```

**1.2. `BG_Shop_InnerWall.png` (Vách trong tiệm & mảng tường soi bóng)**
```text
Wide 16:9 interior wall of an aged rural Vietnamese votive paper shop at night, stained damp plaster and dark weathered timber beams (#33251B), dim shelves of bundled yellow joss paper and paper offerings pushed far to the left and right edges, leaving a clean flat aged wall area on the center-right for shadow projection, warm dim ambient shadow, no characters, [MASTER STYLE SUFFIX]
```

**1.3. `BG_Shop_WindowFrame.png` (Khung ô cửa gỗ đón khách — tách alpha lòng cửa & rìa ngoài)**
```text
Front-facing 16:9 game foreground overlay of a traditional old Vietnamese dark wooden shop window frame (#33251B) with open wooden shutters latched to both sides, a faded red paper charm strip (#B83227) pasted on top lintel, center rectangular window opening completely filled with flat solid bright green chroma key for clean alpha cutout, worn wood grain ink lineart, [MASTER STYLE SUFFIX]
```

**1.4. `BG_Shop_CounterDesk.png` (Mặt bàn quầy tiền cảnh — tách alpha phần trên)**
```text
Front-facing 16:9 game UI foreground of an antique dark brown Vietnamese wooden shop counter desk (#33251B) occupying only the bottom 36 percent of the frame, slightly angled top surface showing worn wood planks and subtle ink scratches, warm oil lamp light grazing from the left side, upper 64 percent completely flat solid white for clean alpha cutout, completely empty tabletop ready for UI items, [MASTER STYLE SUFFIX]
```

**1.5. `BG_Shop_OilLamp.png` (`256x384`, tách nền alpha)**
```text
Single 2D game prop of an old Vietnamese glass and tarnished brass kerosene oil lamp with a small warm golden flame (#E8C56E) inside a ligeramente sooty glass chimney, front view, isolated on solid flat #181A1B background for clean cutout, [MASTER STYLE SUFFIX]
```

**1.6. `BG_MainMenu.png` (`MainMenuScene` toàn cảnh 16:9)**
```text
Wide 16:9 cinematic exterior illustration of an old small Vietnamese votive paper shop at a narrow alley fork next to a misty river pier at night, warm golden oil lamp light (#E8C56E) glowing through the wooden window of the shop on the right, hanging yellow paper lanterns swaying in drizzle, dark mossy river mist (#25332F) and an empty mooring post on the left leaving dark atmospheric space for menu buttons, no people, [MASTER STYLE SUFFIX]
```

---

## 2. BỘ 6 LÁ BÙA (`Assets/_Game/Art/Talismans/`)

> **Thông số chuẩn:** `256 x 512 px` (`1:2` dọc), tách nền `.png` alpha sạch (giữ mép giấy dó sờn rách tự nhiên). Khớp đúng 6 `TalismanDataSO`.

**2.1. `Tal_01_KinhChieu.png` — Bùa Kính Chiếu (`KinhChieu`, Nhóm Soi)**
```text
Vertical 1:2 traditional Vietnamese paper talisman charm, straight front 2D flat view, aged crinkled yellow Do paper (#E6D5A9) with rough handmade edges, hand-brushed vermilion red (#B83227) and sumi ink (#181A1B) folk symbol of an octagonal mystical mirror framing an all-seeing spiritual eye in the center with radiating ink lines, isolated on solid flat #181A1B background, [MASTER STYLE SUFFIX]
```

**2.2. `Tal_02_SoiBong.png` — Bùa Soi Bóng (`SoiBong`, Nhóm Soi)**
```text
Vertical 1:2 traditional Vietnamese paper talisman charm, straight front 2D flat view, aged yellow Do paper (#E6D5A9) with slightly singed corners, hand-brushed vermilion red (#B83227) and sumi ink (#181A1B) symbol of a traditional oil lamp flame casting a split Yin-Yang human shadow silhouette below it, folk woodblock linework, isolated on solid flat #181A1B background, [MASTER STYLE SUFFIX]
```

**2.3. `Tal_03_EpKhai.png` — Bùa Ép Khai / Hương Dẫn Hồn (`EpKhai`, Nhóm Ép khai)**
```text
Vertical 1:2 traditional Vietnamese paper talisman charm, straight front 2D flat view, darker tea-stained vermilion-tinted Do paper (#C2AD80 and #B83227), bold sumi ink (#181A1B) and bright vermilion brush strokes depicting three burning incense sticks with swirling binding smoke coils forming a solemn seal of truth, isolated on solid flat #181A1B background, [MASTER STYLE SUFFIX]
```

**2.4. `Tal_04_TroGao.png` — Bùa Tro Gạo (`TroGao`, Nhóm Ép khai — Mở Đêm 2)**
```text
Vertical 1:2 traditional Vietnamese ritual talisman packet, straight front 2D view, folded aged yellow Do paper (#E6D5A9) tied around the middle with a braided vermilion red thread (#B83227), stamped with a red seal, slightly open top fold revealing raw white rice grains mixed with dark gray hearth ash inside, isolated on solid flat #181A1B background, [MASTER STYLE SUFFIX]
```

**2.5. `Tal_05_HoThan.png` — Bùa Hộ Thân (`HoThan`, Nhóm Phòng thủ — Thưởng Đêm 3)**
```text
Vertical 1:2 sacred Vietnamese protective paper talisman charm, straight front 2D flat view, rich warm gold-tinted Do paper (#E8C56E), intricate symmetrical protective folk seal brushed in deep vermilion red (#B83227) and sumi ink (#181A1B) with a bold square vermilion stamp in the center, aura of warded safety, isolated on solid flat #181A1B background, [MASTER STYLE SUFFIX]
```
*(Ghi chú: Cắt 1/3 thân trên của `Tal_05_HoThan.png` xoay nhẹ thành `Tal_05_HoThan_UnderDesk.png` `256x128` cho trạng thái dán dưới mép quầy).*

**2.6. `Tal_06_TinhQuan.png` — Bùa Tịnh Quán (`TinhQuan`, Chế tạo & đốt giữa hai đêm)**
```text
Vertical 1:2 Vietnamese purification paper talisman charm, straight front 2D flat view, clean pale cream Do paper (#E6D5A9) brushed with calm sumi ink (#181A1B), vermilion accent (#B83227) and soft sage river-mist wash (#8FA8A1) depicting a tranquil lotus candle flame and rising purifying incense wisp, serene restorative mood, isolated on solid flat #181A1B background, [MASTER STYLE SUFFIX]
```

---

## 3. CHIẾC ĐÒ GIẤY, 4 MÓN LỄ & BỘ BÓNG VÁCH (`Assets/_Game/Art/Items/` & `Characters/`)

### 3.1. Chiếc Đò Giấy (Thường & Siêu Thoát)

**`Boat_01_Unmanned.png` (`640x360`, `16:9`) — Chiếc Đò Giấy Không Người (Đêm 1–4)**
```text
Side-three-quarter 2D game prop of an empty handmade traditional Vietnamese votive paper ferry boat, crafted from aged yellow Do paper (#E6D5A9) over delicate split bamboo ribs, empty hollow cabin, a single small hand-painted vermilion red ink seal mark (#B83227) on the bow, weathered and solemnly still, no passengers, isolated on solid flat #181A1B background for clean cutout, [MASTER STYLE SUFFIX]
```
*(Resize/crop vuông trên nền tối thành `Boat_04_Icon_UI.png` `256x256` để gắn vào `Offering_05_DoKhongNguoi.icon` cho sự kiện Ông Ba Hào Đêm 4).*

**`Boat_02_Liberation.png` (`640x360`, `16:9`) — Chiếc Đò Siêu Thoát (Đêm 5 — Dùng Img2Img từ `Boat_01_Unmanned.png`, denoise `0.38`)**
```text
Same handmade Vietnamese yellow Do paper ferry boat transformed into a sacred liberation boat, adorned with a warmly glowing golden paper lotus lantern (#E8C56E) hanging at the bow, a vermilion red paper ferry pass tag (#B83227) tied to the side, and fresh vermilion brush strokes along the gunwale, gentle peaceful warm golden aura, empty cabin ready to receive spirit lights, isolated on solid flat #181A1B background, [MASTER STYLE SUFFIX]
```

**`Boat_03_SpiritLight.png` (`128x128`, `1:1`) — Đốm sáng / Hình nhân siêu thoát trên khoang đò (4 slot Đêm 5)**
```text
Tiny glowing warm golden spirit orb (#E8C56E) shaped subtly like a peaceful miniature folded paper human silhouette with soft radiant watercolor halo, centered on solid flat #181A1B background for clean additive/alpha sprite cutout, [MASTER STYLE SUFFIX]
```

### 3.2. Prompt nhanh 4 Món Lễ Vàng Mã (`256x256`, `Assets/_Game/Art/Items/`)
- **`Item_Offer_TienVang.png` (`Offering_01`):** `Single 2D game item icon of bundles of traditional Vietnamese yellow and gold-foil joss paper money tied with red string next to a bundle of red incense sticks, 3/4 top-down view, isolated on flat #181A1B background, [MASTER STYLE SUFFIX]`
- **`Item_Offer_QuanAoGiay.png` (`Offering_02`):** `Single 2D game item icon of neatly folded traditional Vietnamese paper votive tunic clothes crafted from cream Do paper and muted vermilion trim, tied with bamboo twine, 3/4 top-down view, isolated on flat #181A1B background, [MASTER STYLE SUFFIX]`
- **`Item_Offer_NguaNhaGiay.png` (`Offering_03`):** `Single 2D game item icon of a small handmade Vietnamese folk votive paper horse in vermilion red and yellow Do paper beside two small paper effigy figures, 3/4 side view, isolated on flat #181A1B background, [MASTER STYLE SUFFIX]`
- **`Item_Offer_HoaDangTheDo.png` (`Offering_04`):** `Single 2D game item icon of a folded Vietnamese yellow paper lotus floating river lantern with a lit small candle inside, paired with a rectangular red-bordered wooden/paper ferry tag, 3/4 view, isolated on flat #181A1B background, [MASTER STYLE SUFFIX]`

### 3.3. Bộ 6 Bóng Vách Dùng Chung (`520x840`, `Assets/_Game/Art/Characters/`)
*(Xuất bóng xám/đen thuần tách nền trắng để `CustomerStageUI` tự nhuộm màu `Normal` vs `FaintSpirit`; với Ác linh "không có bóng" để `shadowSprite = null`)*:
- **`Shadow_Normal_Male.png` / `Shadow_Normal_Female.png` / `Shadow_Normal_Elder.png`:** `Minimalist single-color dark sumi ink wash human wall shadow silhouette of [an adult Vietnamese man / an adult Vietnamese woman / a slightly hunched elderly person], crisp natural human proportions, soft watercolor edge, solid black on flat pure white background, no facial features`
- **`Shadow_Faint_Spirit.png`:** `Soft translucent misty ink wash wall shadow silhouette of a slender traditional Vietnamese figure fading at the lower edges like smoke, pale monochrome gray ink on pure white background`
- **`Shadow_Distorted_Tall.png` / `Shadow_Distorted_Tendrils.png`:** `Creepy distorted sumi ink wall shadow silhouette of a twisted human figure with unnaturally elongated neck and dripping river-weed fingers / tangled net tendrils, jagged dry brush strokes, solid black on pure white background`

---

## 4. CHÂN DUNG & BIẾN THỂ SAU KHI SOI — NHÂN VẬT CỐT TRUYỆN / CHÍNH (`720x960`, `3:4`)

> **Thư mục đích:** `UnityProject/Assets/_Game/Art/Characters/`  
> **Quy chuẩn khung:** Half-body từ ngang bụng trở lên, nhìn thẳng qua quầy, mắt nằm ở `65–72%` chiều cao ảnh, chừa `8%` khoảng trống trên đỉnh đầu cho bảng tên `NamePlate`.

### 4.1. Tuyến Chú Bảy & Cú Twist Giả Dạng Đêm 2

#### (1) Chú Bảy Thật — Hàng xóm đầu ngõ (`n1_03`, `n3_03`, `n4_04`, `n5_03`)
- **File:** `Char_Core_ChuBay_Base.png` *(Không cần `Revealed` — gán cùng file cho cả `baseSprite` & `revealedSprite`)*
```text
Half-body front-facing 2D game character portrait of a kind weathered 55-year-old rural Vietnamese neighbor uncle, graying short hair, honest worried eyes, wearing a simple worn dark brown cotton shirt under an old faded olive rain poncho, warm human skin tone lit by oil lamp, standing outside a wooden shop counter, headroom above head, isolated on solid flat #25332F background, [MASTER STYLE SUFFIX]
```

#### (2) "Chú Bảy" Giả — Ác linh giả dạng hàng xóm (`n2_04` — Twist Đêm 2)
- **File gốc (`Base`):** `Char_N2_04_ChuBayGia_Base.png` *(Dùng Img2Img từ `Char_Core_ChuBay_Base.png`, denoise `0.24`)*
```text
Same 55-year-old Vietnamese neighbor uncle in a wet faded olive military raincoat holding a cold metal tiffin carrier low by the counter, but with subtly paler clammy skin, stiff unnatural half-smile and unblinking cold dark eyes, dripping dark rainwater, isolated on solid flat #25332F background, [MASTER STYLE SUFFIX]
```
- **File sau khi soi/vạch trần (`Revealed`):** `Char_N2_04_ChuBayGia_Revealed.png` *(Img2Img từ `Base`, denoise `0.45`)*
```text
Same figure in wet olive raincoat violently exposed as a drowned river evil spirit, the fake human face cracking open like wet gray mud, milky dead eyes oozing black river silt, tangled black river weeds creeping out from under the raincoat collar, eerie vermilion-tinted rim shadow, isolated on solid flat #25332F background, [MASTER STYLE SUFFIX]
```

---

### 4.2. Tuyến Chân Tướng 15 Năm Trước (Đêm 2 & Đêm 3)

#### (3) Ông Năm Chèo — Vong nhân chứng Bến Dưới (`n2_09` — Mở `Ledger_08`)
- **File:** `Char_N2_09_OngNamCheo_Base.png` *(Vong thiện `useRevealedPortrait = false`, dùng chung `Base`)*
```text
Half-body front-facing 2D game character portrait of a thin gentle 65-year-old Vietnamese river boatman spirit, pale misty sage-tinted skin (#8FA8A1), sorrowful kind eyes, wearing a faded collarless brown ba-ba shirt, one weathered hand resting upright on a smooth worn bamboo oar handle, clean without mud, faint ethereal mist at shoulders, isolated on solid flat #25332F background, [MASTER STYLE SUFFIX]
```

#### (4) "Ông Nội" — Vị Khách Đặc Biệt Đêm 3 (`n3_08`, `isNight3SpecialGuest = true`)
- **File gốc (`Base`):** `Char_N3_08_BongGiaOngNoi_Base.png`
```text
Half-body front-facing 2D game character portrait of a 72-year-old rural Vietnamese grandfather with silver hair and a thin white beard, slightly hunched posture, wearing a familiar worn dark brown coarse cotton tunic soaked wet at the hems, uncannily still unblinking eyes, a tiny corner of torn red-ink Do paper peeking from a small rip at his chest pocket, isolated on solid flat #25332F background, [MASTER STYLE SUFFIX]
```
- **File sau khi soi/vạch trần (`Revealed`):** `Char_N3_08_BongGiaOngNoi_Revealed.png` *(Img2Img từ `Base`, denoise `0.46`)*
```text
Same hunched elderly figure in the dark brown tunic exposed as a drowned river impostor spirit, the disguised elderly face fracturing into dark river mud and sunken hollow eyes, black silt oozing from the collar, the torn chest pocket bursting open to reveal a glowing vermilion-ink diary page and a singed protective yellow talisman scorching its blackened bloated hand, isolated on solid flat #25332F background, [MASTER STYLE SUFFIX]
```

---

### 4.3. Tuyến Kẻ Thủ Phạm & Tay Sai Người Sống (`GuiltyLiar` — Đêm 2 & Đêm 4)

#### (5) Ông Cả Lân — Thầy cúng giả dò la tiệm (`n2_05`, tái dùng cho thầy bói rởm Ông Hai Phán `n4_03`)
- **File gốc (`Base`):** `Char_N2_05_OngCaLan_Base.png`
```text
Half-body front-facing 2D game character portrait of a 52-year-old sly Vietnamese fake ritual master (living human), wearing a dark traditional tunic gown, holding glossy wooden prayer beads, smug pretentious polite smile while his sharp shifty eyes glance sideways toward the corner of the counter, warm living skin tone, isolated on solid flat #25332F background, [MASTER STYLE SUFFIX]
```
- **File sau khi Ép Khai (`Revealed`):** `Char_N2_05_OngCaLan_Revealed.png` *(Img2Img từ `Base`, denoise `0.38`)*
```text
Same 52-year-old Vietnamese man in dark traditional tunic sweating profusely in panic, pretentious smile collapsed into guilty stammering fear, clutching his collar as wisps of vermilion incense smoke curl around him, isolated on solid flat #25332F background, [MASTER STYLE SUFFIX]
```

#### (6) Ông Ba Hào — KẺ THỦ PHẠM 15 NĂM TRƯỚC (`n4_10`, `isNight4Culprit = true`)
- **File gốc (`Base`):** `Char_N4_10_OngBaHao_Base.png`
```text
Half-body front-facing 2D game character portrait of a 50-year-old living Vietnamese man in a neat dark slate-black jacket, composed gaunt face with feigned sympathetic calm and cold calculating eyes, his RIGHT WRIST visibly wrapped tightly in a clean white cloth bandage resting near the counter edge, warm oil lamp light on living skin, isolated on solid flat #25332F background, [MASTER STYLE SUFFIX]
```
- **File sau khi Bùa Ép Khai vạch trần (`Revealed`):** `Char_N4_10_OngBaHao_Revealed.png` *(Img2Img từ `Base`, denoise `0.42`)*
```text
Same 50-year-old living Vietnamese man in dark jacket breaking down in terrified guilt and rage under red incense smoke, cold sweat dripping down his pale face, wide desperate eyes, the white cloth bandage on his right wrist slipped loose exposing a deep jagged old rope-burn scar across his wrist, still strictly a living human (not a ghost), isolated on solid flat #25332F background, [MASTER STYLE SUFFIX]
```

---

### 4.4. Bộ 4 Oán Linh Bến Cũ Đêm 5 (`FerrySpirit` — Nhân vật quyết định True Ending)

> **Chỉ đạo mỹ thuật quan trọng cho 4 Oán linh:**  
> - Ở ảnh **`Base`**: phủ sương lạnh mờ đục xanh rêu (`#25332F` / `#8FA8A1`) che nửa thần sắc để người chơi phải suy luận/dùng bùa phân biệt với Ác linh.  
> - Ở ảnh **`Revealed` (`HIỆN NGUYÊN HÌNH`)**: màn sương tan sạch, **tuyệt đối KHÔNG vẽ mặt quỷ dữ tợn** — phải hiện rõ gương mặt con người đầy thương tâm, rơi nước mắt và ánh lên sắc vàng đèn dầu ấm áp để dẫn dắt cảm xúc bấm nút **Mời Lên Đò Siêu Thoát**. Trang phục giữ đồng nhất với bức CG kết `CG_End05_04_ChuyenDoBinhYen.png`.

#### (7) Cô Ba Hàng Vải — Oán linh Bến Cũ #1/4 (`n5_02`)
- **File gốc (`Base`):** `Char_N5_02_CoBaHangVai_Base.png`
```text
Half-body front-facing 2D game character portrait of a 40-year-old rural Vietnamese cloth-vendor woman shrouded in heavy cold river mist (#25332F), faded wet ba-ba blouse, clutching a soaked bundle of coarse fabric tight against her chest, face half-obscured in pale shadow with dazed sorrowful eyes, isolated on solid flat #181A1B background, [MASTER STYLE SUFFIX]
```
- **File hiện nguyên hình (`Revealed`):** `Char_N5_02_CoBaHangVai_Revealed.png` *(Img2Img từ `Base`, denoise `0.40`)*
```text
Same 40-year-old Vietnamese cloth-vendor woman with the dark mist cleared away, revealing a gentle sorrowful motherly face streaming with quiet tears, a strip of coarse cloth and a soggy old paper ferry ticket tucked at her wrist, soft warm golden lantern light (#E8C56E) touching her cheek, isolated on solid flat #181A1B background, [MASTER STYLE SUFFIX]
```

#### (8) Ông Tư Lái Đò — Oán linh Bến Cũ #2/4 (`n5_05` — Giải oan `Ledger_14`)
- **File gốc (`Base`):** `Char_N5_05_OngTuLaiDo_Base.png`
```text
Half-body front-facing 2D game character portrait of an elderly hunched Vietnamese ferryman shrouded in cold dark river mist, wearing a soaked brown tunic and a torn conical bamboo hat tilted low hiding his face in shadow, both hands hidden deep inside his wet sleeves, isolated on solid flat #181A1B background, [MASTER STYLE SUFFIX]
```
- **File hiện nguyên hình (`Revealed`):** `Char_N5_05_OngTuLaiDo_Revealed.png` *(Img2Img từ `Base`, denoise `0.44`)*
```text
Same elderly Vietnamese ferryman with his torn conical hat slipped back and mist cleared, revealing an honest weathered tear-streaked face full of fifteen-year grievance, raising both aged hands palm-up showing deep purple rope-burn scars from desperately holding the cut mooring rope, warm golden rim light (#E8C56E), isolated on solid flat #181A1B background, [MASTER STYLE SUFFIX]
```

#### (9) Người Đàn Ông Áo Mưa Cũ / Bố Ruột Của An — Oán linh Bến Cũ #3/4 (`n5_08`)
- **File gốc (`Base`):** `Char_N5_08_BoCuaAn_Base.png`
```text
Half-body front-facing 2D game character portrait of a tall thin 35-year-old Vietnamese man wearing an old torn dark raincoat, upper face veiled in cold pale river mist (#8FA8A1), gazing quietly forward with deeply sorrowful protective eyes, wet hair, isolated on solid flat #181A1B background, [MASTER STYLE SUFFIX]
```
- **File hiện nguyên hình (`Revealed`):** `Char_N5_08_BoCuaAn_Revealed.png` *(Img2Img từ `Base`, denoise `0.40`)*
```text
Same 35-year-old Vietnamese father with the cold mist completely cleared, revealing a warm gentle gaunt face weeping tears of relief and love as he recognizes his grown son, holding a water-stained small old family photograph close to his chest, bathed in soft warm golden lantern glow (#E8C56E), isolated on solid flat #181A1B background, [MASTER STYLE SUFFIX]
```

#### (10) Người Phụ Nữ Tìm Con / Mẹ Ruột Của An — Oán linh Bến Cũ #4/4 (`n5_10` — Mở `Ledger_15`)
- **File gốc (`Base`):** `Char_N5_10_MeCuaAn_Base.png`
```text
Half-body front-facing 2D game character portrait of a slender 32-year-old Vietnamese woman in a faded damp cream-brown traditional blouse, veiled in pale cold river fog, downcast heartbroken eyes brimming with tears, slender pale fingers clutching a broken silver necklace chain missing its pendant, isolated on solid flat #181A1B background, [MASTER STYLE SUFFIX]
```
- **File hiện nguyên hình (`Revealed`):** `Char_N5_10_MeCuaAn_Revealed.png` *(Img2Img từ `Base`, denoise `0.38`)*
```text
Same slender 32-year-old Vietnamese mother with all dark mist dissolved in warm golden light (#E8C56E), revealing a clear tender loving face with a tiny mole at the end of her eyebrow, tears rolling down her cheeks over a peaceful fulfilled smile as she finds her lost son, holding the silver chain gently, isolated on solid flat #181A1B background, [MASTER STYLE SUFFIX]
```

---

## 5. BỘ ARCHETYPE DÙNG CHUNG & MA TRẬN GÁN CHO ĐỦ 50 KHÁCH (ĐÊM 1–5)

### 5.1. 6 Cặp Ác Linh Dùng Chung (`Base` + `Revealed` = 12 ảnh — Phủ kín 12 Ác linh vãng lai)

1. **`Char_Evil_TrumKhan_Base.png` & `_Revealed.png`** *(Dùng cho: `n1_06` Kẻ Trùm Khăn Mưa, `n3_05` Bà Cụ Khăn Mỏ Quạ)*
   - `Base`: `Half-body front portrait of a small hunched Vietnamese figure wrapped tightly in a dark wet headscarf covering nose and mouth, dark soaked traditional coat, still posture, isolated on flat #25332F background, [MASTER STYLE SUFFIX]`
   - `Revealed` *(Img2Img)*: `Same hunched figure with headscarf burned back revealing a bloated chalk-white drowned face, hollow dark eyes, and waterlogged pale hands with black river mud under fingernails, [MASTER STYLE SUFFIX]`

2. **`Char_Evil_NonLa_Base.png` & `_Revealed.png`** *(Dùng cho: `n1_10` Gã Áo Tơi, `n3_10` Kẻ Đội Nón Cũ)*
   - `Base`: `Half-body front portrait of a motionless Vietnamese figure wearing an old weathered conical bamboo hat pulled low completely hiding the eyes and a wet palm-leaf rain cloak (ao toi), dripping dark water, isolated on flat #25332F background, [MASTER STYLE SUFFIX]`
   - `Revealed` *(Img2Img)*: `Same figure in wet rain cloak with the conical hat tilted up exposing two pitch-black mud-filled eye sockets, pale drowned skin and a rotting wet hemp rope coiled at the sleeve, vermilion burn glow, [MASTER STYLE SUFFIX]`

3. **`Char_Evil_NuCheMat_Base.png` & `_Revealed.png`** *(Dùng cho: `n2_02` Cô Gái Che Ô Giấy, `n4_02` Người Phụ Nữ Bế Gói Vải, `n5_09` Bóng Rêu Quấn Mặt)*
   - `Base`: `Half-body front portrait of a pale motionless woman in a damp dark traditional ao dai, upper face obscured by shadow and a wet dark veil/cloth held near her face, arms folded cradling a damp cloth bundle against her chest, isolated on flat #25332F background, [MASTER STYLE SUFFIX]`
   - `Revealed` *(Img2Img)*: `Same dark-robed drowned woman spirit exposed, wet cloth slipping away to reveal a sinister slit-mouthed grin oozing black river mud and dark river weeds crawling from her swollen pale wrists and bundle, [MASTER STYLE SUFFIX]`

4. **`Char_Evil_HanhKhach_Base.png` & `_Revealed.png`** *(Dùng cho: `n2_07` Gã Hành Khách Lỡ Đò, `n4_06` Gã Thương Lái Áo Đen)*
   - `Base`: `Half-body front portrait of a polite stiff-postured 40-year-old Vietnamese man in a buttoned-up dark slate shirt/coat slightly damp at the shoulders, carrying a worn cloth shoulder strap, unblinking dark eyes, isolated on flat #25332F background, [MASTER STYLE SUFFIX]`
   - `Revealed` *(Img2Img)*: `Same buttoned-up man exposed as a drowned spirit, gray waterlogged skin, open collar revealing a deep bruised black rope mark and black river silt under all ten fingernails, eerie red shadow, [MASTER STYLE SUFFIX]`

5. **`Char_Evil_AoVaiNau_Base.png` & `_Revealed.png`** *(Dùng riêng cho Boss Đêm 2: `n2_10` Khách Áo Vải Nâu — tránh trùng `n2_07` trong cùng Đêm 2)*
   - `Base`: `Half-body front portrait of a calm middle-aged Vietnamese man wearing a neat high-collared dark brown coarse cloth shirt with arms crossed politely, eerie motionless faint smile and unblinking eyes, isolated on flat #25332F background, [MASTER STYLE SUFFIX]`
   - `Revealed` *(Img2Img)*: `Same man in brown shirt with his smooth face cracking like dry clay to leak thick black river mud upward from beneath his buttoned collar, hollow sinister drowned eyes, [MASTER STYLE SUFFIX]`

6. **`Char_Evil_DaySong_Base.png` & `_Revealed.png`** *(Dùng cho Ác linh hạng nặng: `n4_09` Kẻ Kéo Lưới Đêm, `n5_07` Kẻ Đeo Đá Cổ)*
   - `Base`: `Half-body front portrait of a hulking broad-shouldered soaked male figure draped in rotting wet fishing net and heavy dark cloth wrapped around his bowed neck, bulging cloudy eyes staring at the lamp, isolated on flat #25332F background, [MASTER STYLE SUFFIX]`
   - `Revealed` *(Img2Img)*: `Same hulking drowned river demon exposed, rotting fishing net and thick rope binding a heavy river stone biting into bloated chalk-white flesh, jagged blackened teeth twisted in a predatory snarl (zero tears, pure malice), [MASTER STYLE SUFFIX]`

---

### 5.2. 12 Ảnh Đơn Cho Vong Thiện & Người Sống Vãng Lai (Phủ kín 28 lượt còn lại)

*(Tất cả dùng template Mục 4.2(1) trong `ArtStyle_Guide.md` trên nền `#25332F` tách alpha; gán cùng 1 sprite cho `baseSprite` & `revealedSprite`, trừ `Chị Thơm` có thêm 1 bản đỏ mặt lúng túng)*:

1. **`Char_N2_06_BeTi.png`** *(Riêng cho `n2_06` Bé Tí)*: `7-year-old Vietnamese boy benevolent spirit, pale misty skin (#8FA8A1), big innocent round eyes, worn faded short-sleeve village shirt with a tiny red-cord fabric peace amulet at his collar`
2. **`Char_Arch_Spirit_YoungWoman.png`** *(`n1_04` Cô Mây, `n3_04` Cô Sợi, `n5_04` Cô Giáo Thảo)*: `26-year-old gentle Vietnamese female benevolent spirit, pale translucent sage-tinted skin (#8FA8A1), neat hair, faded modest cream-gray traditional blouse/ao dai, calm melancholic kind eyes, clean without mud`
3. **`Char_Arch_Spirit_OldMan.png`** *(`n1_09` Cụ Đồ Già, `n3_07` Chú Tư Kéo Nhị)*: `68-year-old serene Vietnamese elderly scholar/folk-artist benevolent spirit, wispy white beard, faded pale traditional tunic and cloth turban, peaceful benevolent expression, misty edges`
4. **`Char_Arch_Spirit_OldWoman.png`** *(`n4_07` Cụ Bà Lạc Cháu)*: `70-year-old gentle Vietnamese grandmother benevolent spirit, silver hair tied in a neat bun with an old bone hairpin, clean faded brown blouse, teary compassionate eyes, faint misty glow`
5. **`Char_Arch_Living_Auntie.png`** *(`n1_01` Bà Tư, `n2_01` Bà Hợi, `n3_09` Cô Nguyệt)*: `50-year-old rural Vietnamese market woman (living human), warm skin tone, slightly damp dark ba-ba shirt from night rain, anxious honest eyes, natural breathing warmth`
6. **`Char_Arch_Living_Grandma.png`** *(`n2_08` Bà Lành, `n4_05` Bà Sáu Bến Mới, `n5_01` Bà Năm Xóm Chợ)*: `63-year-old rural Vietnamese elderly woman (living human), gray hair with a folded checkered scarf, worn cardigan over traditional blouse, cautious earnest expression, warm lamp light`
7. **`Char_Arch_Living_MiddleWoman.png`** + **`_LiarRevealed.png`** *(`n1_07` Chị Lan dùng `Base`; `n3_02` Chị Thơm dùng `Base` + `_LiarRevealed` lúng túng vã mồ hôi)*: `38-year-old rural Vietnamese woman (living human) in a muted floral jacket holding a small woven basket/purse strap, hesitant secretive glance`
8. **`Char_Arch_Living_YoungWoman.png`** *(`n1_08` Cô Hạnh, `n4_08` Chị Hoa)*: `25-year-old Vietnamese young woman (living human) with rain-dampened dark hair and warm rosy cheeks from walking fast in night drizzle, simple dark jacket, lively sincere eyes`
9. **`Char_Arch_Living_NightWorker.png`** *(`n1_02` Anh Minh, `n4_01` Anh Quân, `n5_06` Anh Hải)*: `32-year-old Vietnamese man (living human) in a damp dark windbreaker jacket, tired road-weary eyes from night driving, warm human skin under oil lamp`
10. **`Char_Arch_Living_RaincoatMan.png`** *(`n2_03` Anh Thiện, `n3_01` Anh Đạt)*: `35-year-old working-class Vietnamese river/utility worker (living human) wearing a heavy wet dark canvas/ochre rain poncho, rain-wet hair, straightforward rugged honest face`
11. **`Char_Arch_Living_OldUncle.png`** *(`n1_05` Ông Sáu, `n3_06` Ông Tám)*: `58-year-old weathered rural Vietnamese uncle (living human) in a simple damp dark brown/slate collared shirt, sun-tanned lined face, calm tired eyes`

---

### 5.3. Bảng Tra Cứu Gán Sprite Nhanh Cho Toàn Bộ 50 `CustomerDataSO` (Không Trùng Trong Cùng 1 Đêm)

| Đêm | `.01` | `.02` | `.03` | `.04` | `.05` | `.06` | `.07` | `.08` | `.09` | `.10` |
| :-: | :--- | :--- | :--- | :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| **Đêm 1** | `Living_Auntie` | `Living_NightWorker` | **`Core_ChuBay`** | `Spirit_YoungWoman` | `Living_OldUncle` | `Evil_TrumKhan` *(+Rev)* | `Living_MiddleWoman` | `Living_YoungWoman` | `Spirit_OldMan` | `Evil_NonLa` *(+Rev)* |
| **Đêm 2** | `Living_Auntie` | `Evil_NuCheMat` *(+Rev)* | `Living_RaincoatMan` | **`N2_04_ChuBayGia`** *(+Rev)* | **`N2_05_OngCaLan`** *(+Rev)* | **`N2_06_BeTi`** | `Evil_HanhKhach` *(+Rev)* | `Living_Grandma` | **`N2_09_OngNamCheo`** | `Evil_AoVaiNau` *(+Rev)* |
| **Đêm 3** | `Living_RaincoatMan` | `Living_MiddleWoman` *(+LiarRev)* | **`Core_ChuBay`** | `Spirit_YoungWoman` | `Evil_TrumKhan` *(+Rev)* | `Living_OldUncle` | `Spirit_OldMan` | **`N3_08_BongGiaOngNoi`** *(+Rev)* | `Living_Auntie` | `Evil_NonLa` *(+Rev)* |
| **Đêm 4** | `Living_NightWorker` | `Evil_NuCheMat` *(+Rev)* | `N2_05_OngCaLan` *(+Rev)* | **`Core_ChuBay`** | `Living_Grandma` | `Evil_HanhKhach` *(+Rev)* | `Spirit_OldWoman` | `Living_YoungWoman` | `Evil_DaySong` *(+Rev)* | **`N4_10_OngBaHao`** *(+Rev)* |
| **Đêm 5** | `Living_Grandma` | **`N5_02_CoBaHangVai`** *(+Rev)* | **`Core_ChuBay`** | `Spirit_YoungWoman` | **`N5_05_OngTuLaiDo`** *(+Rev)* | `Living_NightWorker` | `Evil_DaySong` *(+Rev)* | **`N5_08_BoCuaAn`** *(+Rev)* | `Evil_NuCheMat` *(+Rev)* | **`N5_10_MeCuaAn`** *(+Rev)* |

---

## 6. TOÀN BỘ 16 TRANH CG CHO 5 ENDING (`1920x1080`, `16:9` — `Assets/_Game/Art/CG_Endings/`)

> **Khớp 100% tên file & kịch bản trong `docs/story/Endings.md` và `EndingDataSO` (`Ending_01..05`).**  
> **Lưu ý bố cục:** Luôn giữ `20%` cạnh dưới của tranh hơi tối dịu để chữ dẫn chuyện `narrationText` nổi rõ. Khung đánh dấu **`[Gallery Thumb]`** dùng luôn (hoặc resize `640x360`) cho `EndingDataSO.galleryThumbnail`.

### ENDING 1 — ĐÒ KHÔNG NGƯỜI (`Ending_01_DoKhongNguoi.asset` — Bad Ending 1, 3 Slides)

1. **`CG_End01_01_TatNen.png`**
```text
Cinematic 16:9 close-up storybook illustration of an antique dark wooden votive shop counter, the fourth and final small wax candle just snuffed out with a thin curling trail of pale smoke merging into thick creeping river-moss green fog (#25332F) pouring through the wooden window crack, an open yellow Do paper ledger fluttering in cold wind, bottom 20 percent darkened for subtitles, [MASTER STYLE SUFFIX]
```
2. **`CG_End01_02_BuocRaSuong.png`**
```text
Cinematic 16:9 rear-view illustration of a young Vietnamese shopkeeper walking in a trance out of the dark shop doorway down wet mossy stone steps into dense ghostly river fog (#25332F), the empty bow of an old wooden rowboat drifting silently at the black water edge below, eerie lonely atmosphere, bottom 20 percent darkened for subtitles, [MASTER STYLE SUFFIX]
```
3. **`CG_End01_03_ChuTiemMoi.png`** **`[Gallery Thumb]`**
```text
Cinematic 16:9 grey misty dawn exterior of the small Vietnamese votive paper shop at the alley corner, wooden shutters half-open with a pale sickly greenish oil lamp glow inside, behind the counter stands the motionless silhouette of the young shopkeeper with hollow lifeless eyes and dark river silt dripping from his sleeve hem, bottom 20 percent darkened for subtitles, [MASTER STYLE SUFFIX]
```

### ENDING 2 — KẺ THẾ MẠNG (`Ending_02_KeTheMang.asset` — Bad Ending 2, 3 Slides)

4. **`CG_End02_01_DauAnCoTay.png`**
```text
Cinematic 16:9 close-up illustration of a young man's wrist resting on a dark wooden shop counter, a glowing cursed vermilion-and-black ink ritual mark (#B83227 and #181A1B) coiling painfully around the skin, the right corner of the desk where the paper boat once sat now empty and covered in black river mud and rotting duckweed, bottom 20 percent darkened for subtitles, [MASTER STYLE SUFFIX]
```
5. **`CG_End02_02_OanLinhVayKin.png`**
```text
Cinematic 16:9 first-person view from inside the dark votive shop looking at the rattling wooden window, outside in swirling dark crimson and river-moss fog stand dozens of soaked shadowy figures from the old river pier pressing against the frame with glowing pale wrathful eyes staring down toward the counter, intense dread without gore, bottom 20 percent darkened for subtitles, [MASTER STYLE SUFFIX]
```
6. **`CG_End02_03_CuaBatTung.png`** **`[Gallery Thumb]`**
```text
Cinematic 16:9 dramatic illustration of the two wooden shop shutters blown wide open inward by a violent gust of black river mist and flying burnt paper talisman ashes, the glass oil lamp knocked over and shattered dark on the wooden counter with a streak of vermilion ink spilled across the planks, bottom 20 percent darkened for subtitles, [MASTER STYLE SUFFIX]
```

### ENDING 3 — VÒNG LẶP CHƯA TRỌN (`Ending_03_VongLapChuaTron.asset` — Normal Ending 1, 3 Slides)

7. **`CG_End03_01_Sang16YenTinh.png`**
```text
Cinematic 16:9 quiet early morning illustration inside the Vietnamese votive paper shop, pale muted morning light filtering through the wooden window onto rain-wet alley stones outside, on the right corner of the wooden counter sits the untouched empty yellow paper ferry boat completely dark and unlit, bittersweet stillness, bottom 20 percent darkened for subtitles, [MASTER STYLE SUFFIX]
```
8. **`CG_End03_02_BenCuVangLang.png`**
```text
Cinematic 16:9 illustration of the young Vietnamese shopkeeper leaning quietly against the wooden shop doorway holding the worn yellow Do paper ledger against his chest, gazing out toward the silent misty river pier where a few faint silver-mist silhouettes bow their heads and fade into the water haze, bottom 20 percent darkened for subtitles, [MASTER STYLE SUFFIX]
```
9. **`CG_End03_03_DongChuMoi.png`** **`[Gallery Thumb]`**
```text
Cinematic 16:9 macro close-up of the final aged yellow Do paper page (#E6D5A9) of the antique ledger resting on the dark wooden counter, fresh wet vermilion red brush strokes (#B83227) mysteriously seeping up through the paper fibers by themselves, no readable modern alphabet letters, eerie cyclical mood, bottom 20 percent darkened for subtitles, [MASTER STYLE SUFFIX]
```

### ENDING 4 — CÔNG LÝ CHƯA ĐỦ (`Ending_04_CongLyChuaDu.asset` — Normal Ending 2, 3 Slides)

10. **`CG_End04_01_BatGiuThuPham.png`**
```text
Cinematic 16:9 overcast morning illustration at a rural Vietnamese village bridgehead, in the foreground on a wooden table lie crime evidence items: a rusty folding pocketknife, an old silver locket pendant and handwritten notes; in the mid-ground two uniformed commune officers escort a handcuffed 50-year-old man with a white cloth bandage on his right wrist bowing his head in shame, muted Do-paper and slate-moss palette, bottom 20 percent darkened for subtitles, [MASTER STYLE SUFFIX]
```
11. **`CG_End04_02_DoKhuyetDomSang.png`** **`[Gallery Thumb]`**
```text
Cinematic 16:9 interior illustration of the votive shop in soft morning light, on the dark wooden counter rests the crafted yellow paper Liberation Boat with its lotus lantern glowing softly, carrying only two warm golden spirit orbs while empty dark spaces remain inside the cabin, the young shopkeeper watching it with quiet regret, bottom 20 percent darkened for subtitles, [MASTER STYLE SUFFIX]
```
12. **`CG_End04_03_LoiHuaNamSau.png`**
```text
Cinematic 16:9 illustration of the young shopkeeper carefully wrapping the paper Liberation Boat in clean cream Do paper beside the antique ledger with faint red ink marks on the desk, looking out the open window toward the calm river pier with a determined solemn expression, bottom 20 percent darkened for subtitles, [MASTER STYLE SUFFIX]
```

### ENDING 5 — CHUYẾN ĐÒ BÌNH YÊN (`Ending_05_ChuyenDoBinhYen.asset` — True Ending, 4 Slides)

13. **`CG_End05_01_BonDomSangTanSuong.png`**
```text
Cinematic 16:9 close-up illustration of the yellow paper Liberation Boat on the wooden shop counter glowing radiantly with four warm golden spirit orbs (#E8C56E), a lit paper lotus lantern and a vermilion ferry tag; through the wide-open wooden window behind it, the fifteen-year dark river-moss fog melts away into gentle golden dawn light, bottom 20 percent subtly darkened for subtitles, [MASTER STYLE SUFFIX]
```
14. **`CG_End05_02_CongLyDuocThucThi.png`**
```text
Cinematic 16:9 clear sunrise illustration at the peaceful Vietnamese village alley fork, in the background police officers lead away the handcuffed culprit with a bandaged right wrist; in the warm sunlit foreground the young shopkeeper holds his mother's restored silver locket necklace while the kind graying neighbor uncle (Chu Bay) stands beside him smiling in relief, bottom 20 percent subtly darkened for subtitles, [MASTER STYLE SUFFIX]
```
15. **`CG_End05_03_LoiTuBietOngNoi.png`**
```text
Cinematic 16:9 emotional illustration inside the votive paper shop filled with warm golden morning sunbeams (#E8C56E) and a wisp of fragrant incense, the translucent benevolent spirit of the silver-haired grandfather in his brown cotton tunic smiles peacefully while resting a gentle farewell hand near the young shopkeeper's shoulder, on the open ledger below the red ink marks fade into blank clean Do paper, bottom 20 percent subtly darkened for subtitles, [MASTER STYLE SUFFIX]
```
16. **`CG_End05_04_ChuyenDoBinhYen.png`** **`[Gallery Thumb — Khung tranh kết biểu tượng]`**
```text
Cinematic 16:9 luminous Vietnamese folk watercolor and sumi ink masterpiece at golden sunrise, palette opening up into warm sunlit gold (#E8C56E) and soft cream Do paper (#E6D5A9) over a calm shimmering countryside river completely free of dark fog; a rustic wooden ferry boat glides peacefully downriver carrying four happy passengers in clean tidy traditional clothes as in everyday life: an elderly boatman smiling at the oar, a 40-year-old woman chatting cheerfully beside bolts of new cloth, and a loving young Vietnamese father and mother holding hands in the center waving back warmly toward their grown son standing on the sunlit stone pier steps, serene cathartic ending, bottom 20 percent gently shaded for subtitles, hand-painted watercolor and sumi ink linework on handmade paper grain
```
