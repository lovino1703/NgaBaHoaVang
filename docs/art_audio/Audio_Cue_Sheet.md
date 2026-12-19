# AUDIO CUE SHEET — NGÃ BA HÓA VÀNG

> **Mục đích:** Bảng kê sản xuất & tích hợp âm thanh thực chiến cho **Bước 8**, khớp 100% với `AudioManager.cs` (3 kênh độc lập: `bgmSource`, `ambienceSource`, `sfxSource`), `NightConfigSO` (`NightConfig_01..05`), `EndingDataSO` (`Ending_01..05`) và toàn bộ lệnh `PlaySfx(...)` đã gọi sẵn trong mã nguồn C#.  
> **Thư mục gốc trong Unity:** `UnityProject/Assets/_Game/Audio/` (`BGM/`, `Ambience/`, `SFX/`).

---

## 1. QUY CHUẨN KỸ THUẬT & LƯU Ý MIXING QUAN TRỌNG

| Kênh | Thư mục đích | Định dạng | Loudness / Peak | Unity AudioImporter Settings |
| :--- | :--- | :---: | :---: | :--- |
| **BGM** | `Assets/_Game/Audio/BGM/` | `.ogg` *(44.1 kHz, Stereo)* | `-17 LUFS` *(Peak `-2 dBFS`)* | `Load Type: Streaming` · `Compression: Vorbis (70%)` · Seamless Loop |
| **Ambience** | `Assets/_Game/Audio/Ambience/` | `.ogg` *(44.1 kHz, Stereo)* | `-14 LUFS` *(Peak `-2 dBFS`)* | `Load Type: Compressed In Memory` · `Vorbis (70%)` · Seamless Loop |
| **SFX** | `Assets/_Game/Audio/SFX/` | `.wav` *(44.1 kHz, 16-bit)* | Peak `-3 dBFS` | `Load Type: Decompress On Load` · `Compression: PCM` · Cắt sát đầu `< 5ms` |

> **Lưu ý kỹ thuật thực tế từ code (`NightFlowController.cs:161`):**  
> Khi bắt đầu đêm, code gọi `AudioManager.Instance.PlayAmbience(ambienceClip, rainIntensity)` — tức âm lượng kênh Ambience được nhân trực tiếp với `rainIntensity` của từng đêm (`Đ1: 0.25`, `Đ2: 0.45`, `Đ3: 0.60`, `Đ4: 0.78`, `Đ5: 0.35`). Vì vậy các file `AMB_*` cần xuất đủ độ lớn chuẩn **`-14 LUFS`** để ở Đêm 1 (`0.25`) và Đêm 5 (`0.35`) vẫn nghe rõ tiếng sương đêm và sóng sông vỗ bờ.

---

## 2. DANH SÁCH BGM — NHẠC NỀN (`UnityProject/Assets/_Game/Audio/BGM/`)

> **Tổng cộng:** **8 track** (7 track **P0** cốt lõi + 1 track **P1** tách riêng sắc thái cho Ending 2/4 nếu muốn chi tiết hóa tối đa theo `docs/story/Endings.md`).

| # | Tên file chuẩn (`Audio/BGM/`) | Độ dài | Ưu tiên | Nơi gắn trong Unity | Nhạc cụ & Prompt sinh nhạc AI / Tìm kiếm |
| :-: | :--- | :---: | :-: | :--- | :--- |
| 1 | `BGM_00_MainMenu.ogg` | `1:45` *(Loop)* | **P0** | `MainMenuScene` *(phát trong `MainMenuController.Start`)* | **Màu sắc:** Tĩnh lặng, ma mị cổ kính, không hù dọa.<br>**Prompt:** `Slow atmospheric Vietnamese folk ambient music, sparse plucked dan tranh zither and soft deep wooden temple bell resonance, dark misty river night mood, minimal instrumental, seamless loop, 62 BPM, no vocals, no modern drums` |
| 2 | `BGM_01_NightCalm.ogg` | `2:15` *(Loop)* | **P0** | `NightConfig_01.bgmClip`<br>`NightConfig_02.bgmClip` | **Màu sắc:** Đời thường pha u tịch tiệm cổ đầu tháng Bảy, nhẹ nhàng đủ đọc thoại lâu không mệt.<br>**Prompt:** `Quiet mysterious Vietnamese folk underscore, gentle slow dan nguyet moon lute and soft warm low drone, antique lantern shop at night, contemplative investigative mood, sparse notes, seamless loop, 66 BPM, no percussion, no vocals` |
| 3 | `BGM_02_NightTense.ogg` | `2:15` *(Loop)* | **P0** | `NightConfig_03.bgmClip` | **Màu sắc:** Nghi hoặc tăng dần (đêm xuất hiện kẻ giả Ông Nội), có phách gỗ / mõ trầm rất khẽ.<br>**Prompt:** `Suspenseful dark Vietnamese spiritual mystery soundtrack, low mournful dan bau monochord bends, subtle distant wooden clapper pulse, uncanny psychological tension, misty midnight alley, seamless loop, 70 BPM, no vocals` |
| 4 | `BGM_03_NightApRam.ogg` | `2:15` *(Loop)* | **P0** | `NightConfig_04.bgmClip` | **Màu sắc:** Áp lực cao nhất trước Rằm (đêm đấu trí với Thủ phạm Ông Ba Hào).<br>**Prompt:** `Tense dramatic Vietnamese dark folk thriller underscore, deep heartbeat-like muffled ceremonial drum, resonant dan bau and low bamboo flute, storm-approaching dread, high stakes deduction, seamless loop, 76 BPM, no vocals` |
| 5 | `BGM_04_NightFullMoon.ogg` | `2:30` *(Loop)* | **P0** | `NightConfig_05.bgmClip` | **Màu sắc:** Đêm Rằm bi ai, sâu lắng & linh thiêng (tiễn 4 Oán linh Bến Cũ và gặp lại bố mẹ An).<br>**Prompt:** `Emotional sacred Vietnamese Ghost Festival night music, soulful melancholic bamboo flute (sao truc) duet with weeping dan bau over ethereal warm ambient pad, sorrowful yet compassionate spiritual atmosphere, seamless loop, 64 BPM, no vocals` |
| 6 | `BGM_End01_DarkMist.ogg` | `1:20` *(Loop)* | **P0** | `Ending_01_DoKhongNguoi.endingBgm`<br>*(Dùng chung cho `Ending_02` nếu làm bản gọn)* | **Màu sắc:** Lạnh lẽo, trống rỗng (khớp `Endings.md`: nước sông trầm lạnh + hồi chuông nhỏ tắt lịm).<br>**Prompt:** `Eerie cold dark ambient Vietnamese ending theme, hollow bowed strings, single fading bronze bell toll into deep misty river drone and subtle cold wind texture, haunting quiet tragedy, no jumpscare, 56 BPM, no vocals` |
| 7 | `BGM_End02_CursedDrum.ogg` | `1:20` *(Loop)* | **P1** | `Ending_02_KeTheMang.endingBgm` | **Màu sắc:** Trống canh dồn nghẹt + đàn bầu uất hận của các oán linh Bến Cũ.<br>**Prompt:** `Dark tragic Vietnamese ritual ending music, urgent muffled night-watch wooden drum with anguished low dan bau glissando and rushing cold wind gust fading into silence, ominous karmic retribution, 78 BPM, no vocals` |
| 8 | `BGM_End03_Bittersweet.ogg` | `1:30` *(Loop)* | **P0** | `Ending_03_VongLapChuaTron.endingBgm`<br>`Ending_04_CongLyChuaDu.endingBgm` | **Màu sắc:** Bình minh man mác, còn dang dở lời hẹn năm sau; sáo trúc trầm xen đàn bầu kiên định.<br>**Prompt:** `Bittersweet Vietnamese morning folk soundtrack, lonely gentle bamboo flute and restrained dan bau over soft minor chords, subtle distant morning river breeze, unresolved nostalgia and quiet resolve, 64 BPM, no vocals` |
| 9 | `BGM_End05_PeacefulFerry.ogg` | `2:00` *(Loop)* | **P0** | `Ending_05_ChuyenDoBinhYen.endingBgm` | **Màu sắc:** **Nhạc kết True Ending** — mở đầu bằng tiếng chuông gió thanh thoát, nở rộ giai điệu sáo trúc & đàn tranh/đàn bầu ấm áp trong nắng sớm.<br>**Prompt:** `Cathartic warm Vietnamese sunrise folk ending theme, opening with crystal-clear wind chimes into a serene uplifting melody on bamboo flute, warm dan tranh zither and gentle dan bau, subtle calm river water and distant morning birdsong, peaceful reunion and farewell, major key warmth, 68 BPM, no vocals` |

---

## 3. DANH SÁCH AMBIENCE — MÔI TRƯỜNG (`UnityProject/Assets/_Game/Audio/Ambience/`)

> **Tổng cộng:** **4 track seamless loop** gắn trực tiếp vào `NightConfig_01..05.ambienceClip`.

| # | Tên file chuẩn (`Audio/Ambience/`) | Độ dài | Ưu tiên | Gắn vào `NightConfigSO` | Mô tả lớp âm thanh & Từ khóa tạo Foley/AI |
| :-: | :--- | :---: | :-: | :--- | :--- |
| 1 | `AMB_01_LightRainNight.ogg` | `1:00` | **P0** | `NightConfig_01` *(11/7 — `rainIntensity = 0.25`)* | Mưa bụi rơi nhẹ trên mái ngói hiên gỗ, tiếng dế/côn trùng đêm quê thưa thớt, tiếng nước sông vỗ bờ rất khẽ từ xa.<br>**Keywords:** `gentle night drizzle on wooden porch roof, distant rural crickets, soft calm river lapping, seamless loop` |
| 2 | `AMB_02_HeavyRainRiver.ogg` | `1:00` | **P0** | `NightConfig_02` *(12/7 — `0.45`)*<br>`NightConfig_03` *(13/7 — `0.60`)* | Mưa rả rích nặng hạt hơn, giọt nước nhỏ xuống bậc gỗ, gió lạnh lùa khe cửa và sóng sông vỗ cọc bến rõ nét.<br>**Keywords:** `steady night rain on old wood and mud, damp wind through wooden shutters, river water sloshing against wooden pier, seamless loop` |
| 3 | `AMB_03_StormApRam.ogg` | `1:00` | **P0** | `NightConfig_04` *(14/7 — `0.78`)* | Mưa giông đêm áp Rằm, gió sông rít qua khe cửa gỗ kẽo kẹt nhẹ, tiếng sấm trầm ì ầm từ phía xa (không có tiếng sét nổ giật mình).<br>**Keywords:** `heavy rainstorm wind howling softly against old wooden window, distant low rolling thunder rumble, churning river waves, seamless loop` |
| 4 | `AMB_04_FullMoonMist.ogg` | `1:00` | **P0** | `NightConfig_05` *(15/7 — `0.35`, mưa đã ngớt theo kịch bản Đêm 5)* | **Không còn tiếng mưa rào** — chỉ còn gió sương đêm Rằm lướt nhẹ, giọt sương đọng nhỏ thưa thớt và tiếng sóng sông Bến Cũ vỗ nhịp đều đặn sâu thẳm.<br>**Keywords:** `post-rain misty midnight river ambience, gentle water lapping old stone pier steps, soft hollow night breeze, eerie calm, seamless loop` |

---

## 4. DANH SÁCH SFX — HIỆU ỨNG ÂM THANH (`UnityProject/Assets/_Game/Audio/SFX/`)

### 4.1. Nhóm P0 — 7 Khóa SFX ĐÃ GỌI SẴN TRONG CODE C# *(Bắt buộc khớp 100% chuỗi `key`)*

> Chỉ cần đặt 7 file `.wav` dưới đây vào `Assets/_Game/Audio/SFX/` và khai báo đúng cột **`Key trong AudioManager.sfxLibrary`** là toàn bộ game hiện tại phát âm thanh ngay lập tức mà **không cần sửa code**.

| # | Key trong `AudioManager` | Tên file chuẩn (`Audio/SFX/`) | Độ dài | Vị trí gọi thực tế trong Code C# | Mô tả âm thanh & Prompt Foley/AI |
| :-: | :--- | :--- | :---: | :--- | :--- |
| 1 | `wood_knock` | `SFX_01_WoodKnock.wav` | `0.6s` | `EncounterController.cs:82` *(Mỗi khi khách mới bước tới ô cửa)* | 2 nhịp gõ tay/khớp gỗ trầm ấm lên khung cửa tiệm cũ (không chói, không vang phòng lớn).<br>**Prompt:** `Two gentle hollow knocks on an aged damp wooden shop shutter, close dry foley` |
| 2 | `ui_click` | `SFX_02_UiClick.wav` | `0.08s` | 12 script UI (`DialogueUI`, `DecisionPanelUI`, `HUDController`, `MainMenuController`, `TalismanTrayUI`...) | Tiếng chạm/gõ mộc mạc như thẻ tre chạm mặt gỗ hoặc móng tay gõ nhẹ giấy bìa — cực êm vì phát tần suất rất cao.<br>**Prompt:** `Soft tactile wooden bamboo token tap UI click, short warm muted transient, non-fatiguing` |
| 3 | `page_flip` | `SFX_03_PageFlip.wav` | `0.35s` | `LedgerUI.cs:58, 65, 135` *(Mở Sổ Hóa Vàng, đổi Tab, chọn mục ghi chép)* | Tiếng lật trang giấy dó thủ công dày và hơi sờn khô.<br>**Prompt:** `Single crisp turn of thick handmade antique paper book page, dry tactile foley` |
| 4 | `talisman_use` | `SFX_04_TalismanUse.wav` | `0.55s` | `TalismanController.cs:200, 208, 219` *(Dùng `KinhChieu`, `SoiBong` và dán `HoThan`)* | Tiếng vuốt lá bùa giấy nhanh kết hợp âm chuông đồng/kính soi ngân nhẹ huyền bí.<br>**Prompt:** `Quick paper talisman flick layered with a subtle mystical low bronze mirror resonance shimmer` |
| 5 | `talisman_burn` | `SFX_05_TalismanBurn.wav` | `0.85s` | `GameManager.cs:198` (`HoThan` tự cháy), `TalismanController.cs:228, 283` (`EpKhai`, `TinhQuan`), `InterNightShopUI.cs:375` | Tiếng lửa bén giấy dó bùng xèo ấm gọn rồi tàn thành tro nhanh (không kéo dài quá 1s).<br>**Prompt:** `Dry paper talisman igniting with a brief warm whoosh and crisp ember crackle fading quickly` |
| 6 | `rice_scatter` | `SFX_06_RiceScatter.wav` | `0.65s` | `TalismanController.cs:238` *(Rắc `Bùa Tro Gạo` ngang quầy từ Đêm 2)* | Tiếng vung nắm hạt gạo sống trộn tro khô rơi lạo xạo rải đều trên mặt bàn gỗ.<br>**Prompt:** `Handful of raw rice grains and dry ash scattered across a dark wooden table surface, crisp foley` |
| 7 | `liberate_chime` | `SFX_07_LiberateChime.wav` | `1.80s` | `EncounterController.cs:296` *(Mời thành công 1 trong 4 Oán linh Bến Cũ lên Đò Siêu Thoát ở Đêm 5)* | Tiếng khánh đồng / chuông gió chùa cổ ngân trong trẻo, ấm áp, lan tỏa cảm giác nhẹ lòng.<br>**Prompt:** `Serene Vietnamese bronze temple bell chime and delicate wind chime harmonic shimmer, warm peaceful decay` |

---

### 4.2. Nhóm P1 — 9 Khóa SFX Mở Rộng Cho Bước 8 & `DialogueLineData.sfxCueName`

> Dùng để gắn thêm vào `EncounterController` / `DecisionPanelUI` / `NightFlowController` ở Bước 8, hoặc điền thẳng tên `key` vào trường **`sfxCueName`** của các dòng thoại cao trào (`DialogueUI.cs:116` đã hỗ trợ tự động phát `line.sfxCueName`!).

| # | Key đăng ký `AudioManager` | Tên file chuẩn (`Audio/SFX/`) | Độ dài | Điểm kích hoạt / Dòng thoại (`sfxCueName`) đề xuất | Mô tả âm thanh & Prompt Foley/AI |
| :-: | :--- | :--- | :---: | :--- | :--- |
| 8 | `offer_serve` | `SFX_08_OfferServe.wav` | `0.50s` | Khi bấm xác nhận **Giao Món Lễ** vàng mã đúng cho khách | Tiếng gói giấy vàng mã sột soạt đặt gọn lên mặt bàn gỗ.<br>**Prompt:** `Bundle of folded joss paper offerings gently placed onto wooden shop counter, soft paper rustle` |
| 9 | `exorcise_banish` | `SFX_09_ExorciseBanish.wav` | `1.10s` | Khi chọn **Trấn Yểm Ác Linh** (`DecisionAction.Exorcise`) thành công | Tiếng vỗ ấn gỗ dứt khoát + luồng lửa bùa bùng quét tan khí lạnh.<br>**Prompt:** `Sharp wooden ritual seal slam followed by a fiery spiritual burst banishing dark mist` |
| 10 | `duongkhi_loss` | `SFX_10_DuongKhiLoss.wav` | `0.95s` | Khi bị trừ `-1 Dương Khí` (`GameManager.ModifyDuongKhi(-1)`) | Tiếng ngọn nến bị gió lạnh thổi phụt tắt kèm âm trầm rùng mình.<br>**Prompt:** `Candle flame abruptly blown out by an icy gust of wind with a subtle low eerie chill thud` |
| 11 | `lamp_flare` | `SFX_11_LampFlare.wav` | `0.60s` | Tách riêng cho `Bùa Soi Bóng` (nếu muốn khác `talisman_use`) | Tiếng bấc đèn dầu bùng lửa nhẹ trong chụp thủy tinh.<br>**Prompt:** `Kerosene oil lamp flame flaring up softly inside glass chimney, warm subtle whoosh` |
| 12 | `clue_unlock` | `SFX_12_ClueUnlock.wav` | `0.55s` | Khi mở khóa mục mới trong **Sổ Hóa Vàng** (`StoryFlagManager.UnlockLedgerEntry`) | Tiếng bút lông chấm mực quẹt 2 nét ngắn lên giấy dó.<br>**Prompt:** `Two quick soft ink brush calligraphy strokes writing on textured handmade paper` |
| 13 | `shop_craft` | `SFX_13_ShopCraft.wav` | `0.50s` | Khi bấm nút `"Chế tạo (XX HH)"` ở màn Chế tạo bùa giữa hai đêm (`InterNightShopUI`) | Tiếng gập giấy bùa + tiếng đóng dấu ấn triện gỗ chắc gọn.<br>**Prompt:** `Crisp paper fold followed by a solid traditional wooden ink stamp press` |
| 14 | `boat_craft` | `SFX_14_BoatCraft.wav` | `1.40s` | Đầu Đêm 5 khi cải biến thành **Chiếc Đò Siêu Thoát** (`craftedBoatIntroDialogues`) | Tiếng nan tre & giấy dó gấp khẽ nối tiếp một nốt chuông ấm mở sáng.<br>**Prompt:** `Delicate paper folding and bamboo creak resolving into a gentle warm golden chime glow` |
| 15 | `evidence_drop` | `SFX_15_EvidenceDrop.wav` | `0.75s` | Gắn `sfxCueName` cho dòng **`n4_c10_ep_04`** (Ông Ba Hào làm bung bọc vải rơi dao bấm gỉ & dây chuyền bạc) | Tiếng dao kim loại nhỏ và dây chuyền bạc rơi cạch xuống mặt bàn gỗ.<br>**Prompt:** `Small rusty metal pocketknife and delicate silver chain dropping onto a wooden counter` |
| 16 | `scapegoat_curse` | `SFX_16_ScapegoatCurse.wav` | `1.30s` | Khi chọn **Đồng ý làm lễ** Đêm 4 (`n4_c10_scape_03`) hoặc Slide 1 Bad Ending 2 | Âm trầm u ám nghẹt thở như dây thừng ướt siết chặt kèm tiếng gió đáy sông.<br>**Prompt:** `Ominous deep dark ritual drone impact with wet rope tightening sound and cold ghostly whisper` |

---

## 5. CHECKLIST TÍCH HỢP NHANH TRONG UNITY EDITOR (BƯỚC 8 — 10 PHÚT)

1. **Kéo thả file vào đúng 3 thư mục:**
   - `BGM_00..BGM_End05` (`.ogg`) → `UnityProject/Assets/_Game/Audio/BGM/`
   - `AMB_01..AMB_04` (`.ogg`) → `UnityProject/Assets/_Game/Audio/Ambience/`
   - `SFX_01..SFX_16` (`.wav`) → `UnityProject/Assets/_Game/Audio/SFX/`
2. **Gắn vào 5 `NightConfigSO` (`Assets/_Game/ScriptableObjects/Nights/`):**
   - `NightConfig_01`: `BGM_01_NightCalm` + `AMB_01_LightRainNight`
   - `NightConfig_02`: `BGM_01_NightCalm` + `AMB_02_HeavyRainRiver`
   - `NightConfig_03`: `BGM_02_NightTense` + `AMB_02_HeavyRainRiver`
   - `NightConfig_04`: `BGM_03_NightApRam` + `AMB_03_StormApRam`
   - `NightConfig_05`: `BGM_04_NightFullMoon` + `AMB_04_FullMoonMist`
3. **Gắn vào 5 `EndingDataSO` (`Assets/_Game/ScriptableObjects/Endings/`):**
   - `Ending_01_DoKhongNguoi`: `BGM_End01_DarkMist`
   - `Ending_02_KeTheMang`: `BGM_End02_CursedDrum` *(hoặc dùng chung `BGM_End01_DarkMist`)*
   - `Ending_03_VongLapChuaTron`: `BGM_End03_Bittersweet`
   - `Ending_04_CongLyChuaDu`: `BGM_End03_Bittersweet`
   - `Ending_05_ChuyenDoBinhYen`: `BGM_End05_PeacefulFerry`
4. **Đăng ký `AudioManager.sfxLibrary` (trên Prefab/Object `AudioManager` trong `MainMenuScene` & `GameplayScene`):**
   - Khai báo trước tiên đủ **7 cặp `key -> clip` Nhóm P0** (`wood_knock`, `ui_click`, `page_flip`, `talisman_use`, `talisman_burn`, `rice_scatter`, `liberate_chime`), sau đó thêm các key Nhóm P1.
   - *(Lưu ý: `Step4StoryImportTool.cs` đã bảo toàn trường `endingBgm` của 5 `EndingDataSO`, nên chạy lại menu 4 sau này sẽ không làm mất nhạc Ending đã gán).*
