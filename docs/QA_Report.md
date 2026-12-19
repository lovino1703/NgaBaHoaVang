# BÁO CÁO KIỂM THỬ & CÂN BẰNG (QA & BALANCE REPORT) — NGÃ BA HÓA VÀNG

> **Vai trò:** QA Lead & Balance Tester  
> **Phạm vi rà soát (Read-Only):** `RULES.md`, `docs/GDD.md`, `docs/story/` (`Night1..5_Customers.md`, `Endings.md`), `docs/handoff/` (`coder.md`, `writer.md`), toàn bộ mã nguồn C# trong `UnityProject/Assets/_Game/Scripts/` và các `ScriptableObject` đã nạp.

---

## 1. Bug & Lỗi Logic C# Tiềm Ẩn

### 1.1. Save/Load JSON & Checkpoint từng đêm (`SaveSystem.cs`, `GameManager.cs`, `NightFlowController.cs`)
- **[High] Ghi đè mất Checkpoint nhánh tốt khi dùng Chọn Đêm / Chơi Mới (`SaveSystem.cs:80-95`, `GameManager.cs:98-101`):** `RunSave.json` chỉ giữ 1 snapshot duy nhất cho mỗi `nightNumber` (1–5). Nếu người chơi đã có Checkpoint Đêm 5 nhánh tốt (`HasEvidence = true`), sau đó dùng **Chọn Đêm → Đêm 4** chọn làm Lễ Thế Mạng để mở Bad Ending 2 và bước sang Đêm 5, `SaveCurrentNightCheckpoint()` sẽ ghi đè mất Checkpoint Đêm 5 nhánh tốt (buộc phải chơi lại cả Đêm 4 nếu muốn săn tiếp True Ending). Tương tự, bấm `Tiếp Tục` rồi bấm **Chọn Đêm** cũng ghi đè lượt đang dở không có hộp thoại xác nhận.
- **[Medium] Lưu Checkpoint đầu đêm quá sớm & ghi đĩa trùng 2 lần (`NightFlowController.cs:120-157, 276-277`, `GameManager.cs:280`):** Khi sang đêm mới, `AdvanceToNextNight()` gọi `SaveCurrentNightCheckpoint()` lần 1, ngay sau đó `StartNight()` lại gọi `SaveCurrentNightCheckpoint()` lần 2 ở dòng 120 — **trước** khi mở `autoUnlockLedgerEntries` (`Ledger_06`, `Ledger_13`) và **trước** khi bật `SetHasCraftedOffering(true)` ở đầu Đêm 5. Cần dời lệnh lưu xuống sau dòng 157 và bỏ lần gọi trùng trong `AdvanceToNextNight()`.
- **[Medium] Mất tiến trình giữa đêm & kẽ hở roll lại Shop (`HUDController.cs:168-175`, `InterNightShopUI.cs:150`):** Không có cảnh báo khi bấm nút `Menu` giữa đêm (mất toàn bộ khách đã xử lý trong đêm hoặc lượt chế tạo bùa vừa mua). Ngược lại, người chơi có thể lợi dụng thoát ra Menu rồi bấm `Tiếp Tục` ở màn `InterNightShopUI` để roll lại số lượt chế tạo bùa ngẫu nhiên (`Random.Range`).
- **[Medium] Nguy cơ `ArgumentNullException` và ghi đĩa đồng bộ liên tục ở `MetaSave.json` (`SaveSystem.cs:137, 169-181`):**
  - Dòng 137 `new HashSet<string>(_cachedMeta.seenDialogueIds)` nằm ngoài `try/catch` và không kiểm tra `null`; nếu JSON hỏng trường này (`null`), hộp thoại sẽ văng lỗi dừng game.
  - `MarkDialogueSeen()` gọi `File.WriteAllText` đồng bộ sau **mỗi dòng thoại mới** (~350–450 lần ghi/lượt chơi), dễ gây khựng khung hình (frame hitch) trên máy ổ đĩa chậm. Nên gom ghi file khi kết thúc 1 lượt hội thoại (`FinishAllDialogues`) hoặc khi chuyển đêm/scene.
- **[Low] Cấu hình thừa & suy giảm âm lượng SFX bậc hai (`MetaSaveData.cs:22`, `AudioManager.cs:108, 205`):** Biến `MetaSaveData.isFullscreen` chưa được áp dụng vào `Screen.fullScreen`. Trong `AudioManager`, `sfxSource.volume` đã gán `_sfxVolume`, nhưng `PlayOneShot` lại nhân thêm `_sfxVolume` lần nữa khiến âm lượng SFX thực tế bị giảm thành `_sfxVolume²` (`0.85² = 0.72`).

### 1.2. Chọn Đêm (`NightSelectUI.cs`, `MainMenuController.cs`)
- **[Low] Kỳ vọng UX khi mở khóa Chọn Đêm sớm bằng Bad Ending 1 (`SaveSystem.cs:186-209`, `NightSelectUI.cs:85-103`):** Nếu người chơi hết Dương Khí ngay ở Đêm 1 hoặc Đêm 2 (`DoKhongNguoi`), menu chính mở khóa nút **Chọn Đêm**, nhưng vào trong thì Đêm 3–5 vẫn khóa (`Chưa Mở`) vì chưa có Checkpoint đầu đêm. Logic chống nhảy cóc này đúng, nhưng `statusHintText` ở Menu nên ghi rõ *"Quay lại chơi từ đầu các đêm bạn đã từng đặt chân tới"* để khớp GDD Mục 4.5.

### 1.3. Tua nhanh thoại đã đọc (`DialogueUI.cs`, `EndingSceneController.cs`)
- **[High] Xung đột phím `Space` / `Enter` kích hoạt kép làm nuốt dòng thoại (`DialogueUI.cs:56-64`, `EndingSceneController.cs:60-66`):** Khi người chơi vừa click chuột vào hộp thoại (`advanceButton`), `skipSeenButton`, hoặc nút `ReturnMenuBtn` ở `EndingScene`, Unity `EventSystem` vẫn giữ focus trên nút đó. Nhấn `Space` hoặc `Enter` sẽ đồng thời kích hoạt:
  1. Sự kiện `Submit` mặc định của `StandaloneInputModule` lên nút đang focus; **VÀ**
  2. Lệnh `Input.GetKeyDown(KeyCode.Space / Return)` trong `Update()`.
  - **Hậu quả:** `OnAdvanceClicked()` bị gọi **2 lần trong cùng 1 frame** (lần 1 hiện hết chữ dòng đang gõ, lần 2 nhảy thẳng sang dòng kế tiếp làm người chơi bị lướt mất thoại chưa kịp đọc; hoặc ở `EndingScene` nếu focus đang nằm trên `Về Menu Chính` thì nhấn `Space` sẽ thoát thẳng ra Menu). *Cách xử lý:* Đặt `Navigation = None` trên các nút UI hoặc gọi `EventSystem.current.SetSelectedGameObject(null)` sau khi click.
- **[Low] Chưa có Tua nhanh cho `EndingSceneController`:** Khi xem lại hoặc mở các kết thúc có slide trùng nhịp, `EndingScene` chưa hỗ trợ nút bỏ qua nhanh về Menu/cuối slide ngoài nút `Về Menu Chính` góc trên.

### 1.4. Nút Xem lại thoại & Popup chi tiết (`CustomerStageUI.cs`, `Step2PrototypeSetupTool.cs`)
- **[High] Các lớp UI con đè Raycast chặn nút bấm xem lại thoại trên chân dung khách (`Step2PrototypeSetupTool.cs:706-742`, `HUDController.cs:142-157`):**
  - `CustomerPortrait` (chứa `Button`) nằm dưới `ReviewDialogueHint` (`[Nhấn vào khách để xem lại lời thoại]`), `StatusBadge` (`ĐÃ VẠCH TRẦN`) và `NamePlate`. Tất cả `Image` và `TMP_Text` của các bảng đè lên này đều để mặc định `raycastTarget = true`. Nếu người chơi bấm trực tiếp vào chính dòng chữ gợi ý **`[Nhấn vào khách để xem lại lời thoại]`** (hoặc vùng bảng trạng thái/banner `Soi Bóng`/thanh `Toast`), cú click bị chặn hoàn toàn không mở được popup!
- **[High] Tràn chữ (Text Overflow) không cuộn được trong `InspectPopup` và `LedgerUI` (`Step2PrototypeSetupTool.cs:786-799, 1185`, `CustomerStageUI.cs:166-189`):**
  - `InspectPopup` dùng khung cố định không có `ScrollRect` / `RectMask2D`. Với các khách có hội thoại dài — đặc biệt **Ông Ba Hào (`n4_10`)** sau khi dùng `Ép Khai` (3 câu Intro + 4 đoạn thú tội dài = 7–8 đoạn văn cách nhau `\n\n`), văn bản xem lại thoại tràn thẳng ra ngoài khung gỗ đè xuống bàn và hộp thoại dưới mà không cuộn đọc được. (Trang phải `LedgerUI` cũng chưa có `ScrollRect` cho các mục dài như `Ledger_10`, `Ledger_12`).
- **[Medium] Lộ miễn phí manh mối `Kính Chiếu` trên vật phẩm quầy khi chưa dùng `Kính Chiếu` (`CustomerStageUI.cs:191-193, 338-341`):**
  - Biến `_isRevealed` được bật thành `true` cả khi dùng `Ép Khai` hoặc `Tro Gạo` (`SetRevealedVisuals(true, ...)`). Khi đó, chỉ cần người chơi click vào vật phẩm trên bàn (`OnCounterItemClicked`), popup tự nối thêm dòng `<color=#B83227>[Đã soi rõ] {hiddenClues[0].clueDescription}</color>` dù người chơi **chưa hề dùng `Kính Chiếu`** và kể cả khi manh mối đó có `isOnCounterItem == false` (nằm trong túi áo/cổ tay khách).

---

## 2. Kiểm Tra Ma Trận Điều Kiện 5 Ending

Đối chiếu trực tiếp `StoryFlagManager.EvaluateEnding()` (`StoryFlagManager.cs:128-161`), `GameManager.ModifyDuongKhi()` (`GameManager.cs:190-217`), `EncounterController.cs` với `docs/GDD.md` (Mục 3) và `docs/story/Endings.md`:

| Thứ tự ưu tiên trong Code | `EndingType` | Điều kiện thực tế trong C# | Khớp GDD & `Endings.md` | Khả năng kích hoạt |
| :-: | :--- | :--- | :---: | :---: |
| **1** | `DoKhongNguoi` *(Bad 1)* | `duongKhi <= 0` (kích hoạt tức thời ngay giữa lượt khách tại bất kỳ Đêm 1–5) | **Khớp 100%** | **Có** |
| **2** | `KeTheMang` *(Bad 2)* | `duongKhi > 0` hết Đêm 5 `&& didScapegoatRitual == true` | **Khớp 100%** | **Có** |
| **3** | `ChuyenDoBinhYen` *(True)* | `duongKhi > 0` hết Đêm 5 `&& !didScapegoatRitual && hasEvidence && hasCraftedOffering && liberatedCount >= 4` | **Khớp bảng GDD** *(xem lưu ý `HasDiaryPage` bên dưới)* | **Có** |
| **4** | `CongLyChuaDu` *(Normal 2)* | `duongKhi > 0` hết Đêm 5 `&& !didScapegoatRitual && hasEvidence && hasCraftedOffering && liberatedCount < 4` | **Khớp 100%** | **Có** |
| **5** | `VongLapChuaTron` *(Normal 1)* | Fallback khi sống hết Đêm 5, `!didScapegoatRitual` và không có `hasEvidence / hasCraftedOffering` | **Khớp 100%** | **Có** |

### Kết luận kiểm tra ma trận:
1. **Không có nhánh chết hoặc ghi đè sai thứ tự:** Cả 5 kết thúc đều kích hoạt được. Hai cờ `didScapegoatRitual` và `hasEvidence` loại trừ lẫn nhau tuyệt đối ở `n4_10` (dùng `EpKhai` lập tức ẩn nút làm lễ & đóng bảng chọn đò; ngược lại chọn làm lễ kết thúc luôn lượt khách). Nếu đã làm lễ thế mạng Đêm 4 nhưng để `DuongKhi <= 0` giữa Đêm 5 thì game dừng ngay sang `DoKhongNguoi`, hoàn toàn khớp điều kiện `DuongKhi > 0 khi hết Đêm 5` của `KeTheMang`.
2. **[Medium] Lỗ hổng logic cốt truyện với cờ `HasDiaryPage` (`StoryFlagManager.cs:120-123`, `NightConfig_05.asset`):**
   - `CanCraftLiberationBoat()` chỉ kiểm tra `hasEvidence && !didScapegoatRitual`, hoàn toàn **bỏ qua `hasDiaryPage`**.
   - Nếu người chơi **bỏ lỡ Trang Nhật Ký ở Đêm 3** (`hasDiaryPage == false`), nhưng vẫn dùng `Ép Khai` lên Ông Ba Hào ở Đêm 4 (`hasEvidence == true`), sang đầu Đêm 5 game vẫn chế tạo được `Chiếc Đò Siêu Thoát`, vẫn cho phép đạt **True Ending**, và phát đoạn dẫn `craftedBoatIntroDialogues`: *"Sau khi xâu chuỗi hết mọi mảnh ghép — **trang nhật ký ông nội**..."* dù người chơi chưa từng nhặt được trang nhật ký này!
   - *Đề xuất:* Hoặc bắt buộc `hasDiaryPage && hasEvidence` cho `CanCraftLiberationBoat()` (hoặc riêng cho True Ending), hoặc tách câu dẫn đầu Đêm 5 khi `!hasDiaryPage` để không tự mâu thuẫn lời kể.
3. **[Low] Chưa đồng bộ số mặc định `totalFerrySpirits` (`RunSaveData.cs:39`, `GameManager.cs:352-361`):** Trong `StoryFlagManager` mặc định là `4`, nhưng `StoryFlagSnapshot` và hàm fallback `CountNight5FerrySpirits()` vẫn để giá trị dự phòng là `3`. Dù runtime hiện được `NightConfig_05` ghi đè thành `4`, vẫn nên đồng bộ hết về `4`.

---

## 3. Kiểm Tra Nguy Cơ Soft-Lock & Thiếu Manh Mối

### 3.1. Đêm 3 — Khách Đặc Biệt `n3_08` ("Ông Nội": Trang Nhật Ký + Bùa Hộ Thân)
- **[High] Bẫy UX với `Bùa Kính Chiếu` khiến người chơi mất oan Trang Nhật Ký & khóa vĩnh viễn `Bùa Hộ Thân` (`EncounterController.cs:152-178, 393-404`):**
  - Khi dùng `Kính Chiếu` lên `n3_08`, chân dung "Ông Nội" **đổi ngay sang hình quái vật (`revealedSprite`)**, hiện nhãn `"ĐÃ SOI KÍNH CHIẾU"` và popup báo thấy rõ *Trang giấy mực đỏ & Bùa Hộ Thân* trong áo. Tuy nhiên `NotifyKinhChieuUsed()` **không đặt `IsExposed = true`** cho `n3_08` (chỉ đặt cho `isNight5FerrySpirit`).
  - Người chơi rất dễ tin rằng mình đã vạch trần xong nên bấm `Trấn yểm` / `Từ chối` ngay → mất cả Trang Nhật Ký lẫn phần thưởng `+1 HoThan`, đồng thời **khóa luôn tính năng chế tạo `Bùa Hộ Thân` ở cả Đêm 4 và Đêm 5**.
- **[Medium] Không có bảo hiểm RNG bùa trước Đêm 3 (`InterNightShopUI.cs:308-325`):** Cuối Đêm 2, cả `EpKhai` và `TroGao` đều quay `Random.Range(0, 4)`. Có `6.25%` (`1/16`) khả năng cả hai cùng roll ra `0` lượt chế tạo; nếu người chơi đã hết bùa từ Đêm 2 (hoặc dùng hết trước khách #8), họ không thể lấy Trang Nhật Ký dù còn đầy `Kính Chiếu`/`Soi Bóng`.

### 3.2. Đêm 4 — Thủ phạm `n4_10` (Ông Ba Hào)
- **[Medium] Kẽ hở trong bảo hiểm RNG `Bùa Ép Khai` trước Đêm 4 (`InterNightShopUI.cs:316-322`):**
  - Bảo hiểm `Random.Range(1, 4)` chỉ kích hoạt khi tồn kho `EpKhai <= 0` lúc mở shop cuối Đêm 3. Nếu người chơi giữ được **1 lá `EpKhai`** vào shop và muốn mua thêm 1 lá dự phòng cho Đêm 4 (đêm có 10 khách kèm bẫy mồi nhử `n4_03` Ông Hai Phán), shop vẫn có **`25%` xác suất roll ra `0` lượt mua**. Chỉ cần dùng 1 lá duy nhất đó ở 9 khách đầu là mất nhánh vạch trần `n4_10` (vì `tacticalNote` của `EpKhai` đã ẩn gợi ý giữ bùa).
  - *Lưu ý thêm:* Khi dùng `Kính Chiếu` lên `n4_10`, popup đã đọc ra *Dao bấm khắc tên "Hào", mặt dây chuyền mẹ & giấy Lễ Thế Mạng*, nhưng `IsExposed` vẫn bằng `false`. Nên thêm 1 câu gợi ý ngắn ở cuối `clueDescription` của `n4_10` (*"Hắn vẫn giữ chặt bọc vải — phải ép hắn hoảng loạn thú tội mới thu lại được vật chứng"*) để người chơi còn `EpKhai` không bấm nhầm `Từ chối` sớm. *(Không gây kẹt game cứng vì `Từ chối` khi `!IsExposed` vẫn đi về Normal Ending 1 an toàn).*

### 3.3. Đêm 5 — Siêu thoát đủ 4/4 Oán linh Bến Cũ (`n5_02`, `n5_05`, `n5_08`, `n5_10`)
- **[Critical] Xác suất `31.25%` thiếu bùa vạch trần ở Shop cuối Đêm 4 & nguy cơ ép chết sang Bad Ending 1 (`InterNightShopUI.cs:308-325`, `EncounterController.cs:133-138, 352-362`):**
  1. **Thiếu nguồn cung bùa do RNG:** Cả 4 Oán linh Đêm 5 đều có `requiresExposeToLiberate = true` (bắt buộc tốn ít nhất **4 lá** thuộc nhóm `KinhChieu` / `EpKhai` / `TroGao`; thực tế cần **5–6 lá** vì còn bẫy Ác linh giả khóc `n5_09` và `n5_07`). Tuy nhiên ở Shop cuối Đêm 4 (`_nextNightNumber == 5`), 3 loại bùa này đều roll `Random.Range(0, 4)` độc lập không bảo hiểm → có đúng **`20/64 = 31.25%` xác suất tổng số lượt chế tạo của cả 3 bùa cộng lại chỉ từ `0–3` lá**! Nếu người chơi vừa cạn sạch bùa sau Đêm 4 khốc liệt, họ **bị khóa cứng khỏi True Ending thuần túy do xui RNG** dù dư Hương Hỏa.
  2. **Phạt trừ Dương Khí vô lý khi cạn bùa dù đã có Đò Siêu Thoát:** Trong `EncounterController.cs:352-355`, biến miễn phạt `gentleDeparture` chỉ bật khi `!StoryFlagManager.Instance.HasCraftedOffering`. Hệ quả: nếu người chơi **đã có Đò Siêu Thoát** (`HasCraftedOffering == true`) nhưng hết sạch bùa vạch trần khi gặp Bố/Mẹ An (`n5_08`, `n5_10`), nút `Siêu thoát` bị ẩn, và **mọi nút còn lại (`Giao lễ`, `Từ chối`, `Trấn yểm`) đều trừ `-1 Dương Khí`**! Nếu lúc đó chỉ còn `1–2 Dương Khí`, người chơi bị **ép chết thẳng sang Bad Ending 1** thay vì được tiễn họ rời đi để về Normal Ending 2 (`Công Lý Chưa Đủ`).

---

## 4. Đánh Giá Cân Bằng Kinh Tế & Đề Xuất Chỉnh Số

### 4.1. Thống kê dòng Hương Hỏa & Dương Khí qua 5 Đêm
*(Khởi đầu Đêm 1: `4/4 Dương Khí`, `15 HH`, `2 Kính Chiếu + 2 Soi Bóng + 1 Ép Khai` = 5 lá trị giá `170 HH`)*

| Đêm | Cơ cấu 10 khách | HH Cơ bản (10/10) | Thưởng Trấn yểm (`+10`/Ác linh) | Bonus Không bùa tối đa | Thu nhập tối đa lý thuyết | Thu nhập thực tế (Khá: đúng 8–9/10, dùng 4–5 bùa) |
| :-: | :--- | :-: | :-: | :-: | :-: | :-: |
| **Đêm 1** | 5 Sống, 1 Quen, 2 Vong thiện, 2 Ác linh | `175` | `+20` | `+70` | `265` *(+15 vốn = 280)* | **~195 – 230 HH** |
| **Đêm 2** | 3 Sống, 2 Vong thiện, 1 Nói dối, 4 Ác linh | `230` | `+40` | `+95` | `365` | **~230 – 280 HH** |
| **Đêm 3** | 3 Sống, 1 Quen, 2 Vong thiện, 1 Nói dối, 3 Ác linh | `225` *(+1 Hộ Thân)* | `+30` | `+85` *(thực tế +75)* | `330` *(+1 Hộ Thân)* | **~220 – 270 HH** |
| **Đêm 4** | 3 Sống, 1 Quen, 1 Vong thiện, 2 Nói dối, 3 Ác linh | `255` *(vạch trần #10)* | `+30` | `+80` | `365` | **~230 – 285 HH** |
| **Đêm 5** | 2 Sống, 1 Quen, 1 Vong thiện, 2 Ác linh, 4 Oán linh | `285` | `+20` | `+40` | `345` *(chỉ tính điểm tổng kết)* | **~250 – 310 HH** *(không còn Shop)* |

### 4.2. Nhận xét cân bằng hiện tại
1. **Dương Khí (`4/4` cố định cho 50 lượt khách):** Quy mô kịch bản thực tế là **50 khách** (gấp đôi mức 20–30 khách dự kiến ban đầu trong GDD), nhưng trần máu vẫn `4/4` và nguồn hồi máu duy nhất (`TinhQuan`, `70 HH`) lại bị khóa bởi RNG `0–1` (`50%` không bán mỗi đêm). Người chơi mới lỡ sai 2 khách đầu game mà gặp 2 đêm liên tiếp roll `0 TinhQuan` (`25%` xác suất) sẽ cực kỳ dễ gãy gánh. Ngược lại, người chơi đã quen đọc gợi ý thoại hầu như giải chay được 7–8/10 khách, dẫn tới thừa `350–500 HH` cuối Đêm 4 nhưng lại bị chặn mua bởi RNG `"Hết lượt"`.
2. **Chênh lệch giá trị giữa 6 Lá Bùa:**
   - **`Soi Bóng` (30 HH) lép vế hoàn toàn so với `Kính Chiếu` (30 HH):** Cùng giá `30 HH`, nhưng `Soi Bóng` không phân biệt được `LivingNormal` với `GuiltyLiar` (cùng bóng `Normal`) và ở Đêm 5 không đặt được `IsExposed` cho `FerrySpirit` (cùng `DistortedOrNone` với Ác linh), trong khi `Kính Chiếu` làm được tất cả.
   - **`Ép Khai` (50 HH) quá rẻ so với `Tro Gạo` (40 HH):** Chỉ đắt hơn `10 HH` nhưng `Ép Khai` không bao giờ bị phạt rắc nhầm, bắt được cả `GuiltyLiar` (Ông Cả Lân, Chị Thơm, Ông Hai Phán, Ông Ba Hào), mở thêm `epKhaiBonusContent` và vạch trần được mọi đối tượng.
   - **Phạt `Tro Gạo` (`-10 HH`) quá nhẹ ở Đêm 3–4 và vô tác dụng ở Đêm 5:** Vì sau Đêm 5 không còn cửa hàng chế tạo bùa, phạt `-10 HH` ở Đêm 5 hoàn toàn không ảnh hưởng gì tới người chơi.

### 4.3. Bảng đề xuất chỉnh số & luật Shop (Giữ nguyên kiến trúc code)

| Hạng mục | Thông số hiện tại | Đề xuất chỉnh | Lý do cân bằng |
| :--- | :---: | :---: | :--- |
| **Bùa Soi Bóng** (`SoiBong`) | `30 HH` \| RNG `0–3` | **`20 HH`** \| Lượt **`1–2`** | Định vị đúng vai trò bùa sàng lọc nhanh giá rẻ đầu game, bù cho việc không bắt được `GuiltyLiar` & không mở `Liberate` Đêm 5. |
| **Bùa Kính Chiếu** (`KinhChieu`) | `30 HH` \| RNG `0–3` | **`35 HH`** \| Lượt **`1–3`** | Phản ánh đúng giá trị cao (soi thẳng bằng chứng + vạch trần trực tiếp Oán linh Đêm 5). |
| **Bùa Tro Gạo** (`TroGao`) | `40 HH` \| Phạt `-10 HH` \| RNG `0–3` | **`40 HH`** \| Phạt **`-15 HH`** \| Lượt **`1–2`** | Tăng sức nặng rủi ro khi rắc bừa ở Đêm 2–4; bỏ trường hợp roll `0` làm kẹt `n3_08` / Đêm 5. |
| **Bùa Ép Khai** (`EpKhai`) | `50 HH` \| RNG `0–3` *(Đ4: `1–3` nếu túi = 0)* | **`60 HH`** \| Lượt **`1–2`** *(Đ4 giữ `1–2` nếu túi `< 2`)* | Tách khoảng cách giá `20 HH` so với `Tro Gạo`; đảm bảo người chơi muốn tích dự phòng trước Đêm 4 luôn có tối thiểu 1 lượt mua. |
| **Bùa Tịnh Quán** (`TinhQuan`) | `70 HH` \| RNG `0–1` | **`65 HH`** \| **`1` lượt nếu `DuongKhi <= 2`** *(ngược lại `0–1`)* | Chống chết oan do xui RNG khi đang hấp hối, vẫn giữ giới hạn tối đa 1 điểm hồi mỗi đêm. |
| **Bùa Hộ Thân** (`HoThan`) | `80 HH` \| RNG `0–1` *(sau `n3_08`)* | **`80 HH`** \| **`1` lượt nếu chưa có sẵn** *(ngược lại `0–1`)* | Tưởng thưởng xứng đáng cho người đã vạch trần `n3_08`, tạo mục tiêu tiêu Hương Hỏa dư ở cuối Đêm 3–4. |
| **Tiễn Oán linh Đêm 5 (`gentleDeparture`)** | Chỉ miễn `-1 DK` khi `!HasCraftedOffering` | Miễn `-1 DK` khi chọn `Refuse` kể cả lúc `HasCraftedOffering && !IsExposed` | Tránh ép chết người chơi cạn bùa sang Bad Ending 1; cho phép họ về đúng Normal Ending 2 (*Công Lý Chưa Đủ*). |

---

## 5. Phương Án Xử Lý & Spec Giao Việc Đã Chốt Cho Coder

> **Trạng thái:** Đã được duyệt (Nhóm I toàn bộ; Nhóm II chốt `1A`, `2A`, `3A`, `4A`, `5A`; Đêm 5 chế tạo Đò chốt **Hướng A** + gộp ẩn chiếc đò đúng câu `n4_c10_scape_03` khi chọn Lễ Thế Mạng).  
> **Quy tắc bắt buộc:** Giữ nguyên cấu trúc `Assets/_Game/`, không hardcode thoại ngoài SO; sau khi sửa `Step2PrototypeSetupTool.cs` và `Step4StoryImportTool.cs` phải chạy lại menu `3.` → `5.` → **`4. Nap Kich Ban Dem 1-5 & 5 Ending`** để đồng bộ Scene và toàn bộ 50 `CustomerDataSO` + 6 `TalismanDataSO`.

### 5.1. Tầng Core (`Scripts/Core/`)
- **`SaveSystem.cs` & `RunSaveData.cs`:**
  - *An toàn JSON & gom ghi đĩa (`SaveSystem.cs:115-181`):* Trong `LoadMeta()`, kiểm tra & khởi tạo list rỗng nếu `_cachedMeta.seenDialogueIds == null` hoặc `_cachedMeta.unlockedEndings == null` trước khi tạo `HashSet`. Thêm cờ `_isMetaDirty`: `MarkDialogueSeen()` chỉ cập nhật trên RAM, bổ sung `FlushMetaIfDirty()` gọi khi kết thúc chuỗi hội thoại (`DialogueUI.FinishAllDialogues`) hoặc khi chuyển đêm/Scene.
  - *Bảo vệ Checkpoint nhánh tốt Đêm 5 (`SaveSystem.cs:80-95`):* Trong `SaveNightCheckpoint()`, nếu `checkpoint.nightNumber == 5 && checkpoint.storyFlags.didScapegoatRitual` và đã có Checkpoint Đêm 5 cũ mang `hasEvidence == true && !didScapegoatRitual`, **không ghi đè** lên Checkpoint Đêm 5 nhánh tốt đó (vẫn cập nhật `currentRun` cho `Continue`).
  - *Đồng bộ fallback & chống save-scum Shop (`RunSaveData.cs:31-67`):* Đổi mặc định `StoryFlagSnapshot.totalFerrySpirits = 3` → **`4`**. Thêm `int shopRollNight` và `List<TalismanCountEntry> rolledInterNightStock` vào `RunSaveData` để cố định số lượt Shop đã roll của đêm hiện tại.
- **`GameManager.cs`:**
  - Bỏ gọi `SaveCurrentNightCheckpoint()` trong `AdvanceToNextNight()` (`GameManager.cs:280`) để tránh ghi trùng với `NightFlowController.StartNight()`.
  - Đổi các fallback `3` → **`4`** trong `CountNight5FerrySpirits()` (`GameManager.cs:350-362`).
  - Áp dụng `Screen.fullScreen = SaveSystem.LoadMeta().isFullscreen` trong `Awake()` (trên bản Build).
- **`AudioManager.cs` (`AudioManager.cs:104-109`):**
  - Giữ `sfxSource.volume = 1f` trong `ApplyVolumes()` để tránh nhân bình phương `_sfxVolume²` khi gọi `PlayOneShot`.

### 5.2. Tầng Gameplay (`Scripts/Gameplay/`)
- **`NightFlowController.cs` (Thứ tự đầu Đêm 5 — Hướng A + Chốt 1A + Thứ tự Checkpoint):**
  1. Ở đầu `StartNight(nightNumber)`: mở `autoUnlockLedgerEntries` và đồng bộ `SetTotalFerrySpirits(ferrySpiritCount)` (với Đêm 5), **CHƯA** gọi `SetHasCraftedOffering(true)` trước hộp thoại mở đầu. Với Đêm 1–4 hoặc Đêm 5 mà `!CanCraftLiberationBoat()`, gọi `SaveCurrentNightCheckpoint()` tại đây (sau khi đã mở Sổ tự động).
  2. Trong `BuildNightIntroDialogues()`: kiểm tra `CanCraftLiberationBoat()` (thay vì `HasCraftedOffering`) để nối `craftedBoatIntroDialogues`. **Chốt 1A:** Nếu `!HasDiaryPage`, tạo bản sao dòng `n5_intro_crafted` đã loại bỏ cụm `"trang nhật ký ông nội, "` để không mâu thuẫn lời kể.
  3. Khi `dialogueUI.ShowDialogues(introLines, ...)` kết thúc ở Đêm 5:
     - Nếu `CanCraftLiberationBoat() && !HasCraftedOffering`: gọi `SetHasCraftedOffering(true)` (góc bàn bừng sáng vàng đổi sang **`Đò Siêu Thoát`**), phát SFX `liberate_chime`, gọi `SaveCurrentNightCheckpoint()`, rồi mở **Popup công bố** (tái dùng `customerStageUI.ShowInspectPopup(..., onClosed: StartNextCustomer)`):
       - Tiêu đề: `"CHẾ TẠO THÀNH CÔNG: CHIẾC ĐÒ SIÊU THOÁT"`
       - Nội dung: Tóm tắt An vừa gắn Đèn Hoa Đăng, Thẻ Đò và điểm mực son hoàn thành chiếc đò + nhắc luật Đêm 5 (*vạch trần Oán linh Bến Cũ bằng Kính Chiếu, Ép Khai hoặc Tro Gạo rồi chọn **Mời Lên Đò Siêu Thoát***).
       - Khi người chơi đóng Popup mới gọi `StartNextCustomer()` đón Khách #1 (`n5_01`).
- **`EncounterController.cs`:**
  - *Chốt 2A (`Kính Chiếu` trên `n3_08` & `n4_10` — dòng 152–178):* Không đổi `revealedSprite` / nhãn đỏ gây tưởng nhầm đã vạch trần; gọi `customerStageUI.MarkKinhChieuInspected()` và nối gợi ý màu vàng cuối popup:
    - `n3_08`: `"\n\n<color=#E8C56E>Gợi ý: Kẻ giả dạng vẫn khoác chặt áo ông nội — hãy dùng Bùa Ép Khai hoặc Bùa Tro Gạo phá lớp ngụy trang mới thu lại được vật trong áo!</color>"`
    - `n4_10`: `"\n\n<color=#E8C56E>Gợi ý: Hắn vẫn giữ khư khư bọc vải — hãy dùng Bùa Ép Khai ép hắn hoảng loạn thú tội mới thu giữ được vật chứng!</color>"`
  - *Ẩn chiếc đò đúng nhịp thoại Lễ Thế Mạng Đêm 4 (`n4_c10_scape_03`):* Khi chọn `AcceptScapegoatRitual`, vẫn đặt `SetDidScapegoatRitual(true)` nhưng trì hoãn việc ẩn hình chiếc đò trên góc bàn tới đúng câu `n4_c10_scape_03` trong `HandleDialogueLineShown` (hoặc cuối chuỗi thoại nếu người chơi Tua nhanh), sau đó giữ góc bàn trống suốt Đêm 5.
  - *Chốt 4A (`gentleDeparture` Đêm 5 — dòng 352–362):* Đổi điều kiện miễn `-1 Dương Khí` thành `CurrentCustomer.isNight5FerrySpirit && action == DecisionAction.Refuse && StoryFlagManager.Instance != null && (!StoryFlagManager.Instance.HasCraftedOffering || !IsExposed)`. Nếu đã có Đò và đã vạch trần (`IsExposed == true`, nút `Mời Lên Đò Siêu Thoát` đã hiện rõ) mà cố tình bấm `Từ chối` thì vẫn trừ `-1 Dương Khí`.

### 5.3. Tầng UI (`Scripts/UI/`)
- **`CustomerStageUI.cs`:**
  - Thêm cờ riêng `private bool _hasUsedKinhChieu;` (reset trong `ShowCustomer`, bật qua `MarkKinhChieuInspected()`); trong `OnCounterItemClicked()` chỉ nối dòng `[Đã soi rõ]` khi `_hasUsedKinhChieu == true`.
  - Bổ sung tham số tùy chọn `Action onClosed = null` cho `ShowInspectPopup(title, description, onClosed)` và reset `ScrollRect.verticalNormalizedPosition = 1f` mỗi lần mở.
  - Bổ sung tham số `bool boatTakenByCulprit = false` cho `UpdateFerryBoatDisplay(...)`: khi `true`, ẩn `ferryBoatImage`, tắt toàn bộ `liberatedSpiritLights` và đặt `ferryBoatStatusText.text = "Góc bàn trống (Đã giao Đò)"`; khi `false`, bật lại `ferryBoatImage` bình thường.
- **`DialogueUI.cs` & `EndingSceneController.cs`:**
  - Chống gọi kép `Space` / `Enter`: đặt `Navigation = None` cho các button và gọi `EventSystem.current?.SetSelectedGameObject(null)` trong `OnAdvanceClicked()`, `OnSkipSeenClicked()`, `OnNextOrFinishClicked()`.
  - Gọi `SaveSystem.FlushMetaIfDirty()` trong `DialogueUI.FinishAllDialogues()`.
- **`InterNightShopUI.cs` (Chốt 5A + chống save-scum Shop — dòng 308–325):**
  - `KinhChieu`: `Random.Range(1, 4)` (`1–3` lượt).
  - `SoiBong`, `TroGao`, `EpKhai`: `Random.Range(1, 3)` (`1–2` lượt mỗi đêm).
  - `TinhQuan`: trả về **`1`** nếu `GameManager.Instance.DuongKhi <= 2`, ngược lại `Random.Range(0, 2)`.
  - `HoThan`: trả về **`1`** nếu `HasDiaryPage && GetTalismanCount(HoThan) == 0 && !IsHoThanArmed`, ngược lại `Random.Range(0, 2)`.
  - Lưu/đọc tồn kho đã roll trong `RunSaveData` theo đêm để thoát ra Menu vào lại không roll mới.
- **`HUDController.cs`, `MainMenuController.cs`, `NightSelectUI.cs` & `LedgerUI.cs`:**
  - *Chốt 3A:* Thêm popup xác nhận khi bấm `Menu` giữa đêm (cảnh báo mất tiến trình chưa lưu của đêm hiện tại) và khi bấm `Chơi Mới` / `Chọn Đêm` lúc `SaveSystem.HasActiveRun() == true`.
  - Cập nhật `MainMenuController.statusHintText`: `"Đã mở khóa Chọn Đêm — Bạn có thể quay lại chơi từ đầu các đêm đã từng đặt chân tới."`.
  - Reset `ScrollRect.verticalNormalizedPosition = 1f` trong `LedgerUI.DisplayEntry()`.

### 5.4. Tầng Editor Tools (`Scripts/Editor/`)
- **`Step2PrototypeSetupTool.cs` & `Step5MenuAndEndingSetupTool.cs`:**
  - Tắt `raycastTarget = false` trên `NamePlate`, `ReviewDialogueHint`, `StatusBadge`, `ShadowNoteBanner`, `ToastPanel` và toàn bộ `TMP_Text` con của chúng; đặt `Navigation.Mode.None` cho các nút trong `DialogueUI` & `EndingScene`.
  - Gắn `ScrollRect` + `RectMask2D` + `ContentSizeFitter` cho nội dung chữ trong `InspectPopup` (`Step2PrototypeSetupTool.cs:786-799`) và `RightPage/DetailBody` của `LedgerUI` (`Step2PrototypeSetupTool.cs:1177-1188`).
  - Thêm 1 Panel Confirm Dialog tái sử dụng cho `GameplayScene` (nút `Menu`) và `MainMenuScene` (`Chơi Mới` / `Chọn Đêm`).
  - Cập nhật bảng giá 6 Lá Bùa (`CreateSixTalismans`) và `troGaoPenaltyHuongHoa = 15`: `SoiBong = 20`, `KinhChieu = 35`, `TroGao = 40`, `EpKhai = 60`, `TinhQuan = 65`, `HoThan = 80`.
- **`Step4StoryImportTool.cs`:**
  - Dòng 764: đổi `customer.troGaoPenaltyHuongHoa = 15;`.
  - `SyncTalismanBalance()` (`1229-1268`): cập nhật `SoiBong = 20`, `KinhChieu = 35`, `TroGao = 40`, `EpKhai = 60`, `TinhQuan = 65`, `HoThan = 80`.
  - **Trình tự chạy lại trong Unity Editor sau khi sửa:** `3. Cap nhat Buoc 3` → `5. Dung MainMenuScene & EndingScene` → **`4. Nap Kich Ban Dem 1-5 & 5 Ending`**.
