# IMAGE PROMPTS PACK — NGÃ BA HÓA VÀNG (CHUẨN 1 KHÁCH = 1 BỘ ẢNH ĐỘC BẢN)

> **Mục đích:** Bộ Prompt AI thực chiến cho **Bước 6** — khóa cứng phong cách **màu nước tối pha mực tàu / khắc gỗ dân gian Việt Nam** trong **4 tông màu GDD**, khớp 100% kịch bản 50 khách (`docs/story/Night1..5_Customers.md`) và 16 khung CG của 5 Ending (`docs/story/Endings.md`).  
> **Cập nhật quan trọng (Chống Meta-gaming):** Đã **bỏ hoàn toàn cơ chế dùng chung `Char_Evil_*` và `Char_Arch_*`**. Giữ nguyên toàn bộ ảnh **Đợt 1**, **Đợt 2A** (6 nhân vật cốt truyện Đêm 1–4) và **Đợt 2B** (4 Linh hồn đò Đêm 5). Toàn bộ **37 khách lẻ còn lại** đều có tạo hình 1-1 độc bản đặt tên theo `customerId` (`Char_nX_YY_Base.png`, thêm `Char_nX_YY_Revealed.png` nếu là Ác linh / Kẻ nói dối có trạng thái lật mặt), chia gọn thành **Đợt 3 (Đ1–2)**, **Đợt 4 (Đ3)** và **Đợt 5 (Đ4–5)**.

---

## 0. KHỐI PROMPT KHÓA PHONG CÁCH & QUY TẮC CHỐNG LỘ VAI (BẮT BUỘC)

### 0.1. Hai Suffix Chuẩn (Chọn đúng theo loại ảnh!)

- **`BASE PORTRAIT STYLE SUFFIX`** *(BẮT BUỘC dùng cho **MỌI ảnh `_Base.png` Đợt 3–5**, kể cả Ác linh và Vong thiện — khóa tạo hình như **người sống bình thường**, tuyệt đối không ma quái)*:
```text
dark Vietnamese folk watercolor painting blended with sumi ink brush lineart and subtle woodblock print texture, strict 4-color muted palette of aged cream Do paper (#E6D5A9), muted vermilion accent (#B83227), sumi ink black (#181A1B), and damp river moss green (#25332F), warm natural living human skin tone lit softly by an oil lamp (#E8C56E) from bottom-left, ordinary grounded everyday Vietnamese village realism, hand-painted dry brush strokes, textured handmade paper grain, 2D indie narrative game portrait
```

- **`MASTER STYLE SUFFIX`** *(Dùng cho Background, 6 Lá Bùa, Chiếc Đò Giấy, 16 CG Ending và **các ảnh `_Revealed.png` của Ác linh**)*:
```text
dark Vietnamese folk watercolor painting blended with sumi ink brush lineart and subtle woodblock print texture, strict 4-color muted palette of aged cream Do paper (#E6D5A9), vermilion red (#B83227), sumi ink black (#181A1B), and damp river moss green (#25332F), moody warm oil lamp rim light (#E8C56E) from bottom-left, hand-painted dry brush strokes, textured handmade paper grain, eerie quiet spiritual atmosphere, 2D indie narrative mystery game art
```

### 0.2. Negative Prompt Chuẩn

- **`MASTER NEGATIVE PROMPT`** *(Dùng cho mọi ảnh)*:
```text
anime, chibi, 3D render, Unreal Engine, CGI, glossy plastic, photorealistic photography, neon colors, purple, magenta, cyan, bright saturated rainbow colors, flat vector clipart, western medieval gothic, gore blood splatter, modern brand logos, watermark, signature, readable text, letters, blurry, cropped head, extra fingers, deformed hands, multiple heads
```

- **`BASE PORTRAIT EXTRA NEGATIVE`** *(DÁN NỐI THÊM vào ô Negative cho **MỌI ảnh `_Base.png` Đợt 3–5** để AI không tự vẽ ma/khói/sương lên Ác linh & Vong thiện)*:
```text
ghost, phantom, spirit aura, glowing aura, floating mist, fog around body, smoke wisps, translucent skin, transparent body, pale corpse skin, zombie, green skin, blue skin, glowing eyes, hollow black eye sockets, mud on face, river weeds on face, creepy horror monster, sinister grin, scary undead
```

### 0.3. Quy tắc Kỹ thuật Bắt Buộc
1. **Ảnh `Base` Đợt 3–5 = 100% người sống bình thường:** Kể cả `EvilSpirit` lẫn `BenevolentSpirit`, ảnh `Base` phải có da dẻ tự nhiên ấm ánh đèn dầu, trang phục đời thường Việt Nam, **không khói/sương/aura, không tạo hình quá khả nghi**. Toàn bộ dấu hiệu dị dạng/rùng rợn (mặt phù nước, hốc mắt bùn đen, rong rêu, nụ cười rách mép) **chỉ xuất hiện ở ảnh `_Revealed.png`**.
2. **Tạo `_Revealed.png` và `Đò Siêu Thoát` bằng Img2Img / Inpaint:** Không sinh Text-to-Image mới từ đầu; luôn dùng ảnh `Base` làm đầu vào (`Denoising Strength: 0.40 – 0.48`), giữ nguyên khung vai & vị trí đầu để swap sprite trong `CustomerStageUI` không bị nhảy hình.
3. **Tách nền sạch:** Mọi nhân vật đặt trên nền phẳng `#25332F`, mắt nằm ở `65–72%` chiều cao khung `720x960` (`3:4`), chừa `8%` khoảng trống đỉnh đầu cho `NamePlate`.

---

## 1. ĐỢT 1 — BACKGROUND QUẦY HÀNG & MAIN MENU *(ĐÃ TẠO — GIỮ NGUYÊN)*

> **Thư mục đích:** `UnityProject/Assets/_Game/Art/Backgrounds/` (`1920x1080`, `16:9`, PPU `100`).

**1.1. `BG_Shop_NightSky.png` (Lớp đáy ngoài ô cửa)**
```text
Wide 16:9 atmospheric exterior background viewed from inside a window, an abandoned old wooden river ferry pier in rural Vietnam at night during seventh lunar month, thick creeping river moss green fog (#25332F) over dark rippling river water (#181A1B), thin bamboo poles and wet stone steps disappearing into mist, light rain streaks, no people, empty center focus, [MASTER STYLE SUFFIX]
```

**1.2. `BG_Shop_InnerWall.png` (Vách trong tiệm & mảng tường soi bóng)**
```text
Wide 16:9 interior wall of an aged rural Vietnamese votive paper shop at night, stained damp plaster and dark weathered timber beams (#33251B), dim shelves of bundled yellow joss paper and paper offerings pushed far to the left and right edges, leaving a clean flat aged wall area on the center-right for shadow projection, warm dim ambient shadow, no characters, [MASTER STYLE SUFFIX]
```

**1.3. `BG_Shop_WindowFrame.png` (Khung ô cửa gỗ đón khách — tách alpha lòng cửa)**
```text
Front-facing 16:9 game foreground overlay of a traditional old Vietnamese dark wooden shop window frame (#33251B) with open wooden shutters latched to both sides, a faded red paper charm strip (#B83227) pasted on top lintel, center rectangular window opening completely filled with flat solid bright green chroma key for clean alpha cutout, worn wood grain ink lineart, [MASTER STYLE SUFFIX]
```

**1.4. `BG_Shop_CounterDesk.png` (Mặt bàn quầy tiền cảnh — tách alpha phần trên)**
```text
Front-facing 16:9 game UI foreground of an antique dark brown Vietnamese wooden shop counter desk (#33251B) occupying only the bottom 36 percent of the frame, slightly angled top surface showing worn wood planks and subtle ink scratches, warm oil lamp light grazing from the left side, upper 64 percent completely flat solid white for clean alpha cutout, completely empty tabletop ready for UI items, [MASTER STYLE SUFFIX]
```

**1.5. `BG_Shop_OilLamp.png` (`256x384`, tách nền alpha)**
```text
Single 2D game prop of an old Vietnamese glass and tarnished brass kerosene oil lamp with a small warm golden flame (#E8C56E) inside a lightly sooty glass chimney, front view, isolated on solid flat #181A1B background for clean cutout, [MASTER STYLE SUFFIX]
```

**1.6. `BG_MainMenu.png` (`MainMenuScene` toàn cảnh `1920x1080`)**
```text
Wide 16:9 cinematic exterior illustration of an old small Vietnamese votive paper shop at a narrow alley fork next to a misty river pier at night, warm golden oil lamp light (#E8C56E) glowing through the wooden window of the shop on the right, hanging yellow paper lanterns swaying in drizzle, dark mossy river mist (#25332F) and an empty mooring post on the left leaving dark atmospheric space for menu buttons, no people, [MASTER STYLE SUFFIX]
```

---

## 2. ĐỢT 1 — BỘ 6 LÁ BÙA *(ĐÃ TẠO — GIỮ NGUYÊN)*

> **Thư mục đích:** `UnityProject/Assets/_Game/Art/Talismans/` (`256x512`, `1:2` dọc, tách nền PNG alpha).

**2.1. `Tal_01_KinhChieu.png` — Bùa Kính Chiếu**
```text
Vertical 1:2 traditional Vietnamese paper talisman charm, straight front 2D flat view, aged crinkled yellow Do paper (#E6D5A9) with rough handmade edges, hand-brushed vermilion red (#B83227) and sumi ink (#181A1B) folk symbol of an octagonal mystical mirror framing an all-seeing spiritual eye in the center with radiating ink lines, isolated on solid flat #181A1B background, [MASTER STYLE SUFFIX]
```

**2.2. `Tal_02_SoiBong.png` — Bùa Soi Bóng**
```text
Vertical 1:2 traditional Vietnamese paper talisman charm, straight front 2D flat view, aged yellow Do paper (#E6D5A9) with slightly singed corners, hand-brushed vermilion red (#B83227) and sumi ink (#181A1B) symbol of a traditional oil lamp flame casting a split Yin-Yang human shadow silhouette below it, folk woodblock linework, isolated on solid flat #181A1B background, [MASTER STYLE SUFFIX]
```

**2.3. `Tal_03_EpKhai.png` — Bùa Ép Khai (Hương Dẫn Hồn)**
```text
Vertical 1:2 traditional Vietnamese paper talisman charm, straight front 2D flat view, darker tea-stained vermilion-tinted Do paper (#C2AD80 and #B83227), bold sumi ink (#181A1B) and bright vermilion brush strokes depicting three burning incense sticks with swirling binding smoke coils forming a solemn seal of truth, isolated on solid flat #181A1B background, [MASTER STYLE SUFFIX]
```

**2.4. `Tal_04_TroGao.png` — Bùa Tro Gạo**
```text
Vertical 1:2 traditional Vietnamese ritual talisman packet, straight front 2D view, folded aged yellow Do paper (#E6D5A9) tied around the middle with a braided vermilion red thread (#B83227), stamped with a red seal, slightly open top fold revealing raw white rice grains mixed with dark gray hearth ash inside, isolated on solid flat #181A1B background, [MASTER STYLE SUFFIX]
```

**2.5. `Tal_05_HoThan.png` — Bùa Hộ Thân**
```text
Vertical 1:2 sacred Vietnamese protective paper talisman charm, straight front 2D flat view, rich warm gold-tinted Do paper (#E8C56E), intricate symmetrical protective folk seal brushed in deep vermilion red (#B83227) and sumi ink (#181A1B) with a bold square vermilion stamp in the center, aura of warded safety, isolated on solid flat #181A1B background, [MASTER STYLE SUFFIX]
```

**2.6. `Tal_06_TinhQuan.png` — Bùa Tịnh Quán**
```text
Vertical 1:2 Vietnamese purification paper talisman charm, straight front 2D flat view, clean pale cream Do paper (#E6D5A9) brushed with calm sumi ink (#181A1B), vermilion accent (#B83227) and soft sage river-mist wash (#8FA8A1) depicting a tranquil lotus candle flame and rising purifying incense wisp, serene restorative mood, isolated on solid flat #181A1B background, [MASTER STYLE SUFFIX]
```

---

## 3. ĐỢT 1 — CHIẾC ĐÒ GIẤY, 4 MÓN LỄ & 6 BÓNG VÁCH *(ĐÃ TẠO — GIỮ NGUYÊN)*

> **Thư mục đích:** `UnityProject/Assets/_Game/Art/Items/` & `Characters/`.

### 3.1. Chiếc Đò Giấy (Thường & Siêu Thoát)

**`Boat_01_Unmanned.png` (`640x360`, `16:9`) — Chiếc Đò Giấy Không Người (Đêm 1–4)**
```text
Side-three-quarter 2D game prop of an empty handmade traditional Vietnamese votive paper ferry boat, crafted from aged yellow Do paper (#E6D5A9) over delicate split bamboo ribs, empty hollow cabin, a single small hand-painted vermilion red ink seal mark (#B83227) on the bow, weathered and solemnly still, no passengers, isolated on solid flat #181A1B background for clean cutout, [MASTER STYLE SUFFIX]
```
*(Crop vuông `256x256` thành `Boat_04_Icon_UI.png` cho `Offering_05_DoKhongNguoi.icon`).*

**`Boat_02_Liberation.png` (`640x360`, `16:9`) — Chiếc Đò Siêu Thoát (Đêm 5 — Img2Img từ `Boat_01_Unmanned.png`, denoise `0.38`)**
```text
Same handmade Vietnamese yellow Do paper ferry boat transformed into a sacred liberation boat, adorned with a warmly glowing golden paper lotus lantern (#E8C56E) hanging at the bow, a vermilion red paper ferry pass tag (#B83227) tied to the side, and fresh vermilion brush strokes along the gunwale, gentle peaceful warm golden aura, empty cabin ready to receive spirit lights, isolated on solid flat #181A1B background, [MASTER STYLE SUFFIX]
```

**`Boat_03_SpiritLight.png` (`128x128`, `1:1`) — Đốm sáng / Hình nhân siêu thoát trên đò (4 slot Đêm 5)**
```text
Tiny glowing warm golden spirit orb (#E8C56E) shaped subtly like a peaceful miniature folded paper human silhouette with soft radiant watercolor halo, centered on solid flat #181A1B background for clean additive/alpha sprite cutout, [MASTER STYLE SUFFIX]
```

### 3.2. 4 Món Lễ Vàng Mã (`256x256`) & 6 Bóng Vách (`520x840`)
- **`Item_Offer_TienVang.png`:** `Single 2D game item icon of bundles of traditional Vietnamese yellow and gold-foil joss paper money tied with red string next to a bundle of red incense sticks, 3/4 top-down view, isolated on flat #181A1B background, [MASTER STYLE SUFFIX]`
- **`Item_Offer_QuanAoGiay.png`:** `Single 2D game item icon of neatly folded traditional Vietnamese paper votive tunic clothes crafted from cream Do paper and muted vermilion trim, tied with bamboo twine, 3/4 top-down view, isolated on flat #181A1B background, [MASTER STYLE SUFFIX]`
- **`Item_Offer_NguaNhaGiay.png`:** `Single 2D game item icon of a small handmade Vietnamese folk votive paper horse in vermilion red and yellow Do paper beside two small paper effigy figures, 3/4 side view, isolated on flat #181A1B background, [MASTER STYLE SUFFIX]`
- **`Item_Offer_HoaDangTheDo.png`:** `Single 2D game item icon of a folded Vietnamese yellow paper lotus floating river lantern with a lit small candle inside, paired with a rectangular red-bordered paper ferry tag, 3/4 view, isolated on flat #181A1B background, [MASTER STYLE SUFFIX]`
- **`Shadow_Normal_Male/Female/Elder.png`, `Shadow_Faint_Spirit.png`, `Shadow_Distorted_Tall/Tendrils.png`:** Giữ nguyên bộ 6 bóng đơn sắc tách nền trắng từ Đợt 1.

---

## 4. ĐỢT 2A & ĐỢT 2B — 10 NHÂN VẬT CỐT TRUYỆN *(ĐÃ TẠO — GIỮ NGUYÊN: 18 ẢNH)*

> **Thư mục đích:** `UnityProject/Assets/_Game/Art/Characters/` (`720x960`, `3:4`).  
> **Trạng thái:** Toàn bộ 18 file PNG dưới đây **GIỮ NGUYÊN KHÔNG VẼ LẠI**. Lưu ý: **Chú Bảy thật** (`Char_Core_ChuBay_Base.png`) tiếp tục dùng cho cả 4 lần xuất hiện (`n1_03`, `n3_03`, `n4_04`, `n5_03`) vì là cùng 1 người; riêng **Ông Cả Lân** (`Char_N2_05_OngCaLan_*`) **CHỈ gán cho `n2_05`**, không dùng lại cho `n4_03` Ông Hai Phán.

### 4.1. Đợt 2A — Nhân vật cốt truyện Đêm 1–4 (6 nhân vật / 10 ảnh — Giữ nguyên)

| `customerId` | Nhân vật | File đã tạo (Giữ nguyên) | Trạng thái |
| :--- | :--- | :--- | :---: |
| `n1_03`, `n3_03`, `n4_04`, `n5_03` | **Chú Bảy (Thật)** | `Char_Core_ChuBay_Base.png` | **Giữ nguyên** |
| `n2_04` | **"Chú Bảy" (Giả)** | `Char_N2_04_ChuBayGia_Base.png` · `Char_N2_04_ChuBayGia_Revealed.png` | **Giữ nguyên** |
| `n2_05` | **Ông Cả Lân** *(chỉ dùng `n2_05`)* | `Char_N2_05_OngCaLan_Base.png` · `Char_N2_05_OngCaLan_Revealed.png` | **Giữ nguyên** |
| `n2_09` | **Ông Năm Chèo** | `Char_N2_09_OngNamCheo_Base.png` | **Giữ nguyên** |
| `n3_08` | **"Ông Nội" (Khách Đặc Biệt)** | `Char_N3_08_BongGiaOngNoi_Base.png` · `Char_N3_08_BongGiaOngNoi_Revealed.png` | **Giữ nguyên** |
| `n4_10` | **Ông Ba Hào (Thủ phạm)** | `Char_N4_10_OngBaHao_Base.png` · `Char_N4_10_OngBaHao_Revealed.png` | **Giữ nguyên** |

### 4.2. Đợt 2B — 4 Linh Hồn Đò Đêm 5 (4 nhân vật / 8 ảnh — Giữ nguyên)

| `customerId` | Nhân vật | File đã tạo (Giữ nguyên) | Trạng thái |
| :--- | :--- | :--- | :---: |
| `n5_02` | **Cô Ba Hàng Vải** | `Char_N5_02_CoBaHangVai_Base.png` · `Char_N5_02_CoBaHangVai_Revealed.png` | **Giữ nguyên** |
| `n5_05` | **Ông Tư Lái Đò** | `Char_N5_05_OngTuLaiDo_Base.png` · `Char_N5_05_OngTuLaiDo_Revealed.png` | **Giữ nguyên** |
| `n5_08` | **Người Đàn Ông Áo Mưa Cũ (Bố An)** | `Char_N5_08_BoCuaAn_Base.png` · `Char_N5_08_BoCuaAn_Revealed.png` | **Giữ nguyên** |
| `n5_10` | **Người Phụ Nữ Tìm Con (Mẹ An)** | `Char_N5_10_MeCuaAn_Base.png` · `Char_N5_10_MeCuaAn_Revealed.png` | **Giữ nguyên** |

---

## 5. ĐỢT 3 — 16 KHÁCH LẺ ĐỘC BẢN ĐÊM 1 & ĐÊM 2 *(21 ẢNH MỚI)*

> **Nhắc lại quy tắc bắt buộc cho Đợt 3–5:**
> - **MỌI ảnh `_Base.png`** (kể cả `EvilSpirit` & `BenevolentSpirit`) ghép với **`[BASE PORTRAIT STYLE SUFFIX]`** + **`[MASTER NEGATIVE PROMPT]`** + **`[BASE PORTRAIT EXTRA NEGATIVE]`** → vẽ như **người sống bình thường**, da dẻ tự nhiên, không khói/sương/aura, không tạo hình quá khả nghi.
> - **MỌI ảnh `_Revealed.png`** tạo bằng **Img2Img từ ảnh `_Base.png` tương ứng** (`Denoising Strength: 0.42–0.48`) ghép với **`[MASTER STYLE SUFFIX]`** + **`[MASTER NEGATIVE PROMPT]`**.

### 5.1. Khách lẻ Đêm 1 (9 khách — 11 ảnh) *(Trừ `n1_03` Chú Bảy đã có ở Đợt 2A)*

#### 1. `n1_01` — Bà Tư (`LivingNormal`) — `Char_n1_01_Base.png`
```text
Half-body front-facing portrait of a 52-year-old rural Vietnamese woman standing outside a wooden shop counter, hair tied back neatly, wearing a rain-speckled dark brown traditional long-sleeve ba-ba shirt, slightly red tear-rimmed eyes as if just cried from a family quarrel, clutching a crumpled floral cloth handkerchief in one hand, honest tired expression, headroom above head, isolated on solid flat #25332F background, [BASE PORTRAIT STYLE SUFFIX]
```

#### 2. `n1_02` — Anh Minh (Lái xe đêm) (`LivingNormal`) — `Char_n1_02_Base.png`
```text
Half-body front-facing portrait of a 32-year-old Vietnamese night truck driver standing at a shop counter, short messy hair, wearing a dusty dark charcoal windbreaker jacket, faint grease smudge on one hand, slightly tense hurried glance glancing sideways toward the road, a frayed red fabric car charm cord peeking slightly from his breast pocket, headroom above head, isolated on solid flat #25332F background, [BASE PORTRAIT STYLE SUFFIX]
```

#### 3. `n1_04` — Cô Mây (`BenevolentSpirit` — Base vẽ như người sống bình thường) — `Char_n1_04_Base.png`
```text
Half-body front-facing portrait of a gentle 28-year-old rural Vietnamese woman standing quietly at a shop counter, neat dark hair tied low, wearing a clean worn muted beige-brown traditional ba-ba blouse slightly frayed at the cuff and lightly damp from night chill, natural human skin tone with gentle melancholic kind eyes, completely ordinary living-like appearance without any mist or glow, headroom above head, isolated on solid flat #25332F background, [BASE PORTRAIT STYLE SUFFIX]
```

#### 4. `n1_05` — Ông Sáu (Thợ lưới xóm chài) (`LivingNormal`) — `Char_n1_05_Base.png`
```text
Half-body front-facing portrait of a weathered 60-year-old Vietnamese river fisherman standing at a shop counter, sun-tanned lined face, short graying hair, wearing a worn coarse brown cotton shirt damp at the shoulders from river mist, a thin red protection thread tied around his right wrist, straightforward calm gaze, headroom above head, isolated on solid flat #25332F background, [BASE PORTRAIT STYLE SUFFIX]
```

#### 5. `n1_06` — Kẻ Trùm Khăn Mưa (`EvilSpirit` — 2 ảnh)
- **`Char_n1_06_Base.png`** *(Vẽ như khách đi mưa bình thường, KHÔNG quá khả nghi)*:
```text
Half-body front-facing portrait of an ordinary 45-year-old rural Vietnamese villager bundled up against cold rain at a shop counter, wearing a dark cloth rain jacket with a dark scarf wrapped loosely around neck and chin for warmth against the wind, natural living skin tone and tired ordinary eyes, completely normal human appearance without mud or mist, headroom above head, isolated on solid flat #25332F background, [BASE PORTRAIT STYLE SUFFIX]
```
- **`Char_n1_06_Revealed.png`** *(Img2Img từ `Char_n1_06_Base.png`, denoise `0.45`)*:
```text
Same villager in dark rain jacket exposed as a drowned river evil spirit, the dark scarf singed and pulled down revealing a bloated chalk-white waterlogged face with dead milky eyes, raising swollen pale hands covered in black river silt and wet green-black river weeds, eerie vermilion talisman burn rim light, isolated on solid flat #25332F background, [MASTER STYLE SUFFIX]
```

#### 6. `n1_07` — Chị Lan (`LivingNormal`) — `Char_n1_07_Base.png`
```text
Half-body front-facing portrait of a neat 34-year-old Vietnamese woman standing at a shop counter, tidy shoulder-length dark hair, wearing a modest cream-olive buttoned blouse under a thin cardigan, holding a small neat fabric purse close to her chest, shy hesitant expression glancing slightly aside as if keeping a harmless personal secret, headroom above head, isolated on solid flat #25332F background, [BASE PORTRAIT STYLE SUFFIX]
```

#### 7. `n1_08` — Cô Hạnh (Khách chợ đêm) (`LivingNormal`) — `Char_n1_08_Base.png`
```text
Half-body front-facing portrait of a cheerful 23-year-old Vietnamese young woman returning from the night flower market, rain-dampened dark hair in a ponytail, warm rosy cheeks from walking fast, wearing a simple muted floral blouse under a light jacket, holding a woven basket overflowing with fresh yellow chrysanthemums, bright friendly eyes, headroom above head, isolated on solid flat #25332F background, [BASE PORTRAIT STYLE SUFFIX]
```

#### 8. `n1_09` — Cụ Đồ Già (`BenevolentSpirit` — Base vẽ như người sống bình thường) — `Char_n1_09_Base.png`
```text
Half-body front-facing portrait of a dignified 72-year-old Vietnamese elderly traditional scholar standing calmly at a shop counter, neat silver hair and wispy white beard, wearing an old faded charcoal-cream traditional ao dai tunic and a tidy aged yellow-beige cloth turban (khan xep), warm natural elderly human skin tone, serene scholarly gaze, completely ordinary living-like appearance without any mist or glow, headroom above head, isolated on solid flat #25332F background, [BASE PORTRAIT STYLE SUFFIX]
```

#### 9. `n1_10` — Gã Áo Tơi (`EvilSpirit` — 2 ảnh)
- **`Char_n1_10_Base.png`** *(Vẽ như nông dân mặc áo tơi đội nón tránh mưa bình thường)*:
```text
Half-body front-facing portrait of an ordinary 42-year-old Vietnamese rural man standing at a shop counter in the rain, wearing a traditional woven palm-leaf rain cloak (ao toi) over a dark shirt and an old bamboo conical hat (non la) angled slightly downward against the rain, natural human lower face and tanned skin clearly ordinary under the hat shadow, no mud or spooky effects, headroom above head, isolated on solid flat #25332F background, [BASE PORTRAIT STYLE SUFFIX]
```
- **`Char_n1_10_Revealed.png`** *(Img2Img từ `Char_n1_10_Base.png`, denoise `0.46`)*:
```text
Same man in the palm-leaf rain cloak violently exposed as a drowned evil spirit, the conical hat knocked backward revealing two pitch-black eye sockets packed with wet river mud on a chalk-pale bloated face, scorched frayed cloak revealing a rotting wet hemp rope and black weeds clinging to his swollen wrist, vermilion fire glow, isolated on solid flat #25332F background, [MASTER STYLE SUFFIX]
```

---

### 5.2. Khách lẻ Đêm 2 (7 khách — 10 ảnh) *(Trừ `n2_04`, `n2_05`, `n2_09` đã có ở Đợt 2A)*

#### 10. `n2_01` — Bà Hợi (Bán rau chợ sớm) (`LivingNormal`) — `Char_n2_01_Base.png`
```text
Half-body front-facing portrait of a hardworking 56-year-old Vietnamese vegetable market auntie standing at a shop counter, hair wrapped in a plain dark cloth headband, wearing a rain-dampened dark brown ba-ba blouse, a colorful five-color good-luck string tied at her wrist, holding the rim of a woven bamboo vegetable basket with fresh green mustard leaves peeking out, brisk anxious honest expression, headroom above head, isolated on solid flat #25332F background, [BASE PORTRAIT STYLE SUFFIX]
```

#### 11. `n2_02` — Cô Gái Che Ô Giấy (`EvilSpirit` — 2 ảnh)
- **`Char_n2_02_Base.png`** *(Vẽ như cô gái đi mưa cầm ô giấy bình thường, KHÔNG quá khả nghi)*:
```text
Half-body front-facing portrait of a quiet 25-year-old Vietnamese young woman standing at a shop counter, wearing a modest dark muted plum-brown traditional ao dai damp from drizzle, holding an oiled-paper traditional umbrella resting lightly on her shoulder slightly shading her brow, natural smooth human skin tone and polite reserved eyes, completely normal human appearance without mud or mist, headroom above head, isolated on solid flat #25332F background, [BASE PORTRAIT STYLE SUFFIX]
```
- **`Char_n2_02_Revealed.png`** *(Img2Img từ `Char_n2_02_Base.png`, denoise `0.45`)*:
```text
Same woman in dark ao dai exposed as a drowned river evil spirit, the oiled-paper umbrella scorched and tilted back revealing a waterlogged chalk-white face with dead staring eyes, raising a swollen pale wrist with dark slimy river weeds crawling out from under her wet sleeve, eerie red burn light, isolated on solid flat #25332F background, [MASTER STYLE SUFFIX]
```

#### 12. `n2_03` — Anh Thiện (Lái đò bến trên) (`LivingNormal`) — `Char_n2_03_Base.png`
```text
Half-body front-facing portrait of a sturdy 36-year-old Vietnamese river ferryman standing at a shop counter, rain-wet short dark hair, rugged sun-tanned friendly face, wearing a heavy wet dark canvas rain poncho over a simple cotton tee, weathered calloused hands resting naturally, candid reliable expression, headroom above head, isolated on solid flat #25332F background, [BASE PORTRAIT STYLE SUFFIX]
```

#### 13. `n2_06` — Bé Tí (`BenevolentSpirit` — Base vẽ như cậu bé sống bình thường) — `Char_n2_06_Base.png`
```text
Half-body front-facing portrait of a sweet 8-year-old rural Vietnamese boy standing up close to a wooden shop counter, neat dark bowl-cut hair, big innocent round dark eyes, wearing a simple worn faded cream-brown short-sleeve village shirt with a tiny red-string fabric peace pouch peeking at his collar, warm natural healthy child skin tone, completely ordinary living-like appearance without any mist or glow, headroom above head, isolated on solid flat #25332F background, [BASE PORTRAIT STYLE SUFFIX]
```

#### 14. `n2_07` — Gã Hành Khách Lỡ Đò (`EvilSpirit` — 2 ảnh)
- **`Char_n2_07_Base.png`** *(Vẽ như hành khách đi đường xa bình thường, KHÔNG quá khả nghi)*:
```text
Half-body front-facing portrait of an ordinary tired 38-year-old Vietnamese male traveler standing politely at a shop counter, wearing a rumpled faded gray buttoned collared shirt slightly damp at the shoulders with a worn canvas shoulder bag strap across his chest, natural living skin tone, weary calm eyes like a commuter who missed the last bus, no mud or creepy look, headroom above head, isolated on solid flat #25332F background, [BASE PORTRAIT STYLE SUFFIX]
```
- **`Char_n2_07_Revealed.png`** *(Img2Img từ `Char_n2_07_Base.png`, denoise `0.45`)*:
```text
Same gray-shirted traveler exposed as a drowned river evil spirit, face turned corpse-gray and waterlogged with cloudy white eyes and crooked tilted neck, raising clenched hands with thick black river mud packed under all ten fingernails and rice-ash burn marks across his wrists, eerie vermilion shadow, isolated on solid flat #25332F background, [MASTER STYLE SUFFIX]
```

#### 15. `n2_08` — Bà Lành (`LivingNormal`) — `Char_n2_08_Base.png`
```text
Half-body front-facing portrait of a frail kind 66-year-old Vietnamese grandmother standing cautiously at a shop counter, silver-gray hair in a neat bun, wearing a worn thin knitted dark-ochre cardigan over a traditional blouse, clasping both hands nervously near her chest with worried motherly eyes, warm human skin tone, headroom above head, isolated on solid flat #25332F background, [BASE PORTRAIT STYLE SUFFIX]
```

#### 16. `n2_10` — Khách Áo Vải Nâu (`EvilSpirit` — Boss Đêm 2, 2 ảnh)
- **`Char_n2_10_Base.png`** *(Vẽ như ông chú lịch thiệp bình thường, ngụy trang cực kín)*:
```text
Half-body front-facing portrait of a refined polite 52-year-old Vietnamese uncle standing neatly with arms folded at a shop counter, tidy combed graying hair, wearing a clean high-collared dark brown coarse-linen traditional buttoned shirt, warm natural living skin tone, calm courteous gentle smile like an old chess friend, completely normal human appearance without any hint of mud or horror, headroom above head, isolated on solid flat #25332F background, [BASE PORTRAIT STYLE SUFFIX]
```
- **`Char_n2_10_Revealed.png`** *(Img2Img từ `Char_n2_10_Base.png`, denoise `0.46`)*:
```text
Same refined man in dark brown buttoned shirt brutally exposed as a drowned river evil spirit, his smooth human face cracking apart like dry clay revealing dark mud underneath and hollow dead eyes, thick black river sludge and dark weeds oozing upward out of his tight collar onto his chin, sparks of vermilion talisman fire, isolated on solid flat #25332F background, [MASTER STYLE SUFFIX]
```

---

## 6. ĐỢT 4 — 8 KHÁCH LẺ ĐỘC BẢN ĐÊM 3 *(11 ẢNH MỚI)*

> *(Trừ `n3_03` Chú Bảy thật & `n3_08` "Ông Nội" giả đã có ở Đợt 2A. Tiếp tục áp dụng quy tắc `Base` như người sống bình thường!)*

#### 17. `n3_01` — Anh Đạt (Thợ sửa điện trực đêm) (`LivingNormal`) — `Char_n3_01_Base.png`
```text
Half-body front-facing portrait of an exhausted 30-year-old Vietnamese utility electrician standing at a shop counter, wearing a wet faded ochre-yellow protective rain jacket and a worn safety helmet, utility worker ID lanyard hanging on his chest, tired honest face with stubble from working the night storm shift, warm human skin tone, headroom above head, isolated on solid flat #25332F background, [BASE PORTRAIT STYLE SUFFIX]
```

#### 18. `n3_02` — Chị Thơm (Người buôn hương dạo) (`GuiltyLiar` — Người sống, 2 ảnh)
- **`Char_n3_02_Base.png`** *(Người sống đời thường)*:
```text
Half-body front-facing portrait of a chatty 40-year-old Vietnamese female street peddler standing at a shop counter, hair clipped up neatly, wearing a muted vintage floral patterned jacket over a dark top, holding the handle of a covered woven market basket, ingratiating sweet smile while glancing slyly toward the counter, warm living human skin tone, headroom above head, isolated on solid flat #25332F background, [BASE PORTRAIT STYLE SUFFIX]
```
- **`Char_n3_02_Revealed.png`** *(Img2Img từ `Char_n3_02_Base.png`, denoise `0.38` — **NGƯỜI SỐNG lúng túng, KHÔNG phải ma**)*:
```text
Same 40-year-old living Vietnamese woman in floral jacket caught red-handed lying under thin incense smoke, face flushed deeply with embarrassment and sweat on her brow, wide guilty flustered eyes, stammering awkwardly while gripping her basket tight, strictly a normal living human, isolated on solid flat #25332F background, [BASE PORTRAIT STYLE SUFFIX]
```

#### 19. `n3_04` — Cô Sợi (Thợ may) (`BenevolentSpirit` — Base vẽ như người sống bình thường) — `Char_n3_04_Base.png`
```text
Half-body front-facing portrait of a slender polite 25-year-old Vietnamese seamstress standing quietly at a shop counter, neat braided dark hair, wearing a clean modest faded cream-beige cotton blouse, a small worn brass sewing thimble on her right index finger resting gently near her waist, natural warm human skin tone, gentle soft humble eyes, completely ordinary living-like appearance without any mist or glow, headroom above head, isolated on solid flat #25332F background, [BASE PORTRAIT STYLE SUFFIX]
```

#### 20. `n3_05` — Bà Cụ Khăn Mỏ Quạ (`EvilSpirit` — 2 ảnh)
- **`Char_n3_05_Base.png`** *(Vẽ như bà cụ quê đi lễ chùa bình thường, KHÔNG quá khả nghi)*:
```text
Half-body front-facing portrait of an ordinary petite 72-year-old northern Vietnamese village grandmother standing slightly stooped at a shop counter, wearing a traditional black crow-beak folded headscarf (khan mo qua) and an aged dark brown traditional ao dai coat, natural wrinkled living elderly skin tone and gentle polite grandmotherly expression, completely normal human look without mud or mist, headroom above head, isolated on solid flat #25332F background, [BASE PORTRAIT STYLE SUFFIX]
```
- **`Char_n3_05_Revealed.png`** *(Img2Img từ `Char_n3_05_Base.png`, denoise `0.46`)*:
```text
Same elderly figure exposed as a drowned river evil spirit, the black crow-beak headscarf scorched and slipping off revealing matted dripping gray hair over a bloated chalk-white dead face with wide hollow eyes, lifting crooked pale hands with long mud-blackened fingernails, eerie vermilion flame rim light, isolated on solid flat #25332F background, [MASTER STYLE SUFFIX]
```

#### 21. `n3_06` — Ông Tám (Khách huyện bên) (`LivingNormal`) — `Char_n3_06_Base.png`
```text
Half-body front-facing portrait of a solemn 52-year-old Vietnamese man visiting from the neighboring district, weathered honest face with quiet grief, wearing a dark slate collared button-up shirt soaked dark at both shoulders from rain, corner of a fresh paper bus ticket visible in his breast pocket, natural human skin tone, headroom above head, isolated on solid flat #25332F background, [BASE PORTRAIT STYLE SUFFIX]
```

#### 22. `n3_07` — Chú Tư Kéo Nhị (`BenevolentSpirit` — Base vẽ như người sống bình thường) — `Char_n3_07_Base.png`
```text
Half-body front-facing portrait of a lean warm-hearted 56-year-old Vietnamese folk musician standing at a shop counter, graying short hair, gentle weathered smile, wearing a faded worn dark brown ba-ba shirt, tucking the wooden neck of an old traditional Vietnamese two-string fiddle (dan nhi) under one arm, natural living human skin tone, completely ordinary appearance without any mist or glow, headroom above head, isolated on solid flat #25332F background, [BASE PORTRAIT STYLE SUFFIX]
```

#### 23. `n3_09` — Cô Nguyệt (`LivingNormal`) — `Char_n3_09_Base.png`
```text
Half-body front-facing portrait of a warm anxious 46-year-old Vietnamese mother standing at a shop counter, damp neatly pinned hair, wearing a muted dark-green rain-speckled light coat, holding the wooden handle of a closed dark cloth umbrella, caring worried eyes full of living warmth, headroom above head, isolated on solid flat #25332F background, [BASE PORTRAIT STYLE SUFFIX]
```

#### 24. `n3_10` — Kẻ Đội Nón Cũ (`EvilSpirit` — Boss Đêm 3, 2 ảnh)
- **`Char_n3_10_Base.png`** *(Vẽ như người đàn ông đi mưa đội nón lá cũ bình thường)*:
```text
Half-body front-facing portrait of an ordinary quiet 46-year-old Vietnamese man standing calmly at a shop counter, wearing a dark charcoal rain jacket buttoned neatly and an old weathered conical bamboo hat angled slightly forward against night rain, natural human lower face and ordinary calm demeanor, no mud or creepy distortion, headroom above head, isolated on solid flat #25332F background, [BASE PORTRAIT STYLE SUFFIX]
```
- **`Char_n3_10_Revealed.png`** *(Img2Img từ `Char_n3_10_Base.png`, denoise `0.46`)*:
```text
Same man in dark jacket exposed as a drowned river evil spirit, the old conical hat blown backward revealing a bloated corpse-gray face screaming with blackened mouth dripping dark water, rotting river snail shells and black river silt crusted around his collar and shoulders, eerie green-red talisman smoke, isolated on solid flat #25332F background, [MASTER STYLE SUFFIX]
```

---

## 7. ĐỢT 5 — 13 KHÁCH LẺ ĐỘC BẢN ĐÊM 4 & ĐÊM 5 *(19 ẢNH MỚI)*

> *(Trừ `n4_04`, `n4_10`, `n5_03` đã có ở Đợt 2A và 4 Linh hồn đò `n5_02`, `n5_05`, `n5_08`, `n5_10` đã có ở Đợt 2B.)*

### 7.1. Khách lẻ Đêm 4 (8 khách — 12 ảnh)

#### 25. `n4_01` — Anh Quân (Khách về quê Rằm) (`LivingNormal`) — `Char_n4_01_Base.png`
```text
Half-body front-facing portrait of a 29-year-old Vietnamese young man just arrived home on a motorbike through heavy rain, wet dark hair, wearing a soaked dark olive-gray zip-up windbreaker with collar turned up against the chill, slightly flushed nose and tired eyes from catching a cold, rubbing his chilled hands together, warm human skin tone, headroom above head, isolated on solid flat #25332F background, [BASE PORTRAIT STYLE SUFFIX]
```

#### 26. `n4_02` — Người Phụ Nữ Bế Gói Vải (`EvilSpirit` — 2 ảnh)
- **`Char_n4_02_Base.png`** *(Vẽ như người mẹ bế con trong bọc vải hoa tránh mưa bình thường)*:
```text
Half-body front-facing portrait of an ordinary 30-year-old Vietnamese young mother standing at a shop counter, neat damp dark hair, wearing a simple dark traditional long tunic, cradling a neat folded floral-print baby blanket bundle gently against her chest as if holding a sleeping infant out of the rain, gentle tired natural human face and warm skin tone, no dripping black water or mist, headroom above head, isolated on solid flat #25332F background, [BASE PORTRAIT STYLE SUFFIX]
```
- **`Char_n4_02_Revealed.png`** *(Img2Img từ `Char_n4_02_Base.png`, denoise `0.46`)*:
```text
Same dark-robed woman violently exposed as a drowned river evil spirit, head snapped unnaturally sideways with pale dead eyes and grimace, the floral cloth bundle in her arms scorched torn open revealing a rotting dark driftwood log tangled in slimy black river weeds instead of a baby, eerie vermilion glow, isolated on solid flat #25332F background, [MASTER STYLE SUFFIX]
```

#### 27. `n4_03` — Ông Hai Phán (Thầy bói chợ huyện) (`GuiltyLiar` — Người sống, tách hẳn khỏi `n2_05`, 2 ảnh)
- **`Char_n4_03_Base.png`** *(Người sống đời thường — mồi nhử Đêm 4)*:
```text
Half-body front-facing portrait of a stout 58-year-old Vietnamese village fortune-teller standing pompously at a shop counter, round smug face, wearing an aged dark ochre-brown brocade traditional tunic, round reading glasses perched low on his nose, fanning himself casually with a small folding paper fan, shrewd greedy eyes, warm living human skin tone, headroom above head, isolated on solid flat #25332F background, [BASE PORTRAIT STYLE SUFFIX]
```
- **`Char_n4_03_Revealed.png`** *(Img2Img từ `Char_n4_03_Base.png`, denoise `0.38` — **NGƯỜI SỐNG hoảng loạn, KHÔNG phải ma**)*:
```text
Same stout 58-year-old living Vietnamese fortune-teller exposed under thin incense smoke, reading glasses crooked on his nose, face flushed red glistening with nervous sweat, mouth agape in panicked guilt clutching his closed paper fan to his chest, strictly a normal living human, isolated on solid flat #25332F background, [BASE PORTRAIT STYLE SUFFIX]
```

#### 28. `n4_05` — Bà Sáu Bến Mới (Bán nước bến đò) (`LivingNormal`) — `Char_n4_05_Base.png`
```text
Half-body front-facing portrait of a lively healthy 60-year-old Vietnamese tea-stall auntie standing at a shop counter, hair tucked cleanly under a thin rain-wet clear-dark plastic poncho over a traditional blouse, rosy weathered cheeks full of vitality, carrying a small woven basket with fresh green betel nuts, bright energetic eyes, headroom above head, isolated on solid flat #25332F background, [BASE PORTRAIT STYLE SUFFIX]
```

#### 29. `n4_06` — Gã Thương Lái Áo Đen (`EvilSpirit` — 2 ảnh)
- **`Char_n4_06_Base.png`** *(Vẽ như thương lái lịch thiệp bình thường, KHÔNG quá khả nghi)*:
```text
Half-body front-facing portrait of a composed dignified 44-year-old Vietnamese river merchant standing at a shop counter, neat parted dark hair, wearing a smart high-collared black cloth coat buttoned neatly to the throat, natural living skin tone, calm polite businesslike expression, completely normal human appearance without mud or mist, headroom above head, isolated on solid flat #25332F background, [BASE PORTRAIT STYLE SUFFIX]
```
- **`Char_n4_06_Revealed.png`** *(Img2Img từ `Char_n4_06_Base.png`, denoise `0.45`)*:
```text
Same merchant in black coat exposed as a drowned evil spirit, his neat high collar scorched open revealing a deep dark-purple bruised rope ligature mark packed with black river silt around his pale swollen neck, corpse-gray face and cold hostile dead eyes, vermilion smoke, isolated on solid flat #25332F background, [MASTER STYLE SUFFIX]
```

#### 30. `n4_07` — Cụ Bà Lạc Cháu (`BenevolentSpirit` — Base vẽ như người sống bình thường) — `Char_n4_07_Base.png`
```text
Half-body front-facing portrait of a gentle 72-year-old Vietnamese grandmother standing peacefully at a shop counter, snow-white hair twisted into a tidy bun pinned with a smooth antique bone hairpin, wearing a clean neatly pressed worn brown cotton blouse, natural warm elderly human skin tone, compassionate glistening eyes with a hint of quiet sorrow, completely ordinary living-like appearance without any mist or glow, headroom above head, isolated on solid flat #25332F background, [BASE PORTRAIT STYLE SUFFIX]
```

#### 31. `n4_08` — Chị Hoa (`LivingNormal`) — `Char_n4_08_Base.png`
```text
Half-body front-facing portrait of a hurried 31-year-old Vietnamese woman standing at a shop counter out of breath from running in the rain, long damp dark hair over her shoulders, wearing a simple everyday muted dark-beige jacket, holding a small lit smartphone lightly in one hand, warm flushed cheeks and earnest hasty expression, headroom above head, isolated on solid flat #25332F background, [BASE PORTRAIT STYLE SUFFIX]
```

#### 32. `n4_09` — Kẻ Kéo Lưới Đêm (`EvilSpirit` — 2 ảnh)
- **`Char_n4_09_Base.png`** *(Vẽ như ngư dân kéo lưới đêm bình thường, KHÔNG quá khả nghi)*:
```text
Half-body front-facing portrait of a broad-shouldered 43-year-old Vietnamese night fisherman standing at a shop counter, wet hair, wearing a dark damp work shirt with a folded old dark fishing net draped naturally over one shoulder, tanned weathered human skin tone and gruff tired ordinary expression, no black mud puddle or monstrous eyes, headroom above head, isolated on solid flat #25332F background, [BASE PORTRAIT STYLE SUFFIX]
```
- **`Char_n4_09_Revealed.png`** *(Img2Img từ `Char_n4_09_Base.png`, denoise `0.46`)*:
```text
Same hulking fisherman exposed as a ferocious drowned river evil spirit, the rotting fishing net smoking and biting deep into chalk-white bloated wrists dripping thick black river mud and green-black weeds, distorted snarling drowned face with cloudy glaring eyes, intense vermilion burn light, isolated on solid flat #25332F background, [MASTER STYLE SUFFIX]
```

---

### 7.2. Khách lẻ Đêm 5 (5 khách — 7 ảnh) *(Trừ `n5_03` Chú Bảy & 4 Linh hồn đò Đợt 2B)*

#### 33. `n5_01` — Bà Năm Xóm Chợ (`LivingNormal`) — `Char_n5_01_Base.png`
```text
Half-body front-facing portrait of a friendly brisk 63-year-old Vietnamese market grandmother standing at a shop counter early on Full Moon night, wearing a neat dry muted gray thin jacket and a traditional checkered khan ran scarf tied tidily on her head, warm cheerful wrinkled face full of living warmth, headroom above head, isolated on solid flat #25332F background, [BASE PORTRAIT STYLE SUFFIX]
```

#### 34. `n5_04` — Cô Giáo Thảo (`BenevolentSpirit` — Base vẽ như người sống bình thường) — `Char_n5_04_Base.png`
```text
Half-body front-facing portrait of a poised gentle 27-year-old Vietnamese village schoolteacher standing serenely at a shop counter, neat dark hair tied cleanly at the nape, wearing a simple clean faded ivory-cream traditional ao dai, holding an old worn paper gradebook gently against her side, warm natural human skin tone, calm kind eyes, completely ordinary living-like appearance without any mist or glow, headroom above head, isolated on solid flat #25332F background, [BASE PORTRAIT STYLE SUFFIX]
```

#### 35. `n5_06` — Anh Hải (Khách đi lễ đêm Rằm) (`LivingNormal`) — `Char_n5_06_Base.png`
```text
Half-body front-facing portrait of a 35-year-old Vietnamese man who drove all night from the city to make it home for the Full Moon festival, tidy short hair, wearing a neat dark navy-charcoal casual jacket lightly damp from night dew, visibly tired slightly bloodshot eyes from lack of sleep yet warm ordinary human skin tone and polite steady expression, headroom above head, isolated on solid flat #25332F background, [BASE PORTRAIT STYLE SUFFIX]
```

#### 36. `n5_07` — Kẻ Đeo Đá Cổ (`EvilSpirit` — 2 ảnh)
- **`Char_n5_07_Base.png`** *(Vẽ như người đàn ông quấn khăn tối dày quanh cổ bình thường, KHÔNG quá khả nghi)*:
```text
Half-body front-facing portrait of a stocky 39-year-old Vietnamese man standing slightly hunched at a shop counter, damp short hair, wearing a simple dark short-sleeve work shirt with a thick heavy dark cloth scarf wrapped loosely around his neck, ordinary tanned living human skin tone and tired gruff glance, no stone visible and no monstrous features, headroom above head, isolated on solid flat #25332F background, [BASE PORTRAIT STYLE SUFFIX]
```
- **`Char_n5_07_Revealed.png`** *(Img2Img từ `Char_n5_07_Base.png`, denoise `0.46` — **Hung dữ KHÔNG rơi lệ** để phân biệt rõ với 4 Oán linh Đêm 5)*:
```text
Same stocky man violently exposed as a vicious drowned river abyss demon, the neck scarf burned away exposing a rotting hemp rope weighted with a heavy river stone biting into bloated chalk-white flesh, bloodshot glaring eyes and jagged blackened teeth twisted in a pure predatory snarl with zero tears, vermilion sparks, isolated on solid flat #25332F background, [MASTER STYLE SUFFIX]
```

#### 37. `n5_09` — Bóng Rêu Quấn Mặt (`EvilSpirit` — Bẫy giả khóc ngay trước Mẹ An, 2 ảnh)
- **`Char_n5_09_Base.png`** *(Vẽ như người phụ nữ đang cầm khăn che nửa mặt khóc buồn bình thường — đánh lừa cực tự nhiên)*:
```text
Half-body front-facing portrait of a slender 34-year-old Vietnamese woman in a simple dark damp long-sleeve blouse standing at a shop counter, holding a damp folded cloth handkerchief gently across her lower face and mouth as if quietly wiping away tears, sad pleading human eyes above the cloth, natural human skin tone without any river weeds or eerie mist, headroom above head, isolated on solid flat #25332F background, [BASE PORTRAIT STYLE SUFFIX]
```
- **`Char_n5_09_Revealed.png`** *(Img2Img từ `Char_n5_09_Base.png`, denoise `0.47` — Lật mặt bẫy giả khóc đầy sốc)*:
```text
Same dark-bloused figure horrifyingly exposed as a deceptive drowned evil spirit, the wet handkerchief burned away dropping from her hand to reveal a grotesque wide slit-mouthed manic grin oozing thick black river mud, slimy black river weeds coiling across chalk-white cheeks and malicious laughing eyes, dramatic vermilion talisman flash, isolated on solid flat #25332F background, [MASTER STYLE SUFFIX]
```

---

## 8. HANDOFF CHO CODER — BẢNG MAPPING 1-1 ĐỦ 50 KHÁCH & QUY TẮC `ArtAutoBindTool`

### 8.1. Quy tắc Sửa `ArtAutoBindTool` (Gọn, Không Hardcode 50 Dòng!)
1. **Xóa sạch mapping cũ:** Gỡ bỏ toàn bộ bảng ánh xạ `Char_Evil_*`, `Char_Arch_*` và gỡ nhánh cũ trỏ `n4_03` sang `Char_N2_05_OngCaLan`.
2. **Logic tự động bind cho từng `CustomerDataSO` (quét `Assets/_Game/Art/Characters/`, không phân biệt hoa thường):**
   ```csharp
   // 1. Ngoại lệ duy nhất: Chú Bảy thật xuất hiện 4 đêm dùng chung 1 file
   if (id == "n1_03" || id == "n3_03" || id == "n4_04" || id == "n5_03")
   {
       baseSpr = LoadChar("Char_Core_ChuBay_Base");
       revSpr  = baseSpr;
   }
   else
   {
       // 2. Ưu tiên khớp chuẩn mới 1-1: Char_{id}_Base.png (Đợt 3, 4, 5)
       //    Nếu chưa thấy thì khớp tiền tố mở rộng: Char_{id}_*_Base.png (tự bắt gọn Đợt 2A & 2B!)
       baseSpr = FindExactOrPrefix(charFolder, $"Char_{id}_Base", $"Char_{id}_", "_Base");
       revSpr  = FindExactOrPrefix(charFolder, $"Char_{id}_Revealed", $"Char_{id}_", "_Revealed");

       // 3. Nếu khách không có ảnh _Revealed (LivingNormal / BenevolentSpirit) -> dùng chung Base
       if (baseSpr != null && revSpr == null) revSpr = baseSpr;
   }
   // 4. Nếu baseSpr == null (chưa vẽ tới đợt đó) -> LogWarning & GIỮ NGUYÊN placeholder hiện tại.
   ```

### 8.2. Bảng Đối Chiếu Toàn Bộ 50 `customerId` → Tên File Đích

| Đêm | `.01` | `.02` | `.03` | `.04` | `.05` | `.06` | `.07` | `.08` | `.09` | `.10` |
| :-: | :--- | :--- | :--- | :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| **Đ1** | `Char_n1_01_Base` | `Char_n1_02_Base` | **`Char_Core_ChuBay_Base`** *(2A)* | `Char_n1_04_Base` | `Char_n1_05_Base` | `Char_n1_06_Base` *(+Rev)* | `Char_n1_07_Base` | `Char_n1_08_Base` | `Char_n1_09_Base` | `Char_n1_10_Base` *(+Rev)* |
| **Đ2** | `Char_n2_01_Base` | `Char_n2_02_Base` *(+Rev)* | `Char_n2_03_Base` | **`Char_N2_04_ChuBayGia_*`** *(2A)* | **`Char_N2_05_OngCaLan_*`** *(2A)* | `Char_n2_06_Base` | `Char_n2_07_Base` *(+Rev)* | `Char_n2_08_Base` | **`Char_N2_09_OngNamCheo_Base`** *(2A)* | `Char_n2_10_Base` *(+Rev)* |
| **Đ3** | `Char_n3_01_Base` | `Char_n3_02_Base` *(+Rev)* | **`Char_Core_ChuBay_Base`** *(2A)* | `Char_n3_04_Base` | `Char_n3_05_Base` *(+Rev)* | `Char_n3_06_Base` | `Char_n3_07_Base` | **`Char_N3_08_BongGiaOngNoi_*`** *(2A)* | `Char_n3_09_Base` | `Char_n3_10_Base` *(+Rev)* |
| **Đ4** | `Char_n4_01_Base` | `Char_n4_02_Base` *(+Rev)* | `Char_n4_03_Base` *(+Rev)* | **`Char_Core_ChuBay_Base`** *(2A)* | `Char_n4_05_Base` | `Char_n4_06_Base` *(+Rev)* | `Char_n4_07_Base` | `Char_n4_08_Base` | `Char_n4_09_Base` *(+Rev)* | **`Char_N4_10_OngBaHao_*`** *(2A)* |
| **Đ5** | `Char_n5_01_Base` | **`Char_N5_02_CoBaHangVai_*`** *(2B)* | **`Char_Core_ChuBay_Base`** *(2A)* | `Char_n5_04_Base` | **`Char_N5_05_OngTuLaiDo_*`** *(2B)* | `Char_n5_06_Base` | `Char_n5_07_Base` *(+Rev)* | **`Char_N5_08_BoCuaAn_*`** *(2B)* | `Char_n5_09_Base` *(+Rev)* | **`Char_N5_10_MeCuaAn_*`** *(2B)* |

> **Tổng kết số lượng:** 18 ảnh Đợt 2A + 2B *(giữ nguyên)* + 21 ảnh Đợt 3 + 11 ảnh Đợt 4 + 19 ảnh Đợt 5 = **69 ảnh PNG độc bản** phủ trọn 50 lượt khách (**0 trùng mặt khách lạ/ác linh xuyên suốt cả 5 đêm**).

---

## 9. ĐỢT 6 — TOÀN BỘ 16 TRANH CG CHO 5 ENDING (`1920x1080`, `16:9` — `Assets/_Game/Art/CG_Endings/`)

> **Khớp 100% tên file & kịch bản trong `docs/story/Endings.md` và `EndingDataSO` (`Ending_01..05`).**  
> **Lưu ý bố cục:** Giữ `20%` cạnh dưới tối dịu để chữ `narrationText` nổi rõ. Khung **`[Gallery Thumb]`** cắt/resize `640x360` cho `EndingDataSO.galleryThumbnail`.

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
