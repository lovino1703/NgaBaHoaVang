# ĐÊM 5 (15/7 ÂM LỊCH) – ĐÊM RẰM THÁNG BẢY

> **Tài liệu Kịch bản & Giải đố Chuẩn hóa (Narrative & Puzzle Design)**  
> **Dự án:** Ngã Ba Hóa Vàng  
> **Bám sát:** `docs/GDD.md`, `RULES.md`, `docs/handoff/coder.md`, `docs/handoff/writer.md`  
> **Trạng thái:** Bản nháp chờ duyệt (đã chuẩn hóa 100% tương thích `Step4StoryImportTool.cs` và cơ chế `isNight5FerrySpirit` / `requiresExposeToLiberate`)

---

## 1. TỔNG QUAN ĐÊM 5

### 1.1. Thông số NightConfig (`NightConfig_05.asset`)
- **Đêm số:** `5` — **Ngày âm:** `15/7 Âm lịch` — **Tiêu đề:** `Đêm Rằm Tháng Bảy`
- **Mục tiêu đêm (`nightObjectiveHint`):** Đêm cuối cùng của mùa tháng Bảy. Trụ vững Dương Khí, phân biệt rõ **Oán linh Bến Cũ (`FerrySpirit` — 4/10 khách, gồm cả bố mẹ ruột của An)** với **Ác linh sông nước (`EvilSpirit`)** và **Vong thiện qua đường (`BenevolentSpirit`)**. Vạch trần từng Oán linh Bến Cũ và mời họ bước lên **Chiếc Đò Siêu Thoát** (nếu đã chế tạo được từ công thức Đêm 4).
- **Không khí / Thời tiết:** Mưa đã ngớt thành màn sương Rằm xanh rêu dày đặc phủ trắng mặt sông (`rainIntensity = 0.35`), trăng Rằm mờ ảo sau mây, tiếng nước vỗ bến rõ hơn mọi đêm; góc bàn đặt trang trọng **Chiếc Đò Siêu Thoát** (nếu `HasCraftedOffering == true`, kèm Đèn Hoa Đăng & Thẻ Đò; mỗi lần siêu thoát 1 Oán linh, 1 đốm sáng ấm đậu xuống mạn đò — tối đa `4/4`).
- **Số lượng khách:** **10 vị khách** (không hiển thị bộ đếm số khách còn lại trên HUD; `hasInterNightShop = false` vì là đêm cuối).
- **Quy tắc Lore & Định dạng (BẮT BUỘC):**
  1. **Chiếc Đò Giấy Không Người** ẩn hoàn toàn khỏi bảng Giao Món Lễ ở Đêm 5. Thay vào đó, với 4 Oán linh Bến Cũ (`isNight5FerrySpirit = true`, `requiresExposeToLiberate = true`), sau khi vạch trần (`Kính Chiếu`, `Ép Khai` hoặc `Tro Gạo` -> `IsExposed = true`), nút **`Siêu thoát` (`Liberate`)** sẽ hiện lên nếu `HasCraftedOffering == true`.
  2. **Nếu chưa chế tạo được Chiếc Đò Siêu Thoát (`HasCraftedOffering == false`):** Nút `Siêu thoát` không xuất hiện. Sau khi vạch trần Oán linh Bến Cũ, họ chỉ than khóc rồi người chơi chọn **`Từ chối / Tiễn khách` (`Refuse`)** để họ lặng lẽ rời đi (không trừ Dương Khí — `gentleDeparture`).
  3. **Tần suất linh hồn nhắc góc bàn:** Chỉ duy nhất **1 linh hồn** trong Đêm 5 (`n5_10` – Người Phụ Nữ Tìm Con / Mẹ của An, thoáng 1 câu sau khi được mời lên đò) cảm nhận hơi ấm thân thuộc từ góc bàn — toàn bộ các linh hồn khác không nhắc tới góc bàn hay công dụng của Chiếc Đò.
  4. **Định dạng thoại:** Không tô đỏ hay in đậm manh mối trong lời thoại; chỉ in đậm vàng (`<b><color=#E8C56E>...</color></b>`) đúng tên 4 món lễ thường khi khách hỏi mua.

### 1.2. Cơ cấu 10 vị khách Đêm 5
- **Oán linh Bến Cũ (`FerrySpirit` — `isNight5FerrySpirit = true`, `requiresExposeToLiberate = true`):** `4/10` *(gần một nửa số khách của đêm!)*:
  - **Cô Ba Hàng Vải** (`n5_02` — tiểu thương trên chuyến đò chợ Rằm 15 năm trước).
  - **Ông Tư Lái Đò** (`n5_05` — lão lái đò Bến Cũ bị Ông Ba Hào vu oan ở Đêm 4).
  - **Người Đàn Ông Áo Mưa Cũ** (`n5_08` — **Bố ruột của An**, ẩn danh trên bảng tránh spoiler).
  - **Người Phụ Nữ Tìm Con** (`n5_10` — **Mẹ ruột của An**, cầm sợi dây bạc đứt khoen khớp mặt dây chuyền Đêm 4, ẩn danh trên bảng tránh spoiler).
- **Người quen đầu ngõ (`RegularCustomer`):** `1/10` — **Chú Bảy** (`n5_03`, ghé mua `Đèn Hoa Đăng & Thẻ Đò` thả sáng Rằm).
- **Khách lạ người sống (`LivingNormal`):** `2/10` — **Bà Năm Xóm Chợ** (`n5_01`), **Anh Hải** (`n5_06` – Red Herring thức đêm mắt đỏ ướt sương).
- **Vong linh thiện vãng lai (`BenevolentSpirit`):** `1/10` — **Cô Giáo Thảo** (`n5_04` – vong thiện không liên quan chuyến đò -> giao đúng `Quần Áo Giấy`, không phải Oán linh).
- **Ác linh sông nước (`EvilSpirit`):** `2/10` — **Kẻ Đeo Đá Cổ** (`n5_07`), **Bóng Rêu Quấn Mặt** (`n5_09` – giả than khóc nhưng lộ nanh ác ý -> phải `Trấn yểm` / `Từ chối`!).

### 1.3. Trạng thái 6 Lá Bùa tại Đêm 5
| Lá bùa (`TalismanType`) | Nhóm | Trạng thái Đêm 5 | Ghi chú chiến thuật |
| :--- | :--- | :--- | :--- |
| **Bùa Kính Chiếu** (`KinhChieu`) | Soi | Đã mở | **Rất lợi ở Đêm 5:** Soi lên Oán linh Bến Cũ (`isNight5FerrySpirit`) sẽ **vạch trần ngay (`IsExposed = true`)** để mở nút `Siêu thoát`! |
| **Bùa Soi Bóng** (`SoiBong`) | Soi | Đã mở | Phân biệt người sống (`Normal`), vong thiện & Oán linh Bến Cũ (`FaintSpirit`) với Ác linh (`DistortedOrNone`) *(không tự đặt `IsExposed = true` — vẫn cần `Kính Chiếu`, `Ép Khai` hoặc `Tro Gạo` để vạch trần Oán linh).* |
| **Bùa Ép Khai** (`EpKhai`) | Ép khai | Đã mở | Vạch trần Oán linh Bến Cũ (`IsExposed = true`), khiến họ than khóc kể lại khoảnh khắc đêm bão 15 năm trước; cũng vạch trần Ác linh giả than khóc (`n5_07`, `n5_09`). |
| **Bùa Tro Gạo** (`TroGao`) | Ép khai | Đã mở | Vạch trần nhanh cả Ác linh lẫn Oán linh Bến Cũ (`troGaoExposesCustomer = true`, `IsExposed = true`)! Phạt `-10 HH` nếu dùng nhầm lên người sống hoặc vong thiện (`n5_04`). |
| **Bùa Hộ Thân** (`HoThan`) | Phòng thủ | Đã mở nếu `HasDiaryPage == true` | Dán sẵn dưới quầy, tự cháy chặn `-1 Dương Khí` nếu phán đoán sai trong đêm cuối. |
| **Bùa Tịnh Quán** (`TinhQuan`) | Phòng thủ | Dùng xong trước khi vào Đêm 5 | Không có màn chế tạo bùa sau Đêm 5 (`hasInterNightShop = false`). |

### 1.4. Hội thoại mở đầu Đêm 5 (`nightIntroDialogues`)
*(Mặc định cho NightConfig_05 — nếu Coder gắn biến thể theo cờ đầu đêm thì có thêm 2 đoạn dẫn phụ ngay bên dưới)*
1. `n5_intro_01` — **An:** "Đêm 15 tháng Bảy — Đêm Rằm. Mưa cuối cùng cũng ngớt, chỉ còn làn sương sông trắng đục trườn lên tận bậc cửa tiệm."
2. `n5_intro_02` — **An:** "Mọi chuyện mười lăm năm trước sẽ khép lại trong đêm nay. Phải nhìn thật kỹ: ai là người sống, ai là ác linh dữ, và ai là những linh hồn oan ức từ chuyến đò Bến Cũ năm xưa."

> **Ghi chú dẫn chuyện đầu đêm theo cờ (tùy chọn bổ sung trong `NightFlowController`):**
> - *Nếu `HasCraftedOffering == true`:* *"Sau khi xâu chuỗi hết mọi mảnh ghép — trang nhật ký ông nội, lời thú tội của Ba Hào và tờ giấy chép dở thu được đêm qua — tôi cuối cùng cũng hiểu ra ý nghĩa thực sự của Chiếc Đò Giấy Không Người. Tôi tự tay gắn thêm Đèn Hoa Đăng, Thẻ Đò và điểm mực son lên mạn đò để cải biến thành Chiếc Đò Siêu Thoát; trên góc bàn, chiếc đò khẽ tỏa ánh sáng vàng ấm dịu dàng."*
> - *Nếu `DidScapegoatRitual == true`:* *"Trên cổ tay tôi, vết lạnh đỏ đen từ nghi lễ đêm qua vẫn âm ỉ nhức buốt — gió ngoài Bến Cũ gào lên giận dữ khác thường."*

### 1.5. Các trang Sổ Hóa Vàng mới trong Đêm 5 (`LedgerEntrySO`)
| Asset / `entryId` | Tab (`LedgerTabType`) | Điều kiện mở | Tiêu đề & Nội dung tóm tắt |
| :--- | :--- | :--- | :--- |
| `Ledger_13_OanLinhBenCu.asset` (`sign_n5_ferry_spirits`) | `YinYangSigns` | Tự mở đầu Đêm 5 (`autoUnlockLedgerEntries`) | **Phân biệt Oán linh Bến Cũ & Ác linh Đêm Rằm:** Oán linh chuyến đò 15 năm trước thường phủ màn sương ảo ảnh giống ác linh. Khi bị vạch trần bằng Bùa Kính Chiếu, Bùa Ép Khai hoặc Bùa Tro Gạo, ác linh sẽ lộ sát ý hung dữ (cần Trấn yểm / Từ chối), còn Oán linh Bến Cũ sẽ hiện nguyên hình than khóc vì nỗi oan năm cũ — nếu đã có Chiếc Đò Siêu Thoát, hãy chọn Siêu thoát để đưa họ lên đò; nếu chưa chế tạo được, hãy chọn Từ chối để họ lặng lẽ rời đi. |
| `Ledger_14_GiaiOanLaiDo.asset` (`journal_n5_boatman_cleared`) | `JournalAndEvidence` | Mở sau khi siêu thoát Khách #5 (**Ông Tư Lái Đò**) | **Nỗi oan của Ông Tư Lái Đò:** Ông Tư hoàn toàn không cắt dây bỏ mặc hành khách như lời bịa đặt của Ba Hào. Hai bàn tay ông trầy xước tím bầm vì cố níu giữ đoạn dây neo cho tới lúc lưỡi dao của Ba Hào cứa đứt phựt giữa dòng xoáy. |
| `Ledger_15_KyUcGiaDinhAn.asset` (`journal_n5_parents_reunion`) | `JournalAndEvidence` | Mở sau khi siêu thoát Khách #10 (**Người Phụ Nữ Tìm Con**) | **Ký ức trọn vẹn về Bố Mẹ tôi:** Đêm bão 15 năm trước, bố đã dùng chút sức cuối cùng đẩy tôi về phía mép bờ để ông nội vớt lên, còn mẹ giữ chặt sợi dây bạc đứt khoen suốt mười lăm năm đi tìm con ngoài bến sương. Cuối cùng mẹ cũng nhận ra tôi và thanh thản bước lên Chiếc Đò Siêu Thoát. |

---

## 2. BẢNG TỔNG HỢP NHANH 10 KHÁCH ĐÊM 5

| # | ID | Tên hiển thị | Loại khách (`CustomerType`) | Vật phẩm đặt quầy | Manh mối ẩn (`KinhChieu`) | Bóng (`SoiBong`) | Tro Gạo (`TroGao`) | Quyết định đúng | Thưởng (+Bonus) | Vai trò Puzzle / Lore |
| :-: | :--- | :--- | :--- | :--- | :--- | :--- | :--- | :--- | :---: | :--- |
| 1 | `n5_01` | **Bà Năm Xóm Chợ** | `LivingNormal` | Tiền lẻ gấp gọn & bó hương mới | Khăn rằn khô & tờ giấy ghi đồ bày mâm cỗ Rằm | `Normal` | Phạt `-10 HH` (hoảng vía) | Giao **Tiền Vàng & Nhang Đèn** | `15` (+`5`) | Mở màn Đêm Rằm: người sống đi mua sớm cho kịp lễ sáng 15/7. |
| 2 | `n5_02` | **Cô Ba Hàng Vải** | `FerrySpirit` (`isNight5FerrySpirit`) | Bọc vải sồi ướt bạc màu & xu cũ | **Mảnh vải sồi buộc cổ tay & cuống vé đò 15/7 năm xưa** *(Vạch trần!)* | `FaintSpirit` | **Vạch trần** (bật khóc hiện nguyên hình) | **Vạch trần -> Siêu thoát** *(hoặc Từ chối nếu chưa có Đò)* | `30` (+`0`) | **Oán linh Bến Cũ #1/4:** Tiểu thương chuyến đò chợ Rằm 15 năm trước. |
| 3 | `n5_03` | **Chú Bảy** (Hàng xóm) | `RegularCustomer` | Tờ tiền ấm tay & nén nhang trầm | Tờ giấy ghi ngày giỗ Bến Cũ gấp trong túi áo | `Normal` | Phạt `-10 HH` (giật mình) | Giao **Đèn Hoa Đăng & Thẻ Đò** | `15` (+`5`) | **Người quen duy nhất Đ5:** Sang mua hoa đăng thả sáng Rằm cho người khuất mặt 15 năm trước. |
| 4 | `n5_04` | **Cô Giáo Thảo** | `BenevolentSpirit` | Chiếc phấn trắng gãy đôi lạnh sương | Sổ điểm cũ sạch tinh thoảng mùi giấy mực | `FaintSpirit` | Phạt `-10 HH` (tủi thân) | Giao **Quần Áo Giấy** | `20` (+`10`) | **Vong thiện qua đường:** Không phải nạn nhân Bến Cũ -> giao đúng lễ, thử sự phân biệt với `FerrySpirit`. |
| 5 | `n5_05` | **Ông Tư Lái Đò** | `FerrySpirit` (`isNight5FerrySpirit`) | Khúc gỗ mục giống cán mái chèo | **Hai bàn tay trầy xước bầm tím níu dây neo bị dao cắt** *(Vạch trần!)* | `FaintSpirit` | **Vạch trần** (khóc uất ức hiện nguyên hình) | **Vạch trần -> Siêu thoát** *(hoặc Từ chối nếu chưa có Đò)* | `35` (+`0`) | **Oán linh Bến Cũ #2/4:** Lão lái đò bị Ba Hào vu oan Đêm 4; mở `Ledger_14`. |
| 6 | `n5_06` | **Anh Hải** (Khách đi lễ Rằm) | `LivingNormal` | Tiền mới ấm & chùm chìa khóa ô tô | Giấy thu phí cao tốc in đêm 15/7 trong ví | `Normal` | Phạt `-10 HH` (bực/hoảng) | Giao **Ngựa & Hình Nhân Giấy** | `20` (+`10`) | **Red Herring Đêm Rằm:** Mắt đỏ thức đêm lái xe về giỗ cha, áo ẩm sương dễ gây nhầm. |
| 7 | `n5_07` | **Kẻ Đeo Đá Cổ** | `EvilSpirit` | Viên sỏi đen ướt & đồng xu mốc | **Sợi dây thừng buộc đá quanh cổ & hàm răng đen sát ý** | `DistortedOrNone` | **Lộ sơ hở** (gầm gừ lộ ác ý) | **Trấn yểm** hoặc **Từ chối** | `30` (+`10`) | **Ác linh thật sự #1:** Không khóc mà lộ sát ý hung dữ -> phân biệt dứt khoát với Oán linh! |
| 8 | `n5_08` | **Người Đàn Ông Áo Mưa Cũ** | `FerrySpirit` (`isNight5FerrySpirit`) | Chiếc lược sừng nhỏ & tiền ẩm lạnh | **Tấm ảnh gia đình ố nước chụp bố mẹ ôm An hồi nhỏ trước tiệm** *(Vạch trần!)* | `FaintSpirit` | **Vạch trần** (bật khóc nhận ra An) | **Vạch trần -> Siêu thoát** *(hoặc Từ chối nếu chưa có Đò)* | `40` (+`0`) | **Oán linh Bến Cũ #3/4 — BỐ RUỘT CỦA AN:** Đẩy An vào mép bờ đêm bão; nhắn mẹ vẫn đi tìm An ngoài bến. |
| 9 | `n5_09` | **Bóng Rêu Quấn Mặt** | `EvilSpirit` | Khăn tay ướt bọc tiền mốc mùi tanh | **Nụ cười rách mép đầy bùn đen dưới lớp khăn ướt** | `DistortedOrNone` | **Lộ sơ hở** (cười điên dại) | **Trấn yểm** hoặc **Từ chối** | `30` (+`10`) | **Ác linh thật sự #2 (Bẫy giả khóc!):** Giả vờ thút thít giống Oán linh, nhưng vạch trần ra lộ ngay ác ý! |
| 10 | `n5_10` | **Người Phụ Nữ Tìm Con** | `FerrySpirit` (`isNight5FerrySpirit`) | Sợi dây bạc đứt khoen lạnh buốt | **Sợi dây bạc đứt khoen & gương mặt dịu hiền của mẹ** | `FaintSpirit` | **Vạch trần** (vỡ òa gọi tên An) | **Vạch trần -> Siêu thoát** *(hoặc Từ chối nếu chưa có Đò)* | `50` (+`0`) | **Oán linh Bến Cũ #4/4 — MẸ RUỘT CỦA AN (Linh hồn duy nhất Đ5 nhắc thoáng góc bàn):** Hoàn tất mảnh ghép gia đình, mở `Ledger_15`! |

---

## 3. HỒ SƠ CHI TIẾT 10 VỊ KHÁCH ĐÊM 5

> **Quy ước chung cho Đêm 5:**
> - **Bùa Hộ Thân (`HoThan`):** Nếu đã dán dưới quầy (khi `HasDiaryPage == true`), tự cháy chặn `-1 Dương Khí` nếu phán đoán sai.
> - **Bùa Tịnh Quán (`TinhQuan`):** Không dùng trực tiếp lên khách (và không còn màn chế tạo bùa sau Đêm 5).
> - **Cơ chế Oán linh Bến Cũ (`n5_02`, `n5_05`, `n5_08`, `n5_10` — `isNight5FerrySpirit = true`, `requiresExposeToLiberate = true`):**
>   1. Dùng **`Kính Chiếu`**, **`Ép Khai`** hoặc **`Tro Gạo`** để vạch trần (`IsExposed = true`) → họ hiện nguyên hình và **bật khóc**.
>   2. Nếu **`HasCraftedOffering == true`** → bấm **`Siêu thoát` (`Liberate`)** mời bước lên **Chiếc Đò Siêu Thoát** (`LiberatedFerrySpiritsCount++`, hiện thêm 1 đốm sáng trên chiếc đò góc bàn).
>   3. Nếu **`HasCraftedOffering == false`** → bấm **`Từ chối / Tiễn khách` (`Refuse`)** để họ than khóc rồi lặng lẽ rời đi (không mất Dương Khí).
>   4. Tuyệt đối **KHÔNG `Trấn yểm`** hay giao lễ thường lên Oán linh Bến Cũ (bị trừ `-1 Dương Khí` và bỏ lỡ siêu thoát!).

---

### KHÁCH 1 (`n5_01`) — BÀ NĂM XÓM CHỢ
- **File SO đề xuất:** `N5_01_BaNamXomCho.asset` | **Loại khách:** `LivingNormal`
- **Ngoại hình (`appearanceNote`):** Bà cụ mặc áo khoác mỏng màu ghi, đầu chít khăn rằn khô ráo, dáng tất tả đi chợ sớm đêm Rằm, giọng nhanh nhẹn ấm áp.
- **Vật phẩm trên quầy:** **Tiền lẻ gấp gọn & bó hương mới** — Tiền khô ấm hơi tay, bó hương thơm mùi trầm quế quen thuộc.
- **Suy luận không cần bùa:** Khách người sống đi chuẩn bị lễ sáng Rằm sớm, không có dấu hiệu âm khí, nhu cầu khớp hoàn toàn `Tiền Vàng & Nhang Đèn`.
- **Manh mối ẩn (`HiddenClueData`):**
  - `clueId`: `n5_01_clue` | `isOnCounterItem`: `false` (giắt bên cạp túi áo)
  - `clueTitle`: **Tờ giấy ghi mâm cỗ Rằm**
  - `clueDescription`: Ghi rõ *"Gà luộc, xôi gấc, hoa cúc, 1 bộ Tiền Vàng & Nhang Đèn"* — hoàn toàn là người sống chuẩn bị cúng Rằm.
- **Xem lại thoại (Điểm nhấn đối chiếu):** Người sống xóm chợ mua Tiền Vàng & Nhang Đèn cúng Rằm tháng Bảy sớm.

#### Phản ứng với 6 Lá Bùa
| Lá bùa | Hiệu ứng / Phản ứng |
| :--- | :--- |
| **Kính Chiếu** | Soi lộ *Tờ giấy ghi mâm cỗ Rằm* — khẳng định 100% người sống. |
| **Soi Bóng** | `Normal` — "Bóng bà cụ đổ rõ nét và đều đặn lên vách gỗ." |
| **Ép Khai** | Cười xòa bảo con trai ngủ quên nên bà phải tự lội bộ đi mua sớm kẻo sáng ra ngoài chợ tăng giá (`useRevealedPortrait = false`). |
| **Tro Gạo** | `troGaoExposesCustomer = false`, `troGaoScaresCustomer = true` (**-10 HH**) — Hoảng vía phủi khăn rằn, trách An. |
| **Hộ Thân** | Dán dưới quầy (nếu có); chặn `-1 Dương Khí` nếu xử lý sai. |
| **Tịnh Quán** | Không dùng lên khách. |

#### Lời thoại chuẩn hóa
- **Intro (`introDialogues`):**
  - `n5_c1_01` — **Bà Năm:** "Tiệm mở xuyên đêm Rằm thật à cháu? Mưa tạnh rồi mà sương ngoài bến mù mịt quá."
  - `n5_c1_02` — **Bà Năm:** "Lấy giúp bác một bộ <b><color=#E8C56E>Tiền Vàng & Nhang Đèn</color></b> nhé, sáng sớm bác bày mâm cúng Rằm cho kịp giờ."
- **Ép Khai (`epKhaiDialogues`):**
  - `n5_c1_ep` — **Bà Năm:** "Khụ... khói hương gì thơm lạ thế cháu! Thằng lớn nhà bác tối qua mải xem bóng đá ngủ tít mít, bác đành tự lội bộ đi mua sớm kẻo sáng mai ngoài chợ họ nói thách chứ có giấu gì đâu."
- **Tro Gạo (`troGaoReactionDialogues`):**
  - `n5_c1_tg` — **Bà Năm:** "Ối giời ơi! Sáng Rằm đến nơi rồi mà cháu vãi tro gạo lên người sống thế này thì còn gì là vía nữa!"
- **Các nhánh Kết quả:**
  - **Giao đúng (`tien_vang`):**
    - `n5_c1_ok` — **Bà Năm:** "Bác cảm ơn cháu nhé. Trời sắp sáng Rằm rồi, cháu cố nốt đêm nay cho bình an."
  - **Giao sai món lễ:**
    - `n5_c1_fail` — **Bà Năm:** "Ơ bác mua tiền vàng nhang đèn mà cháu đưa nhầm thứ gì thế này? Thôi để bác ghé đầu chợ xem có hàng nào mở sớm không..."
  - **Từ chối / Tiễn khách (Sai):**
    - `n5_c1_ref` — **Bà Năm:** "Ủa cháu không bán à? Mất công bác lội sương từ xóm chợ xuống đây..."
  - **Trấn yểm (Sai):**
    - `n5_c1_exo_01` — **Bà Năm:** "Á! Lạy trời lạy đất, cháu đốt bùa dí vào mặt bác thế này thì chết mất hồn!"
    - `n5_c1_exo_02` — *(Lời dẫn chuyện)*: *Bà Năm vội ôm bó hương chạy ngược lên đầu ngõ; bùa trấn phạm người dương dội ngược khói lạnh làm tôi hoa mắt.*

- **Quyết định đúng:** `ServeOffering` (`tien_vang`) | **Thưởng:** `15` HH (+`5` không bùa) | **Phạt sai:** `-1` Dương Khí.

---

### KHÁCH 2 (`n5_02`) — CÔ BA HÀNG VẢI *(OÁN LINH BẾN CŨ #1/4 — `isNight5FerrySpirit = true`)*
- **File SO đề xuất:** `N5_02_CoBaHangVai.asset` | **Loại khách:** `FerrySpirit` (`isNight5FerrySpirit = true`, `requiresExposeToLiberate = true`)
- **Ngoại hình (`appearanceNote`):** Người phụ nữ trạc bốn mươi mặc áo bà ba bạc phếch ẩm sương, ôm chặt một bọc vải ướt trước ngực, vai run nhẹ từng cơn, ánh mắt đờ đẫn đọng đầy nước.
- **Vật phẩm trên quầy:** **Bọc vải sồi ướt & đồng xu cũ** — Mảnh vải đã mục mềm vì ngâm nước sông, thoảng mùi bùn lạnh, bên cạnh là mấy đồng tiền cũ xỉn.
- **Suy luận & Vạch trần:** Thoạt nhìn giống ác linh ngụy trang xin `Quần Áo Giấy`, nhưng khi vạch trần bằng **`Kính Chiếu`**, **`Ép Khai`** hoặc **`Tro Gạo`**, lớp sương ảo tan đi — cô **bật khóc nức nở** kể mình là tiểu thương trên chuyến đò chợ Rằm 15 năm trước bị lật khi kẻ gian cắt dây cướp tiền!
- **Manh mối ẩn (`HiddenClueData`):**
  - `clueId`: `n5_02_clue` | `isOnCounterItem`: `false` (cổ tay ôm bọc vải & mép vé đò thò ra)
  - `clueTitle`: **Vải sồi buộc cổ tay & vé đò đêm Rằm 15 năm trước**
  - `clueDescription`: Cổ tay cô vẫn buộc sợi vải sồi giữ hàng, kẹp cùng cuống vé đò ngày 15/7 của 15 năm trước — đây không phải ác quỷ hại người mà là Oán linh Bến Cũ năm xưa!
- **Xem lại thoại (Điểm nhấn đối chiếu):** Giả mua Quần Áo Giấy đi chợ sớm, nhưng khi vạch trần bật khóc kể bị lật đò đêm Rằm 15 năm trước -> **Siêu thoát** bằng Chiếc Đò Siêu Thoát (hoặc **Từ chối** để cô lặng lẽ rời đi nếu chưa có Đò).

#### Phản ứng với 6 Lá Bùa
| Lá bùa | Hiệu ứng / Phản ứng |
| :--- | :--- |
| **Kính Chiếu** | **VẠCH TRẦN (`IsExposed = true`)!** Soi lộ *Vải sồi buộc cổ tay & vé đò đêm Rằm 15 năm trước*, màn sương tan ra để lộ gương mặt đẫm nước mắt của nạn nhân chuyến đò! |
| **Soi Bóng** | `FaintSpirit` — "Bóng trên vách chập chờn như làn sóng nước, đôi vai rung lên từng chặp như đang khóc thầm trong mưa bão!" |
| **Ép Khai** | **VẠCH TRẦN (`IsExposed = true`, `useRevealedPortrait = true`)!** Bật khóc nức nở nhớ khoảnh khắc gã Ba Hào giật túi tiền làm đò lật úp, mười lăm năm vẫn mắc kẹt ngoài bến chưa kịp về thăm con nhỏ! |
| **Tro Gạo** | **VẠCH TRẦN (`troGaoExposesCustomer = true`, `IsExposed = true`, `useRevealedPortrait = true`)!** Hạt gạo làm tan lớp ảo ảnh sương mù, cô khuỵu xuống nấc nghẹn cầu xin được qua bờ! |
| **Hộ Thân** | Dán dưới quầy (nếu có); chặn `-1 Dương Khí` nếu lỡ Trấn yểm hoặc giao sai lễ. |
| **Tịnh Quán** | Không dùng lên khách. |

#### Lời thoại chuẩn hóa
- **Intro (`introDialogues`):**
  - `n5_c2_01` — **Cô Ba Hàng Vải:** "Cậu ơi... sắp tới giờ phiên chợ sớm Rằm tháng Bảy rồi mà áo vải của tôi ướt nhũn cả. Cậu bán giúp tôi bộ <b><color=#E8C56E>Quần Áo Giấy</color></b> thay tạm được không?"
  - `n5_c2_02` — **Cô Ba Hàng Vải:** "Chuyến đò sang chợ sao mãi chưa cập bờ... ở nhà hai đứa nhỏ vẫn đang chờ mẹ mang bánh về..."
- **Ép Khai (`epKhaiDialogues`):**
  - `n5_c2_ep_01` — **Cô Ba Hàng Vải:** "Hức... khói hương ấm quá, làm tôi nhớ ra hết rồi... Chuyến đò ấy đã lật từ mười lăm năm trước rồi phải không cậu?"
  - `n5_c2_ep_02` — **Cô Ba Hàng Vải:** "Đêm bão ấy gã Ba Hào giật túi tiền rồi cắt phăng dây neo làm đò úp thẳng vào dòng xoáy... Nước lạnh quá, mười lăm năm tôi cứ đứng mãi ngoài Bến Cũ mà chẳng tìm thấy đường về..."
- **Tro Gạo (`troGaoReactionDialogues`):**
  - `n5_c2_tg_01` — **Cô Ba Hàng Vải:** "Ôi... đừng đuổi tôi đi! Tôi không hại ai cả... tôi chỉ là người đi chợ Rằm chết oan trên chuyến đò năm ấy thôi..."
  - `n5_c2_tg_02` — *(Lời dẫn chuyện)*: *Lớp sương lạnh quanh cô tan dần, để lộ gương mặt tiều tụy đẫm nước mắt của một nạn nhân chuyến đò năm xưa.*
- **Các nhánh Kết quả:**
  - **Siêu thoát (ĐÚNG — Khi đã vạch trần & có Chiếc Đò Siêu Thoát):**
    - `n5_c2_lib_01` — **Cô Ba Hàng Vải:** "Cậu... cậu mời tôi lên chiếc đò ấm áp kia sao? Nước mắt tôi nhẹ hẳn đi rồi... Đa tạ cháu của ông cụ tiệm Ngã Ba nhiều lắm..."
    - `n5_c2_lib_02` — *(Lời dẫn chuyện)*: *Tiếng khánh nhỏ ngân vang thanh thoát. Bóng cô Ba hóa thành một đốm sáng vàng ấm áp nhẹ nhàng đậu xuống mạn Chiếc Đò Siêu Thoát.*
  - **Từ chối / Tiễn khách (Khi chưa có Đò Siêu Thoát — lặng lẽ rời đi không mất Dương Khí; hoặc nếu bỏ sót khi đã có Đò):**
    - `n5_c2_ref_01` — **Cô Ba Hàng Vải:** "Chưa tới lúc tôi qua bờ sao... Thôi, tôi đành quay ra bến chờ thêm vậy..."
    - `n5_c2_ref_02` — *(Lời dẫn chuyện)*: *Cô Ba cúi mặt nấc khẽ rồi lặng lẽ bước ngược ra màn sương sông trắng xóa.*
  - **Giao sai món lễ (SAI — `-1 Dương Khí`):**
    - `n5_c2_fail_01` — **Cô Ba Hàng Vải:** "Hức... giấy vàng mã thường không giữ nổi tôi khỏi dòng xoáy đâu cậu ơi..."
    - `n5_c2_fail_02` — *(Lời dẫn chuyện)*: *Tiếng khóc ai oán dội khắp gian tiệm, luồng lạnh sâu từ nỗi oan ức tràn vào làm ngọn nến Dương Khí chao đảo.*
  - **Trấn yểm (SAI — làm tổn thương Oán linh, `-1 Dương Khí`):**
    - `n5_c2_exo_01` — **Cô Ba Hàng Vải:** "Á... rát quá! Chúng tôi đã chết oan dưới sông rồi, sao cậu còn dùng bùa đánh đuổi tôi?!"
    - `n5_c2_exo_02` — *(Lời dẫn chuyện)*: *Bóng cô Ba vỡ tan trong tiếng khóc xé lòng; đánh đuổi oán linh vô tội khiến ngọn nến Dương Khí sụt mạnh.*

- **Quyết định đúng:** `Liberate` | **Thưởng:** `30` HH (+`0` không bùa) | **Phạt sai:** `-1` Dương Khí.

---

### KHÁCH 3 (`n5_03`) — CHÚ BẢY *(Hàng xóm đầu ngõ — Đêm cuối cùng)*
- **File SO đề xuất:** `N5_03_ChuBay.asset` | **Loại khách:** `RegularCustomer`
- **Ngoại hình (`appearanceNote`):** Mặc áo nâu gọn gàng khô ráo, gương mặt thoáng nhẹ nhõm hơn hẳn bốn đêm trước, tay cầm tờ tiền ấm và vài nén nhang trầm thơm.
- **Vật phẩm trên quầy:** **Tờ tiền ấm tay & nén nhang trầm** — Tiền khô ráo ấm hơi người, hương trầm thơm ấm dễ chịu.
- **Suy luận không cần bùa:** Chú Bảy thật (bóng rõ nét, tiền ấm, mùi trầm thơm) sang mua thật `Đèn Hoa Đăng & Thẻ Đò` để sáng Rằm thả tưởng niệm những người xấu số 15 năm trước!
- **Manh mối ẩn (`HiddenClueData`):**
  - `clueId`: `n5_03_clue` | `isOnCounterItem`: `false` (trong túi áo ngực chú Bảy)
  - `clueTitle`: **Tờ giấy ghi ngày giỗ Bến Cũ**
  - `clueDescription`: Mẩu giấy quen thuộc của chú Bảy, ấm hơi người — hoàn toàn là người sống.
- **Xem lại thoại (Điểm nhấn đối chiếu):** Chú Bảy thật sang mua Đèn Hoa Đăng & Thẻ Đò thả sáng Rằm; chúc An bình an qua đêm cuối cùng.

#### Phản ứng với 6 Lá Bùa
| Lá bùa | Hiệu ứng / Phản ứng |
| :--- | :--- |
| **Kính Chiếu** | Soi lộ *Tờ giấy ghi ngày giỗ Bến Cũ* — khẳng định 100% chú Bảy thật. |
| **Soi Bóng** | `Normal` — "Bóng chú Bảy đổ rõ nét, ấm áp lên vách gỗ." |
| **Ép Khai** | Khẽ thở dài bảo suốt mấy đêm qua chú cứ chong đèn đầu ngõ ngó xuống tiệm, mong sáng mai Rằm qua đi cho cả xóm được yên bình (`useRevealedPortrait = false`). |
| **Tro Gạo** | `troGaoExposesCustomer = false`, `troGaoScaresCustomer = true` (**-10 HH**) — Giật nảy mình phủi áo nâu, trách nhẹ An. |
| **Hộ Thân** | Dán dưới quầy (nếu có); chặn `-1 Dương Khí` nếu xử lý sai. |
| **Tịnh Quán** | Không dùng lên khách. |

#### Lời thoại chuẩn hóa
- **Intro (`introDialogues`):**
  - `n5_c3_01` — **Chú Bảy:** "Đêm Rằm rồi đấy An ạ, mưa cũng tạnh hẳn rồi. Bán cho chú một bộ <b><color=#E8C56E>Đèn Hoa Đăng & Thẻ Đò</color></b> nhé."
  - `n5_c3_02` — **Chú Bảy:** "Sáng mai chú mang ra đầu bến mới thả tưởng niệm bố mẹ mày với bà con chuyến đò mười lăm năm trước. Cháu trụ được tới đêm cuối thế này, ông mày ở đâu chắc cũng mừng lắm."
- **Ép Khai (`epKhaiDialogues`):**
  - `n5_c3_ep` — **Chú Bảy:** "Khụ... khói hương gì sộc lên thế cháu? Chú có giấu gì đâu, chỉ là mấy đêm nay chú cứ thức trắng ngoài đầu ngõ nhìn xuống tiệm xem đèn nhà mày còn sáng không thôi."
- **Tro Gạo (`troGaoReactionDialogues`):**
  - `n5_c3_tg` — **Chú Bảy:** "Úi giời thằng An! Đêm Rằm rồi mà mày vẫn lú lẫn vãi tro gạo lên cả chú Bảy à?!"
- **Các nhánh Kết quả:**
  - **Giao đúng (`hoa_dang_the_do`):**
    - `n5_c3_ok` — **Chú Bảy:** "Cảm ơn cháu nhé. Cố nốt mấy canh nữa là trời sáng hẳn rồi, có chuyện gì sáng mai chú chạy xuống ngay."
  - **Giao sai món lễ:**
    - `n5_c3_fail` — **Chú Bảy:** "Ơ chú mua đèn hoa đăng với thẻ đò thả sông mà cháu đưa nhầm thứ gì thế này? Cháu mệt quá rồi à?"
  - **Từ chối / Tiễn khách (Sai):**
    - `n5_c3_ref` — **Chú Bảy:** "Ơ chú mang tiền sang mua đèn thả giỗ bố mẹ mày mà cháu không bán à?"
  - **Trấn yểm (Sai):**
    - `n5_c3_exo_01` — **Chú Bảy:** "Trời đất ơi An! Đêm cuối rồi mà mày còn đốt bùa đánh cả chú Bảy à?!"
    - `n5_c3_exo_02` — *(Lời dẫn chuyện)*: *Chú Bảy hốt hoảng lùi vội ra bậc cửa; lá bùa phạm người dương dội ngược khói lạnh khiến tôi choáng váng.*

- **Quyết định đúng:** `ServeOffering` (`hoa_dang_the_do`) | **Thưởng:** `15` HH (+`5` không bùa) | **Phạt sai:** `-1` Dương Khí.

---

### KHÁCH 4 (`n5_04`) — CÔ GIÁO THẢO *(Vong linh thiện vãng lai — KHÔNG phải Oán linh Bến Cũ)*
- **File SO đề xuất:** `N5_04_CoGiaoThao.asset` | **Loại khách:** `BenevolentSpirit`
- **Ngoại hình (`appearanceNote`):** Người phụ nữ trẻ mặc áo dài vải phin đã bạc màu, tóc buộc gọn, nét mặt điềm đạm hiền hòa, bàn tay mảnh khảnh tái nhợt nhưng sạch tinh.
- **Vật phẩm trên quầy:** **Viên phấn trắng gãy đôi** — Mát lạnh như sương đêm, sạch sẽ, không chút mùi bùn sông hay oán khí.
- **Suy luận không cần bùa:** Phép thử phân biệt cực quan trọng ở Đêm 5: đây là **Vong thiện qua đường** (thanh sạch, bóng mờ dịu, không mang oán khí Bến Cũ) -> giao đúng `Quần Áo Giấy`, không phải `FerrySpirit` để siêu thoát!
- **Manh mối ẩn (`HiddenClueData`):**
  - `clueId`: `n5_04_clue` | `isOnCounterItem`: `false` (quyển sổ kẹp dưới nách)
  - `clueTitle`: **Quyển sổ điểm cũ sạch sẽ**
  - `clueDescription`: Nét bút mực tím ngay ngắn thơm mùi giấy cũ — một cô giáo mất vì bạo bệnh ở xã bên, hoàn toàn không liên quan chuyến đò Bến Cũ.
- **Xem lại thoại (Điểm nhấn đối chiếu):** Vong thiện cô giáo qua đường xin Quần Áo Giấy, thanh sạch không chút oán khí sông nước.

#### Phản ứng với 6 Lá Bùa
| Lá bùa | Hiệu ứng / Phản ứng |
| :--- | :--- |
| **Kính Chiếu** | Soi lộ *Quyển sổ điểm cũ sạch sẽ* — xác nhận vong thiện vãng lai, không phải Oán linh Bến Cũ. |
| **Soi Bóng** | `FaintSpirit` — "Bóng cô gái mảnh mai mờ dịu như nét phấn trắng trên vách — Vong linh thiện." |
| **Ép Khai** | Khẽ mỉm cười kể mình từng dạy học ở trường xã bên, mất sớm vì bệnh, đêm Rằm ghé xin manh áo mới rồi về thăm lớp cũ (`useRevealedPortrait = false`). |
| **Tro Gạo** | `troGaoExposesCustomer = false`, `troGaoScaresCustomer = true` (**-10 HH**) — Rụt tay lại đầy tủi thân. |
| **Hộ Thân** | Dán dưới quầy (nếu có); chặn `-1 Dương Khí` nếu xử lý sai. |
| **Tịnh Quán** | Không dùng lên khách. |

#### Lời thoại chuẩn hóa
- **Intro (`introDialogues`):**
  - `n5_c4_01` — **Cô Giáo Thảo:** "Chào em chủ tiệm. Đêm Rằm sương xuống lạnh quá, áo dài của chị sờn cũ cả rồi... em hóa giúp chị một bộ <b><color=#E8C56E>Quần Áo Giấy</color></b> nhé."
  - `n5_c4_02` — **Cô Giáo Thảo:** "Chị ở trường làng xã bên qua đây, chỉ còn nửa viên phấn trắng này đặt lại làm kỷ niệm."
- **Ép Khai (`epKhaiDialogues`):**
  - `n5_c4_ep` — **Cô Giáo Thảo:** "Khói hương ấm quá em ạ... Chị mất vì bệnh phổi nhiều năm rồi, chẳng phải người dưới bến sông này đâu. Chỉ nghe ngoài kia nhiều người khóc thương lắm..."
- **Tro Gạo (`troGaoReactionDialogues`):**
  - `n5_c4_tg` — **Cô Giáo Thảo:** "Ôi... đừng rắc tro gạo lên chị! Chị không làm hại ai cả, chỉ ghé xin manh áo thôi mà..."
- **Các nhánh Kết quả:**
  - **Giao đúng (`quan_ao_giay`):**
    - `n5_c4_ok` — **Cô Giáo Thảo:** "Áo đẹp và ấm quá, chị cảm ơn em nhiều lắm. Chúc em đêm Rằm này đủ vững lòng giúp những người tội nghiệp ngoài kia."
  - **Giao sai món lễ:**
    - `n5_c4_fail` — **Cô Giáo Thảo:** "Món này không mặc được đâu em ơi... Thôi chị xin phép đi kẻo làm phiền em."
  - **Từ chối / Tiễn khách (Sai):**
    - `n5_c4_ref` — **Cô Giáo Thảo:** "Em không hóa áo cho chị sao... Thôi cũng đành, đêm Rằm chắc em đang rất bận..."
  - **Trấn yểm (Sai):**
    - `n5_c4_exo_01` — **Cô Giáo Thảo:** "Á... đau quá em ơi! Chị chỉ là vong lành qua đường thôi mà, sao em nỡ đốt bùa đánh chị..."
    - `n5_c4_exo_02` — *(Lời dẫn chuyện)*: *Bóng cô giáo tan nhanh trong làn khói buồn; làm tổn thương vong thiện khiến ngọn nến Dương Khí yếu hẳn đi.*

- **Quyết định đúng:** `ServeOffering` (`quan_ao_giay`) | **Thưởng:** `20` HH (+`10` không bùa) | **Phạt sai:** `-1` Dương Khí.

---

### KHÁCH 5 (`n5_05`) — ÔNG TƯ LÁI ĐÒ *(OÁN LINH BẾN CŨ #2/4 — `isNight5FerrySpirit = true`)*
- **File SO đề xuất:** `N5_05_OngTuLaiDo.asset` | **Loại khách:** `FerrySpirit` (`isNight5FerrySpirit = true`, `requiresExposeToLiberate = true`)
- **Ngoại hình (`appearanceNote`):** Ông lão gầy gò lưng còng mặc áo nâu ướt sũng, đầu cúi thấp dưới vành nón rách, hai bàn tay giấu kín trong ống tay áo, giọng khàn đục run rẩy.
- **Vật phẩm trên quầy:** **Khúc gỗ mục gãy nửa** — Mẩu cán mái chèo gỗ đã ngâm nước lâu ngày, lạnh buốt mùi bùn sông.
- **Suy luận & Vạch trần:** Xin mua `Đèn Hoa Đăng & Thẻ Đò` để soi tìm đoạn dây neo bị đứt ngoài Bến Cũ. Khi vạch trần bằng **`Kính Chiếu`**, **`Ép Khai`** hoặc **`Tro Gạo`**, lộ ra **hai bàn tay trầy xước bầm tím vì níu dây neo** — chính là **lão lái đò Bến Cũ năm xưa bị Ông Ba Hào vu oan ở Đêm 4**! Ông bật khóc nức nở vì nỗi oan 15 năm!
- **Manh mối ẩn (`HiddenClueData`):**
  - `clueId`: `n5_05_clue` | `isOnCounterItem`: `false` (hai bàn tay giấu trong ống áo)
  - `clueTitle`: **Hai bàn tay trầy xước bầm tím vì níu dây neo**
  - `clueDescription`: Lòng bàn tay ông hằn sâu vết sợi thừng siết rách tứa máu cũ — bằng chứng ông đã liều mạng níu giữ dây neo cho đến giây phút bị dao cắt đứt phựt, hoàn toàn bị vu oan!
- **Xem lại thoại (Điểm nhấn đối chiếu):** Giả xin Đèn Hoa Đăng & Thẻ Đò tìm dây neo Bến Cũ; khi vạch trần bật khóc giải oan mình không bỏ mặc hành khách mà bị Ba Hào cắt dây -> **Siêu thoát** (hoặc **Từ chối** nếu chưa có Đò).

#### Phản ứng với 6 Lá Bùa
| Lá bùa | Hiệu ứng / Phản ứng |
| :--- | :--- |
| **Kính Chiếu** | **VẠCH TRẦN (`IsExposed = true`)!** Soi lộ *Hai bàn tay trầy xước bầm tím vì níu dây neo*, màn sương ảo tan đi lộ gương mặt lão lái đò già nua đẫm nước mắt! |
| **Soi Bóng** | `FaintSpirit` — "Bóng ông lão trên vách gập lưng xuống như đang dùng hết sức ghì chặt một sợi dây thừng vô hình giữa bão tố!" |
| **Ép Khai** | **VẠCH TRẦN (`IsExposed = true`, `useRevealedPortrait = true`)!** Bật khóc nghẹn ngào giải oan 15 năm: chính Ba Hào vung dao cắt phăng dây neo làm đò trôi vào xoáy! |
| **Tro Gạo** | **VẠCH TRẦN (`troGaoExposesCustomer = true`, `IsExposed = true`, `useRevealedPortrait = true`)!** Màn sương đen quanh ông tan vỡ, ông giơ hai bàn tay rách bầm lên khóc nức nở! |
| **Hộ Thân** | Dán dưới quầy (nếu có); chặn `-1 Dương Khí` nếu xử lý sai. |
| **Tịnh Quán** | Không dùng lên khách. |

#### Lời thoại chuẩn hóa
- **Intro (`introDialogues`):**
  - `n5_c5_01` — **Ông Tư Lái Đò:** "Cậu chủ... bán cho lão một bộ <b><color=#E8C56E>Đèn Hoa Đăng & Thẻ Đò</color></b>. Trời tối quá, lão phải ra Bến Cũ mò lại sợi dây neo bị đứt..."
  - `n5_c5_02` — **Ông Tư Lái Đò:** "Lão không hề bỏ mặc ai trên đò cả... dây thừng đứt nhanh quá, hai tay lão giữ không kịp..."
- **Ép Khai (`epKhaiDialogues`):**
  - `n5_c5_ep_01` — **Ông Tư Lái Đò:** "Hức... cuối cùng cũng có người nghe lão nói thật sao? Mười lăm năm mang tiếng oan cắt dây bỏ khách, dưới đáy sông lão có nhắm mắt nổi đâu!"
  - `n5_c5_ep_02` — **Ông Tư Lái Đò:** "Chính thằng Ba Hào rút dao bấm cứa đứt phựt dây neo khi giằng túi tiền với bố mẹ cậu! Hai tay lão rách toạc vì níu cọc bến mà vẫn bị dòng xoáy nuốt sạch cả đò..."
- **Tro Gạo (`troGaoReactionDialogues`):**
  - `n5_c5_tg_01` — **Ông Tư Lái Đò:** "Khoan đã cậu chủ ơi... nhìn hai bàn tay rách bầm của lão đây này! Lão là ông Tư lái đò năm xưa, không phải ác quỷ hại người đâu..."
  - `n5_c5_tg_02` — *(Lời dẫn chuyện)*: *Vành nón rách tuột xuống, để lộ gương mặt hiền lành đau khổ của lão lái đò Bến Cũ đang run rẩy khóc nghẹn.*
- **Các nhánh Kết quả:**
  - **Siêu thoát (ĐÚNG — Khi đã vạch trần & có Chiếc Đò Siêu Thoát):**
    - `n5_c5_lib_01` — **Ông Tư Lái Đò:** "Cậu tin lão rồi sao... Lại còn đóng sẵn chiếc đò sáng ấm thế này nữa! Để lão ngồi mũi đò cầm lái, đưa bà con chuyến năm xưa về bến bình yên nhé!"
    - `n5_c5_lib_02` — *(Lời dẫn chuyện)*: *Tiếng khánh ngân vang trong trẻo. Ông Tư cúi đầu mỉm cười thanh thản rồi hóa thành một đốm sáng vàng ấm đậu ngay đầu mũi Chiếc Đò Siêu Thoát.*
  - **Từ chối / Tiễn khách (Khi chưa có Đò Siêu Thoát — lặng lẽ rời đi không mất Dương Khí; hoặc bỏ sót khi đã có Đò):**
    - `n5_c5_ref_01` — **Ông Tư Lái Đò:** "Thôi cũng đành... chưa tới lượt qua sông thì lão lại ra bến cũ chờ thêm mùa mưa nữa vậy..."
    - `n5_c5_ref_02` — *(Lời dẫn chuyện)*: *Ông lão cúi đầu lủi thủi khuất vào màn sương trắng, để lại tiếng thở dài nặng nề ngoài bến sông.*
  - **Giao sai món lễ (SAI — `-1 Dương Khí`):**
    - `n5_c5_fail_01` — **Ông Tư Lái Đò:** "Hức... thứ vàng mã thường này không rửa nổi nỗi oan mười lăm năm của lão đâu cậu ơi..."
    - `n5_c5_fail_02` — *(Lời dẫn chuyện)*: *Nỗi uất ức dâng lên như luồng gió lạnh táp qua mặt quầy khiến ngọn nến Dương Khí leo lét đi một nhịp.*
  - **Trấn yểm (SAI — làm tổn thương Oán linh, `-1 Dương Khí`):**
    - `n5_c5_exo_01` — **Ông Tư Lái Đò:** "Á... đau quá! Đến cháu ông cụ tiệm Ngã Ba cũng nghĩ lão là kẻ ác mà đánh đuổi sao?!"
    - `n5_c5_exo_02` — *(Lời dẫn chuyện)*: *Dáng ông Tư tan biến trong tiếng nấc uất nghẹn; lá bùa dùng nhầm lên người chết oan làm Dương Khí hao hụt.*

- **Quyết định đúng:** `Liberate` | **Thưởng:** `35` HH (+`0` không bùa) | **Phạt sai:** `-1` Dương Khí.
- **Mở khóa Sổ Hóa Vàng:** `Ledger_14_GiaiOanLaiDo.asset` (`journal_n5_boatman_cleared`).

---

### KHÁCH 6 (`n5_06`) — ANH HẢI *(Khách đi lễ đêm Rằm)*
- **File SO đề xuất:** `N5_06_AnhHai.asset` | **Loại khách:** `LivingNormal` (Red Herring thức đêm mắt đỏ ướt sương)
- **Ngoại hình (`appearanceNote`):** Người đàn ông tầm ba lăm mặc áo khoác tối màu ẩm sương đêm, mắt đỏ ngầu mệt mỏi vì thức trắng lái xe đường dài, giọng hơi trầm khàn.
- **Vật phẩm trên quầy:** **Tờ tiền mới ấm & chùm chìa khóa ô tô** — Chìa khóa xe hiện đại có móc da khô ráo, tiền giấy ấm hơi tay.
- **Suy luận không cần bùa:** Tuy mắt đỏ, áo tối màu ẩm sương giữa Đêm Rằm rất dễ gây giật mình, nhưng có chìa khóa ô tô, tiền ấm, hơi thở đều và nhu cầu mua `Ngựa & Hình Nhân Giấy` cúng tạ lễ/giải hạn đường xa cho bố mới ốm dậy -> 100% người sống!
- **Manh mối ẩn (`HiddenClueData`):**
  - `clueId`: `n5_06_clue` | `isOnCounterItem`: `false` (nhét lộ mép ví da)
  - `clueTitle`: **Vé trạm thu phí cao tốc đêm 15/7**
  - `clueDescription`: Tờ hóa đơn trạm thu phí in giờ rạng sáng 15/7 — hoàn toàn là người sống vừa chạy xe từ tỉnh xa về quê kịp Rằm.
- **Xem lại thoại (Điểm nhấn đối chiếu):** Người sống lái xe đường dài về quê kịp Rằm, có chìa khóa ô tô và tiền ấm, xin Ngựa & Hình Nhân Giấy cúng tạ lễ bình an.

#### Phản ứng với 6 Lá Bùa
| Lá bùa | Hiệu ứng / Phản ứng |
| :--- | :--- |
| **Kính Chiếu** | Soi lộ *Vé trạm thu phí cao tốc đêm 15/7* — hóa giải ngay nghi ngờ Red Herring. |
| **Soi Bóng** | `Normal` — "Bóng người đàn ông vai rộng đổ đậm và rõ nét lên vách tiệm." |
| **Ép Khai** | Ngáp dài thú nhận phải chạy xe xuyên đêm từ công trường về kẻo bố ở nhà giận vì quên cúng Rằm (`useRevealedPortrait = false`). |
| **Tro Gạo** | `troGaoExposesCustomer = false`, `troGaoScaresCustomer = true` (**-10 HH**) — Giật mình phủi vai áo, cau mày khó chịu. |
| **Hộ Thân** | Dán dưới quầy (nếu có); chặn `-1 Dương Khí` nếu xử lý sai. |
| **Tịnh Quán** | Không dùng lên khách. |

#### Lời thoại chuẩn hóa
- **Intro (`introDialogues`):**
  - `n5_c6_01` — **Anh Hải:** "Chào chú em, anh chạy xe suốt đêm từ trên tỉnh về kịp sáng Rằm nên mắt đỏ ngầu cả rồi."
  - `n5_c6_02` — **Anh Hải:** "Bố anh mới ốm dậy, sáng nay nhà làm mâm tạ lễ cầu bình an. Chú gói giúp anh một bộ <b><color=#E8C56E>Ngựa & Hình Nhân Giấy</color></b> nhé."
- **Ép Khai (`epKhaiDialogues`):**
  - `n5_c6_ep` — **Anh Hải:** "Ủa mùi nhang gì tỉnh cả ngủ... Thật ra anh bận công trình suýt quên mất Rằm tháng Bảy, sợ cụ ở nhà trách nên phi xe xuyên đêm về mua lễ cho kịp sáng chứ chẳng có chuyện gì mờ ám đâu."
- **Tro Gạo (`troGaoReactionDialogues`):**
  - `n5_c6_tg` — **Anh Hải:** "Này chú em! Anh thức trắng đêm lái xe về đã mệt rũ rồi, sao chú lại vãi tro gạo lên người khách thế?!"
- **Các nhánh Kết quả:**
  - **Giao đúng (`ngua_nha_giay`):**
    - `n5_c6_ok` — **Anh Hải:** "Cảm ơn chú em nhé. Sương ngoài bờ sông đêm Rằm dày trắng xóa, chú trông tiệm một mình giữ sức khỏe đấy."
  - **Giao sai món lễ:**
    - `n5_c6_fail` — **Anh Hải:** "Khoan, cái này đâu phải bộ ngựa hình nhân đâu chú em? Thôi để sáng ra anh chạy lên thị trấn mua vậy..."
  - **Từ chối / Tiễn khách (Sai):**
    - `n5_c6_ref` — **Anh Hải:** "Ủa không bán à chú em? Lạ thật, đèn sáng trưng mà khách vào mua lại lắc đầu..."
  - **Trấn yểm (Sai):**
    - `n5_c6_exo_01` — **Anh Hải:** "Này! Đốt bùa dí vào người sống giữa đêm thế này là sao hả?! Điên thật rồi!"
    - `n5_c6_exo_02` — *(Lời dẫn chuyện)*: *Anh Hải giận dữ bước thẳng ra xe phóng đi; lá bùa dùng nhầm lên người dương phản ngược khói lạnh làm tôi nhói ngực.*

- **Quyết định đúng:** `ServeOffering` (`ngua_nha_giay`) | **Thưởng:** `20` HH (+`10` không bùa) | **Phạt sai:** `-1` Dương Khí.

---

### KHÁCH 7 (`n5_07`) — KẺ ĐEO ĐÁ CỔ *(Ác linh sông nước thật sự #1)*
- **File SO đề xuất:** `N5_07_KeDeoDaCo.asset` | **Loại khách:** `EvilSpirit`
- **Ngoại hình (`appearanceNote`):** Gã đàn ông vạm vỡ mặc áo cộc ướt sũng rỏ nước lạnh, cổ quấn khăn vải sẫm nặng trĩu kéo cúi đầu xuống, mắt lồi đục nhìn chằm chằm vào ngọn đèn dầu.
- **Vật phẩm trên quầy:** **Viên sỏi sông đen & đồng xu mốc** — Viên sỏi nặng trĩu dính rêu bùn hôi nồng đặt cộp xuống mặt gỗ.
- **Suy luận & Phân biệt với Oán linh Bến Cũ:** Trông cũng là hồn chết nước giống Oán linh, **NHƯNG** khi soi hoặc vạch trần, hắn **KHÔNG hề than khóc** và không phải nạn nhân chuyến đò 15 năm trước — hắn lộ rõ sát ý hung tợn muốn kéo An xuống vực nước! -> **PHẢI `Trấn yểm` hoặc `Từ chối`!**
- **Manh mối ẩn (`HiddenClueData`):**
  - `clueId`: `n5_07_clue` | `isOnCounterItem`: `false` (sau lớp khăn vải quấn cổ)
  - `clueTitle`: **Dây thừng buộc tảng đá & nanh cười sát ý**
  - `clueDescription`: Dưới khăn cổ là đoạn thừng mục buộc tảng đá nặng; khóe miệng hắn nhếch lên đầy ác ý chứ không hề đau buồn — đây là Ác linh đáy sông dữ tợn, không phải Oán linh Bến Cũ!
- **Xem lại thoại (Điểm nhấn đối chiếu):** Giả xin Đèn Hoa Đăng & Thẻ Đò, nhưng giọng gầm gừ đầy đe dọa; vạch trần ra lộ rõ ác linh đáy sông muốn kéo người thế mạng -> Trấn yểm / Từ chối.

#### Phản ứng với 6 Lá Bùa
| Lá bùa | Hiệu ứng / Phản ứng |
| :--- | :--- |
| **Kính Chiếu** | Soi lộ *Dây thừng buộc tảng đá & nanh cười sát ý*, chuyển chân dung lộ nguyên hình hung dữ. |
| **Soi Bóng** | `DistortedOrNone` — "Trên vách gỗ hiện ra một bóng đen khổng lồ há rộng miệng, hai tay dài ngoẵng định chụp thẳng vào ngọn đèn dầu!" |
| **Ép Khai** | Gầm lên dữ tợn thừa nhận không quen biết gì chuyến đò 15 năm trước, chỉ là ma đói dưới vực sâu lợi dụng Đêm Rằm lên đòi mạng người sống (`useRevealedPortrait = true`). |
| **Tro Gạo** | `troGaoExposesCustomer = true`, `troGaoScaresCustomer = false` — Khăn cổ bốc khói đen kịt, hắn rít lên lộ đôi mắt đỏ vằn đầy sát ý (`useRevealedPortrait = true`). |
| **Hộ Thân** | Dán dưới quầy (nếu có); chặn `-1 Dương Khí` nếu lỡ giao lễ. |
| **Tịnh Quán** | Không dùng lên khách. |

#### Lời thoại chuẩn hóa
- **Intro (`introDialogues`):**
  - `n5_c7_01` — **Kẻ Đeo Đá Cổ:** "Khò... khè... Đêm Rằm rồi, đưa ta một bộ <b><color=#E8C56E>Đèn Hoa Đăng & Thẻ Đò</color></b> mau lên!"
  - `n5_c7_02` — **Kẻ Đeo Đá Cổ:** "Đáy vực sâu tối quá, ta cần kẻ cầm đèn bước xuống sông cùng ta cho nhẹ cái cổ nặng trĩu này..."
- **Ép Khai (`epKhaiDialogues`):**
  - `n5_c7_ep` — **Kẻ Đeo Đá Cổ:** "Gừ... thứ hương chết tiệt đốt rát họng ta rồi! Chuyến đò nào?! Ta chẳng quen biết lũ oan hồn trên Bến Cũ — ta là ma vực sâu, đêm Rằm mở cửa thì ta lên đòi mạng mày thôi!"
- **Tro Gạo (`troGaoReactionDialogues`):**
  - `n5_c7_tg` — **Kẻ Đeo Đá Cổ:** "Áaa!! Tro gạo bỏng rát cổ ta rồi! Thằng ranh con, ta sẽ kéo mày xuống vực!"
- **Các nhánh Kết quả:**
  - **Giao đúng món lễ:** *(Không áp dụng — ác linh không được giao lễ).*
  - **Giao sai món lễ:**
    - `n5_c7_fail_01` — **Kẻ Đeo Đá Cổ:** "Khà khà... thò tay ra rồi nhé, xuống vực gánh đá thay ta đi!"
    - `n5_c7_fail_02` — *(Lời dẫn chuyện)*: *Bàn tay sưng nặng lạnh buốt chụp thẳng vào vai tôi kéo giật mạnh, luồng âm khí đen đặc tràn vào tiệm.*
  - **Từ chối / Tiễn khách (ĐÚNG):**
    - `n5_c7_ref_01` — **Kẻ Đeo Đá Cổ:** "Hừ... không mở cửa sao? Mấy đứa khóc lóc ngoài Bến Cũ còn đứng chật ngõ kia kìa, xem mày chịu nổi tới sáng không..."
    - `n5_c7_ref_02` — *(Lời dẫn chuyện)*: *Bóng đen nặng nề kéo lê tiếng đá cào trên nền đất rồi chìm vào làn sương dày.*
  - **Trấn yểm (ĐÚNG):**
    - `n5_c7_exo_01` — **Kẻ Đeo Đá Cổ:** "Áaa!! Lửa bùa thiêu đứt cả dây đá trên cổ ta rồi!!"
    - `n5_c7_exo_02` — *(Lời dẫn chuyện)*: *Ánh lửa đỏ son bùng lên đánh bật gã ác linh ra khỏi hiên, tiếng gầm đục vỡ tan giữa màn sương Đêm Rằm.*

- **Quyết định đúng:** `Exorcise` hoặc `Refuse` | **Thưởng:** `30` HH (+`10` không bùa) | **Phạt sai:** `-1` Dương Khí.

---

### KHÁCH 8 (`n5_08`) — NGƯỜI ĐÀN ÔNG ÁO MƯA CŨ *(OÁN LINH BẾN CŨ #3/4 — BỐ RUỘT CỦA AN)*
- **File SO đề xuất:** `N5_08_BoCuaAn.asset` | **Loại khách:** `FerrySpirit` (`isNight5FerrySpirit = true`, `requiresExposeToLiberate = true`)
- **Ngoại hình (`appearanceNote`):** Người đàn ông dáng cao gầy mặc chiếc áo mưa sẫm đã rách vai, gương mặt chìm nửa trong sương lạnh, ánh mắt nhìn tôi lâu một cách kỳ lạ đầy xót xa mà không nói nên lời.
- **Vật phẩm trên quầy:** **Chiếc lược sừng nhỏ & xấp tiền ẩm lạnh** — Chiếc lược sừng cũ khắc một chữ "An" mờ nhạt ở góc, đặt cạnh mấy tờ tiền cũ lạnh buốt.
- **Suy luận & Vạch trần (CAO TRÀO CẢM XÚC #1):** Bề ngoài xin mua `Ngựa & Hình Nhân Giấy` cầu bình an cho đứa con nhỏ ở nhà. Khi vạch trần bằng **`Kính Chiếu`**, **`Ép Khai`** hoặc **`Tro Gạo`**, lộ ra **tấm ảnh gia đình ố nước trong túi áo ngực** — chụp đôi vợ chồng trẻ ôm cậu bé An với ông nội trước hiên tiệm Ngã Ba! Ông nhận ra An, vỡ òa bật khóc nhớ khoảnh khắc đẩy An vào mép bờ đêm bão 15 năm trước, và nhắn An rằng **mẹ vẫn còn đi tìm An ngoài bến**!
- **Manh mối ẩn (`HiddenClueData`):**
  - `clueId`: `n5_08_clue` | `isOnCounterItem`: `false` (trong túi áo ngực bên trái)
  - `clueTitle`: **Tấm ảnh gia đình ố nước trước hiên tiệm Ngã Ba**
  - `clueDescription`: Bức ảnh cũ nhòe nước chụp ông nội, người đàn ông này và một người phụ nữ hiền hậu đang bế tôi lúc nhỏ xíu — đây chính là bố ruột của tôi, người đã tử nạn trên chuyến đò 15 năm trước!
- **Xem lại thoại (Điểm nhấn đối chiếu):** Xin Ngựa & Hình Nhân Giấy cầu bình an cho con nhỏ; khi vạch trần lộ tấm ảnh gia đình và bật khóc nhận ra An -> **Siêu thoát** bằng Chiếc Đò Siêu Thoát (hoặc **Từ chối** nếu chưa có Đò).

#### Phản ứng với 6 Lá Bùa
| Lá bùa | Hiệu ứng / Phản ứng |
| :--- | :--- |
| **Kính Chiếu** | **VẠCH TRẦN (`IsExposed = true`)!** Soi lộ *Tấm ảnh gia đình ố nước trước hiên tiệm Ngã Ba*, lớp sương trước mặt ông tan biến để lộ ánh mắt ấm áp đẫm lệ của bố An! |
| **Soi Bóng** | `FaintSpirit` — "Bóng trên vách hơi nhòe nước, nhưng giang rộng hai cánh tay về phía trước như đang cố che chở đẩy một đứa bé lên bờ!" |
| **Ép Khai** | **VẠCH TRẦN (`IsExposed = true`, `useRevealedPortrait = true`)!** Sững người bật khóc khi nhìn rõ gương mặt An, kể khoảnh khắc bị Ba Hào xô xuống xoáy chỉ kịp dùng chút sức cuối cùng đẩy An về phía bờ cho ông nội vớt lên! |
| **Tro Gạo** | **VẠCH TRẦN (`troGaoExposesCustomer = true`, `IsExposed = true`, `useRevealedPortrait = true`)!** Màn sương quanh ông tan ra, ông không hề giận mà run rẩy gọi tên An trong nước mắt! |
| **Hộ Thân** | Dán dưới quầy (nếu có); chặn `-1 Dương Khí` nếu xử lý sai. |
| **Tịnh Quán** | Không dùng lên khách. |

#### Lời thoại chuẩn hóa
- **Intro (`introDialogues`):**
  - `n5_c8_01` — **Người Đàn Ông Áo Mưa Cũ:** "Cậu chủ... nhìn cậu quen lắm, mắt giống hệt vợ tôi hồi trẻ. Bán cho tôi bộ <b><color=#E8C56E>Ngựa & Hình Nhân Giấy</color></b> về cầu bình an cho thằng bé con tôi ở nhà..."
  - `n5_c8_02` — **Người Đàn Ông Áo Mưa Cũ:** "Đêm bão lớn quá, tôi chỉ kịp đẩy con vào sát mép nước rồi tối sầm mắt lại... chẳng biết ông nội nó có kịp chạy ra bế nó lên không..."
- **Ép Khai (`epKhaiDialogues`):**
  - `n5_c8_ep_01` — **Người Đàn Ông Áo Mưa Cũ:** "An... là An phải không con?! Mười lăm năm rồi, con trai của bố lớn từng này rồi sao?!"
  - `n5_c8_ep_02` — **Người Đàn Ông Áo Mưa Cũ:** "Đêm ấy thằng Ba Hào giật túi tiền chợ rồi cắt dây xô bố mẹ xuống xoáy... Bố chỉ kịp đẩy con về phía mép bờ. Nghe nói ông nội đã cứu được con thật rồi, bố mừng rơi nước mắt con ơi..."
- **Tro Gạo (`troGaoReactionDialogues`):**
  - `n5_c8_tg_01` — **Người Đàn Ông Áo Mưa Cũ:** "Đừng sợ bố, An ơi... Màn sương tan rồi, con nhìn kỹ xem... bố chỉ muốn biết con còn bình an hay không thôi..."
  - `n5_c8_tg_02` — *(Lời dẫn chuyện)*: *Lớp sương lạnh tan hẳn, để lộ gương mặt gầy gò hiền hậu hằn nét giống tôi đến lạ kỳ; đôi mắt ông ngập nước nhìn con trai đầy thương xót.*
- **Các nhánh Kết quả:**
  - **Siêu thoát (ĐÚNG — Khi đã vạch trần & có Chiếc Đò Siêu Thoát):**
    - `n5_c8_lib_01` — **Người Đàn Ông Áo Mưa Cũ:** "Con tự tay làm lễ đưa bố qua sông sao An... Con trai bố trưởng thành thật rồi. Mẹ con vẫn còn quanh quẩn ngoài bến đi tìm con đấy, con đón mẹ lên đi cùng bố nhé..."
    - `n5_c8_lib_02` — *(Lời dẫn chuyện)*: *Tiếng chuông gió ngân dài êm ái. Bố tôi khẽ đặt tay lên mạn bàn như muốn xoa đầu con, rồi hóa thành một đốm sáng vàng ấm áp đáp xuống Chiếc Đò Siêu Thoát.*
  - **Từ chối / Tiễn khách (Khi chưa có Đò Siêu Thoát — lặng lẽ rời đi không mất Dương Khí; hoặc bỏ sót khi đã có Đò):**
    - `n5_c8_ref_01` — **Người Đàn Ông Áo Mưa Cũ:** "Không sao đâu con... thấy con bình an mạnh khỏe đứng trông tiệm ông nội thế này, bố cũng yên lòng lắm rồi. Bố ra bến chờ mẹ con nhé..."
    - `n5_c8_ref_02` — *(Lời dẫn chuyện)*: *Ông ngoái nhìn tôi thêm một lần cuối trong nước mắt rồi tan dần vào màn sương trắng ngoài ngõ.*
  - **Giao sai món lễ (SAI — `-1 Dương Khí`):**
    - `n5_c8_fail_01` — **Người Đàn Ông Áo Mưa Cũ:** "Con chưa nhận ra bố sao An... Giấy tiền này không đưa bố qua bờ được đâu con ơi..."
    - `n5_c8_fail_02` — *(Lời dẫn chuyện)*: *Nỗi xót xa nặng trĩu tràn qua khung cửa khiến ngọn nến Dương Khí chao đảo yếu đi.*
  - **Trấn yểm (SAI — làm tổn thương Oán linh, `-1 Dương Khí`):**
    - `n5_c8_exo_01` — **Người Đàn Ông Áo Mưa Cũ:** "Á... An ơi, bố không hại con đâu... sao con lại đánh đuổi bố..."
    - `n5_c8_exo_02` — *(Lời dẫn chuyện)*: *Tấm ảnh gia đình ố nước rơi khỏi áo rồi hóa thành tro lạnh; lòng tôi nhói thắt khi ngọn nến Dương Khí sụt mạnh.*

- **Quyết định đúng:** `Liberate` | **Thưởng:** `40` HH (+`0` không bùa) | **Phạt sai:** `-1` Dương Khí.

---

### KHÁCH 9 (`n5_09`) — BÓNG RÊU QUẤN MẶT *(Ác linh thật sự #2 — Bẫy giả khóc trước Mẹ An!)*
- **File SO đề xuất:** `N5_09_BongReuQuanMat.asset` | **Loại khách:** `EvilSpirit`
- **Ngoại hình (`appearanceNote`):** Bóng người khoác áo sẫm che khăn ướt ngang nửa mặt, vai run lên thút thít nghe y hệt tiếng người khóc thương tâm.
- **Vật phẩm trên quầy:** **Khăn tay ướt bọc tiền mốc** — Tấm khăn ẩm sũng mùi rong thối bọc mấy tờ tiền mốc đen lạnh buốt.
- **Suy luận & Cú lừa Đêm 5:** Bẫy cực tinh vi đặt ngay giữa Bố An (#8) và Mẹ An (#10)! Hắn giả vờ thút thít nhắc chuyện chìm đò xin `Quần Áo Giấy` để lừa người chơi thương tình — **NHƯNG** khi vạch trần bằng `Kính Chiếu`, `Ép Khai` hoặc `Tro Gạo`, khăn rơi xuống lộ **nụ cười rách mép đầy bùn đen** và tiếng cười điên dại muốn nuốt sống ngọn đèn trên quầy! -> **PHẢI `Trấn yểm` hoặc `Từ chối`!**
- **Manh mối ẩn (`HiddenClueData`):**
  - `clueId`: `n5_09_clue` | `isOnCounterItem`: `false` (sau lớp khăn ướt che miệng)
  - `clueTitle`: **Nụ cười rách mép đầy bùn đen**
  - `clueDescription`: Đằng sau tiếng thút thít giả tạo là khuôn miệng ngoác rộng đầy bùn đen đang cười nham hiểm — một Ác linh giả dạng nạn nhân để lừa lòng thương của tôi!
- **Xem lại thoại (Điểm nhấn đối chiếu):** Giả vờ khóc lóc giống Oán linh, nhưng khi vạch trần lộ rõ nụ cười ác ý đầy bùn đen -> Trấn yểm / Từ chối.

#### Phản ứng với 6 Lá Bùa
| Lá bùa | Hiệu ứng / Phản ứng |
| :--- | :--- |
| **Kính Chiếu** | Soi lộ *Nụ cười rách mép đầy bùn đen*, chân dung lập tức chuyển nguyên hình ghê rợn! |
| **Soi Bóng** | `DistortedOrNone` — "Trên vách không phải bóng người khóc, mà là một cái đầu phình to với khuôn miệng ngoác rộng đang cười!" |
| **Ép Khai** | Vỡ òa tiếng cười khàn điên dại thú nhận thấy mấy oan hồn kia được thương tình nên giả tiếng khóc tới lừa An mở cửa (`useRevealedPortrait = true`). |
| **Tro Gạo** | `troGaoExposesCustomer = true`, `troGaoScaresCustomer = false` — Khăn ướt bốc khói khét rơi xuống lộ ngay nụ cười rách mép đen kịt (`useRevealedPortrait = true`). |
| **Hộ Thân** | Dán dưới quầy (nếu có); chặn `-1 Dương Khí` nếu lỡ giao lễ. |
| **Tịnh Quán** | Không dùng lên khách. |

#### Lời thoại chuẩn hóa
- **Intro (`introDialogues`):**
  - `n5_c9_01` — **Bóng Rêu Quấn Mặt:** "Hức... hức... cậu chủ ơi thương tôi với, dưới nước lạnh quá... bán cho tôi một bộ <b><color=#E8C56E>Quần Áo Giấy</color></b> đi..."
  - `n5_c9_02` — **Bóng Rêu Quấn Mặt:** "Tôi cũng chết oan đêm bão mà... cậu lại gần mở cửa đưa tận tay cho tôi một chút đi, tôi run không bước nổi..."
- **Ép Khai (`epKhaiDialogues`):**
  - `n5_c9_ep` — **Bóng Rêu Quấn Mặt:** "Khà khà khà... khói hương làm rách khăn của ta rồi! Chết oan cái nỗi gì?! Thấy mày mềm lòng với lũ trên đò nên ta giả tiếng khóc xem mày có ngu ngốc mở cửa cho ta ăn sống không thôi!"
- **Tro Gạo (`troGaoReactionDialogues`):**
  - `n5_c9_tg` — **Bóng Rêu Quấn Mặt:** "Hí hí... áaa! Tro gạo cháy bỏng mồm ta rồi! Thằng ranh con tỉnh táo gớm!"
- **Các nhánh Kết quả:**
  - **Giao đúng món lễ:** *(Không áp dụng — ác linh không được giao lễ).*
  - **Giao sai món lễ:**
    - `n5_c9_fail_01` — **Bóng Rêu Quấn Mặt:** "Khà khà... tin tiếng khóc giả của ta rồi nhé! Đưa tay đây nào!"
    - `n5_c9_fail_02` — *(Lời dẫn chuyện)*: *Mớ rong rêu đen đặc từ ống tay áo quật mạnh qua quầy, hơi lạnh buốt giá rút đi một phần Dương Khí.*
  - **Từ chối / Tiễn khách (ĐÚNG):**
    - `n5_c9_ref_01` — **Bóng Rêu Quấn Mặt:** "Hừ... chẳng lừa nổi mày sao. Thôi ta lui đây, nhường chỗ cho người đàn bà cuối cùng đang khóc ngoài ngõ kia kìa..."
    - `n5_c9_ref_02` — *(Lời dẫn chuyện)*: *Tiếng cười khàn tắt lịm khi bóng đen trượt biến vào làn sương rằm.*
  - **Trấn yểm (ĐÚNG):**
    - `n5_c9_exo_01` — **Bóng Rêu Quấn Mặt:** "Áaa!! Khói bùa thiêu sạch lớp rêu của ta rồi!!"
    - `n5_c9_exo_02` — *(Lời dẫn chuyện)*: *Ánh lửa đỏ son quét tan bóng quái dị ngoài hiên; không gian bỗng lắng dịu lạ thường khi tiếng bước chân cuối cùng khe khẽ tiến lại gần ô cửa.*

- **Quyết định đúng:** `Exorcise` hoặc `Refuse` | **Thưởng:** `30` HH (+`10` không bùa) | **Phạt sai:** `-1` Dương Khí.

---

### KHÁCH 10 (`n5_10`) — NGƯỜI PHỤ NỮ TÌM CON *(OÁN LINH BẾN CŨ #4/4 — MẸ RUỘT CỦA AN — Linh hồn duy nhất Đ5 nhắc thoáng góc bàn)*
- **File SO đề xuất:** `N5_10_MeCuaAn.asset` | **Loại khách:** `FerrySpirit` (`isNight5FerrySpirit = true`, `requiresExposeToLiberate = true`)
- **Ngoại hình (`appearanceNote`):** Người phụ nữ dáng mảnh mặc áo cánh phai màu ướt sương đêm, đôi mắt buồn rười rượi ngập nước nhưng toát lên vẻ dịu dàng sâu thẳm. Bà khẽ đặt bàn tay gầy lên mép quầy, ngón tay nắm chặt một sợi dây bạc đã đứt mất mặt dây chuyền.
- **Vật phẩm trên quầy:** **Sợi dây bạc đứt khoen** — Sợi dây chuyền bạc cũ lạnh buốt đã đứt phần mặt khóa, tỏa cảm giác thân thuộc đến nhói lòng.
- **Suy luận & Vạch trần (ĐỈNH CAO CẢM XÚC TOÀN BỘ GAME):**
  - Bà khẽ xin `Tiền Vàng & Nhang Đèn` để khấn xin trời đất cho tìm thấy đứa con trai nhỏ thất lạc đêm bão.
  - Khi vạch trần bằng **`Kính Chiếu`**, **`Ép Khai`** hoặc **`Tro Gạo`**, lớp sương lạnh cuối cùng tan sạch — gương mặt dịu hiền giống An như tạc hiện rõ dưới ánh đèn dầu! Bà òa khóc gọi tên **An**, mọi ký ức tuổi thơ bị phong ấn trong An khẽ ùa về ấm áp!
  - Là **linh hồn duy nhất Đêm 5** thoáng cảm nhận *"hơi ấm thân thuộc đến lạ từ góc bàn tiệm ông nội"* sau khi được An mời lên **Chiếc Đò Siêu Thoát** (giữ trọn quy tắc lore: không gọi tên bí mật hay công dụng!).
- **Manh mối ẩn (`HiddenClueData`):**
  - `clueId`: `n5_10_clue` | `isOnCounterItem`: `true` (trên sợi dây bạc đứt khoen đặt trên quầy)
  - `clueTitle`: **Sợi dây bạc đứt khoen & gương mặt dịu hiền của mẹ**
  - `clueDescription`: Mối khoen đứt trên sợi dây bạc cũ cùng dáng nét dịu hiền hiện rõ sau lớp sương — trước mặt tôi chính là mẹ ruột đã đi tìm con suốt mười lăm năm qua!
- **Xem lại thoại (Điểm nhấn đối chiếu):** Đặt sợi dây bạc đứt khoen lên quầy, xin Tiền Vàng & Nhang Đèn khấn tìm con trai thất lạc đêm bão -> Vạch trần bằng `Kính Chiếu` / `Ép Khai` / `Tro Gạo` rồi chọn **Siêu thoát** (hoặc **Từ chối** nếu chưa có Đò).

#### Phản ứng với 6 Lá Bùa
| Lá bùa | Hiệu ứng / Phản ứng |
| :--- | :--- |
| **Kính Chiếu** | **VẠCH TRẦN (`IsExposed = true`)!** Soi lộ *Sợi dây bạc đứt khoen & gương mặt dịu hiền của mẹ*, màn sương tan hẳn lộ gương mặt hiền hậu ngập nước mắt của mẹ tôi! |
| **Soi Bóng** | `FaintSpirit` — "Bóng trên vách chập chờn trong làn sương, đôi tay khum lại trước ngực như đang ôm ấp một đứa trẻ nhỏ trong cơn bão!" |
| **Ép Khai** | **VẠCH TRẦN (`IsExposed = true`, `useRevealedPortrait = true`)!** Màn sương tan biến, bà òa khóc gọi tên An, mừng rỡ vì con trai đã sống sót lớn khôn suốt mười lăm năm qua! |
| **Tro Gạo** | **VẠCH TRẦN (`troGaoExposesCustomer = true`, `IsExposed = true`, `useRevealedPortrait = true`)!** Sương mù tách ra hai bên, bà rưng rưng nhìn An mỉm cười hiền hậu giữa hai hàng nước mắt! |
| **Hộ Thân** | Dán dưới quầy (nếu có); chặn `-1 Dương Khí` nếu xử lý sai. |
| **Tịnh Quán** | Không dùng lên khách. |

#### Lời thoại chuẩn hóa
- **Intro (`introDialogues`):**
  - `n5_c10_01` — **Người Phụ Nữ Tìm Con:** "Cháu ơi... bán giúp cô một xấp <b><color=#E8C56E>Tiền Vàng & Nhang Đèn</color></b> nhé. Mười lăm năm rồi, đêm Rằm nào cô cũng đi dọc Bến Cũ thắp hương khấn tìm thằng bé nhà cô..."
  - `n5_c10_02` — **Người Phụ Nữ Tìm Con:** "Lúc đò lật, mặt dây chuyền của cô bị giật đứt mất rồi, chỉ còn mỗi sợi dây bạc này... Sao đứng trước tiệm nhà cháu, lòng cô bỗng thấy ấm và quen quá..."
- **Ép Khai (`epKhaiDialogues`):**
  - `n5_c10_ep_01` — **Người Phụ Nữ Tìm Con:** "An ơi... con trai của mẹ! Mẹ nhìn ra con rồi... đúng là đôi mắt ấy, nốt ruồi nhỏ nơi đuôi mày ấy!"
  - `n5_c10_ep_02` — **Người Phụ Nữ Tìm Con:** "Hức... suốt mười lăm năm mẹ cứ đi dọc bờ sương gọi tên con, chỉ sợ con bị nước lạnh cuốn đi mất... Thấy con lớn khôn bình an thế này, mẹ chẳng còn gì hối tiếc nữa rồi con ơi..."
- **Tro Gạo (`troGaoReactionDialogues`):**
  - `n5_c10_tg_01` — **Người Phụ Nữ Tìm Con:** "An... là con thật rồi phải không? Đừng khóc con ơi, mẹ ở ngay đây... mẹ tìm thấy con rồi..."
  - `n5_c10_tg_02` — *(Lời dẫn chuyện)*: *Làn sương lạnh cuối cùng tan hẳn; gương mặt dịu hiền giống tôi như tạc sáng lên ấm áp dưới ánh đèn dầu, nước mắt bà lăn dài nhưng khóe môi ánh lên nụ cười mãn nguyện.*
- **Các nhánh Kết quả:**
  - **Siêu thoát (ĐÚNG — Khi đã vạch trần & có Chiếc Đò Siêu Thoát):**
    - `n5_c10_lib_01` — **Người Phụ Nữ Tìm Con:** "Góc bàn tiệm ông nội tỏa ra hơi ấm thân thuộc đến lạ... Bố con đang đợi mẹ trên kia rồi phải không An? Con ở lại sống thật vui, thật bình an thay cả phần bố mẹ và ông nội nhé..."
    - `n5_c10_lib_02` — *(Lời dẫn chuyện)*: *Tiếng khánh trong trẻo ngân vang khắp ngõ nhỏ. Mẹ tôi mỉm cười vẫy tay chào rồi hóa thành một đốm sáng vàng rực rỡ nhẹ nhàng đáp xuống Chiếc Đò Siêu Thoát.*
  - **Từ chối / Tiễn khách (Khi chưa có Đò Siêu Thoát — lặng lẽ rời đi không mất Dương Khí; hoặc bỏ sót khi đã có Đò):**
    - `n5_c10_ref_01` — **Người Phụ Nữ Tìm Con:** "Gặp được con một lần thế này mẹ đã mãn nguyện lắm rồi, An ạ... Trời sắp sáng rồi, mẹ phải về lại bờ sương thôi. Con giữ gìn sức khỏe nhé..."
    - `n5_c10_ref_02` — *(Lời dẫn chuyện)*: *Bà khẽ mỉm cười trong nước mắt, bóng dáng mờ dần vào sương trắng sáng 16/7, để lại sợi dây bạc lạnh ngắt trên mặt gỗ.*
  - **Giao sai món lễ (SAI — `-1 Dương Khí`):**
    - `n5_c10_fail_01` — **Người Phụ Nữ Tìm Con:** "An ơi, con vẫn chưa nhớ ra mẹ sao... Hương giấy thường không nối lại được sợi dây đứt này đâu con..."
    - `n5_c10_fail_02` — *(Lời dẫn chuyện)*: *Tiếng nấc nghẹn ngào tan trong gió lạnh, ngọn nến Dương Khí chao đảo yếu đi một nhịp.*
  - **Trấn yểm (SAI — làm tổn thương Oán linh, `-1 Dương Khí`):**
    - `n5_c10_exo_01` — **Người Phụ Nữ Tìm Con:** "Á... An ơi, mẹ là mẹ của con mà... sao con lại xua đuổi mẹ..."
    - `n5_c10_exo_02` — *(Lời dẫn chuyện)*: *Sợi dây bạc đứt tung rơi xuống sàn gỗ; nỗi đau thấu tim làm ngọn nến Dương Khí sụt mạnh.*

- **Quyết định đúng:** `Liberate` | **Thưởng:** `50` HH (+`0` không bùa) | **Phạt sai:** `-1` Dương Khí.
- **Mở khóa Sổ Hóa Vàng:** `Ledger_15_KyUcGiaDinhAn.asset` (`journal_n5_parents_reunion`).

---

## 4. KIỂM TRA CÂN BẰNG & ĐIỀU KIỆN RẼ NHÁNH 5 ENDING CUỐI ĐÊM 5

### 4.1. Phân bổ hành động & Món lễ Đêm 5
- **Tiền Vàng & Nhang Đèn (`tien_vang`):** 1 khách (`n5_01`)
- **Quần Áo Giấy (`quan_ao_giay`):** 1 khách (`n5_04`)
- **Ngựa & Hình Nhân Giấy (`ngua_nha_giay`):** 1 khách (`n5_06`)
- **Đèn Hoa Đăng & Thẻ Đò (`hoa_dang_the_do`):** 1 khách (`n5_03` Chú Bảy)
- **Oán linh Bến Cũ (`Liberate` — `isNight5FerrySpirit = true`, `requiresExposeToLiberate = true`):** **4 khách** (`n5_02`, `n5_05`, `n5_08`, `n5_10` → `TotalFerrySpirits = 4`)
- **Ác linh (`Exorcise` hoặc `Refuse`):** 2 khách (`n5_07`, `n5_09`)
- **Chiếc Đò Giấy Không Người (`do_khong_nguoi`):** `0` (ẩn hoàn toàn).

### 4.2. Đánh giá 5 Kết thúc khi kết thúc Đêm 5 (`StoryFlagManager.EvaluateEnding`)
1. **`DuongKhi <= 0`** (tại bất kỳ đêm nào) → **Bad Ending 1: Đò Không Người** (`DoKhongNguoi`).
2. **`DidScapegoatRitual == true`** (đồng ý làm lễ ở Đêm 4) & sống hết Đêm 5 → **Bad Ending 2: Kẻ Thế Mạng** (`KeTheMang`).
3. **`DidScapegoatRitual == false`** & **`HasCraftedOffering == false`** & sống hết Đêm 5 → **Normal Ending 1: Vòng Lặp Chưa Trọn** (`VongLapChuaTron`).
4. **`HasEvidence == true`** & **`HasCraftedOffering == true`** & **`LiberatedFerrySpiritsCount < 4`** (bỏ sót ít nhất 1 trong 4 Oán linh) → **Normal Ending 2: Công Lý Chưa Đủ** (`CongLyChuaDu`).
5. **`HasEvidence == true`** & **`HasCraftedOffering == true`** & **`LiberatedFerrySpiritsCount == 4`** (siêu thoát đủ 4/4 Oán linh) → **True Ending: Chuyến Đò Bình Yên** (`ChuyenDoBinhYen`).
