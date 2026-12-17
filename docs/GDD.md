# **GAME DESIGN DOCUMENT (GDD)**

# **NGÃ BA HÓA VÀNG**

**Phiên bản:** 1.0 (Đề cương Đồ án Tốt nghiệp)  
**Thể loại:** Narrative Deduction / Mystery Simulation / Resource Management 2D  
Nền tảng & Engine: PC (Windows) – Unity 2D (C\#)  
Quy mô thực hiện: 1 người (Solo Developer, có hỗ trợ công cụ AI) – Thời gian: 4 tháng (16 tuần)

# **1\. TỔNG QUAN DỰ ÁN (GAME OVERVIEW)**

## **1.1. Ý tưởng cốt lõi (High Concept)**

Ngã Ba Hóa Vàng là một tựa game 2D thiên về đọc, quan sát và suy luận lấy bối cảnh tâm linh dân gian Việt Nam. Người chơi vào vai An, người trẻ trở về trông coi tiệm vàng mã cổ của ông nội ở cuối ngõ sát bến sông cũ trong **5 đêm cuối trước Rằm tháng Bảy (11/7 – 15/7 âm lịch)**. Mỗi đêm, nhiều vị khách khác nhau ghé qua — từ người sống bình thường, khách quen, vong linh hiền lành cho đến kẻ nói dối và ác linh giả dạng. Vì khách không bao giờ bộc lộ hết sự thật, người chơi phải kết hợp quan sát chi tiết, tra cứu Sổ Hóa Vàng và sử dụng các **Lá Bùa** có giới hạn để soi chi tiết ẩn, ép khai sự thật hoặc bảo vệ bản thân, đồng thời ghép nối manh mối để giải mã thảm kịch chìm đò 15 năm trước.

## **1.2. Trụ cột thiết kế (Design Pillars)**

* **Suy luận kết hợp quản lý rủi ro:** Có thể phán đoán bằng quan sát thuần túy, nhưng sử dụng lá bùa giúp loại bỏ tính ngẫu nhiên, ép lộ bí mật hoặc bẻ luật — lấy cảm hứng nhịp căng thẳng từ *Papers, Please*, *Strange Horticulture* và cơ chế dùng vật phẩm soi/lật kèo từ *Drunken Goddess Reflux*.  
* **Bầu không khí tâm linh Việt Nam gần gũi, bí ẩn:** Tập trung vào chất liệu văn hóa quen thuộc (tiệm vàng mã, đèn dầu, giấy dó, bùa chú, tháng Cô Hồn, bến đò sông quê) thay vì lạm dụng jumpscare.  
* **Giá trị chơi lại cao (Replayability):** Tài nguyên bùa có hạn và 5 kết thúc rẽ nhánh rõ ràng khuyến khích người chơi rút kinh nghiệm, giữ bùa cho thời điểm quyết định và săn đủ kết thúc nhờ tính năng Chọn Đêm và Tua nhanh thoại đã đọc.

## **1.3. Thông số mục tiêu**

* **Thời lượng chơi:** 35–50 phút cho một lượt hoàn chỉnh (5 đêm).  
* **Đối tượng người chơi:** Người yêu thích game cốt truyện, trinh thám, tâm linh Việt Nam và game indie giải đố.

# **2\. CỐT TRUYỆN & THẾ GIỚI QUAN (NARRATIVE & LORE)**

## **2.1. Bối cảnh & Móc câu mở đầu**

Đầu tháng Bảy âm lịch, ông nội của An đột ngột biến mất không rõ tung tích, để lại tiệm vàng mã nhỏ ở ngã ba sát bến sông cũ. Trên quầy hàng chỉ còn cuốn Sổ Hóa Vàng cũ kỹ, một hộp bùa giấy và dòng dặn dò viết vội bằng mực đỏ ở trang cuối:  
*"Còn 5 đêm nữa đến Rằm tháng Bảy. Tiệm tuyệt đối không được đóng cửa. Hóa đúng lễ cho người cần, đuổi kẻ giả dạng, và sống chết không được giao **Chiếc Đò Giấy Không Người** cho bất kỳ ai gõ cửa sau nửa đêm."*

## **2.2. Chân tướng 15 năm trước (Core Lore)**

* **Thảm kịch Bến Cũ:** 15 năm trước, một chuyến đò đêm gặp bão lớn và bị lật ngay bến sông sau tiệm khiến nhiều người thiệt mạng. Dân làng tin đó là tai nạn, nhưng thực chất **kẻ thủ phạm** (một người sống sót) đã cố tình cắt dây/đẩy người khác xuống sông để tự thoát thân và che giấu tội lỗi.  
* **Lễ Thế Mạng của ông nội & Di chứng của An:** An chính là nạn nhân sống sót trên chuyến đò định mệnh năm đó (trong số các nạn nhân tử nạn có cả **người thân ruột thịt của An**, như bố/mẹ An, giải thích lý do An sống cùng ông nội). Để kéo An khỏi cửa tử, ông nội đã tự thực hiện **Lễ Thế Mạng**. Hậu quả là An bị **mất trí nhớ hoàn toàn** về vụ việc năm xưa, còn ông nội phải gánh món nợ âm dương.  
* **Vì sao chỉ An mới làm được Lễ Siêu Thoát:** Theo quy luật âm dương trong thế giới game, chỉ **nạn nhân trực tiếp của bi kịch năm xưa** mới đủ tư cách thực hiện **Lễ Siêu Thoát** để hóa giải oán niệm của những người đã khuất. Ông nội không thể tự siêu thoát cho họ; khi cảm nhận thời hạn thế mạng của mình sắp cạn, ông đã chuẩn bị sẵn **Chiếc Đò Giấy Không Người** để lại cho An rồi biến mất về cõi âm.  
* **Động cơ của kẻ thủ phạm:** Năm xưa, kẻ thủ phạm vô tình chứng kiến ông nội thực hiện lễ thế mạng nên biết bí mật giữa hai ông cháu. Khi tháng Bảy năm nay đến gần và oán khí bến cũ trỗi dậy, hắn tìm cách lừa An giao *Chiếc Đò Không Người* để làm lễ thế mạng, đẩy toàn bộ sát khí và nghiệp quả sang cho An gánh thay.

## **2.3. Diễn biến chi tiết qua 5 Đêm (11/7 – 15/7 Âm lịch)**

Mỗi đêm có từ **4–6 vị khách**, pha trộn giữa khách cốt truyện, khách quen (ghé thăm hỏi/nhả gợi ý) và khách vãng lai (có thể là người thường nói dối hoặc giấu chi tiết nhỏ).

### **Đêm 1 (11/7) – Mở Cửa Tiệm**

* **Mục tiêu:** Làm quen giao diện quầy hàng, Sổ Hóa Vàng và **mở khóa ngay cả 2 nhóm bùa chính: Nhóm Soi và Nhóm Tương tác/Ép khai** (khách 1 giới thiệu cách soi, khách 2 giới thiệu cách ép khai để tránh ngợp UI).  
* **Khách:** Người mua lễ thường (có thể giấu chi tiết đời thường), khách quen đầu ngõ ghé hỏi thăm ông nội và vô tình nhắc đến bến cũ, 1 vong linh thiện hiền lành, 1 kẻ giả dạng cấp thấp.

### **Đêm 2 (12/7) – Mùi Bùn Sông**

* **Mục tiêu:** Nâng độ khó quan sát; khách bắt đầu giấu kỹ dấu vết hơn (bùn sông, mùi rong rêu, vé đò rách).  
* **Khách:** Khách vãng lai nói dối vì tâm lý kiêng kỵ, khách quen quay lại kể thêm lời đồn 15 năm trước, vong linh mang mảnh ký ức rời rạc về chuyến đò.

### **Đêm 3 (13/7) – Kẻ Giả Dạng & Mảnh Nhật Ký**

* **Mục tiêu:** Bước ngoặt cốt truyện. Xuất hiện **1 vị khách đặc biệt** (ngụy trang tinh vi, mang bí mật liên quan trực tiếp đến ông nội).  
* **Phần thưởng cốt lõi:** Khi người chơi **vạch trần thành công** và hoàn tất giao dịch/xử lý vị khách đặc biệt này, người chơi nhận được **Trang Nhật Ký Bị Xé của ông nội** (hé lộ về lễ thế mạng năm xưa) cùng vật phẩm **Bùa Hộ Thân**.

### **Đêm 4 (14/7) – Áp Rằm & Lời Dối Trá Của Thủ Phạm**

* **Mục tiêu:** Đêm bản lề có độ khó và áp lực tài nguyên cao nhất.  
* **Sự kiện trọng tâm:** **Kẻ thủ phạm năm xưa** xuất hiện tại quầy, bẻ cong sự thật về vụ chìm đò và thuyết phục An giao *Chiếc Đò Giấy Không Người* để thực hiện một nghi lễ "giúp tìm lại ông nội" (thực chất là **Lễ Thế Mạng** hại An).  
* **Thử thách:** Người chơi buộc phải còn giữ ít nhất 1 **Bùa Ép Khai** để phơi bày bản chất lễ thế mạng và tội ác 15 năm trước. (Nếu đã dùng hết bùa cho khách trước đó trong đêm, người chơi sẽ thất bại ở nhánh này và rút kinh nghiệm khi chơi lại).  
* **Kết quả khi vạch trần thành công:** Hệ thống **loại bỏ hoàn toàn lựa chọn đồng ý làm lễ thế mạng**. Người chơi thu được **Vật phẩm Chứng cứ tội phạm** (dùng để báo công an ở Ending) và **Công thức chế tạo Món Lễ Siêu Thoát** (nhận ra *Chiếc Đò Không Người* chính là nguyên liệu cốt lõi).  
* **Kết quả nếu không vạch trần được:** Người chơi chỉ có 2 lựa chọn — **Đồng ý làm lễ** hoặc **Từ chối**.

### **Đêm 5 (15/7) – Đêm Rằm Tháng Bảy**

* **Chuẩn bị đầu đêm:** Nếu đã thu thập đủ manh mối và công thức Đêm 4, An chế tạo thành công **Chiếc Đò Siêu Thoát** (cải biến từ *Chiếc Đò Không Người*, đặt trang trọng trên góc bàn kèm Thẻ Đò/Đèn Hoa Đăng).  
* **Diễn biến:** 5–6 vị khách ghé tiệm, trong đó **gần một nửa là các Oán Linh Bến Cũ** (bao gồm **người thân ruột thịt của An**).  
* **Cơ chế siêu thoát:** Khi An dùng bùa/suy luận vạch trần từng oán linh bến cũ, họ sẽ hiện nguyên hình và bắt đầu than khóc. Nếu có *Món Lễ Siêu Thoát*, An mời từng oán linh bước lên *Chiếc Đò Siêu Thoát* (mỗi lần siêu thoát thành công, một đốm sáng/hình nhân giấy xuất hiện trên chiếc đò ở góc bàn). Nếu chưa chế tạo được lễ siêu thoát, oán linh chỉ than khóc rồi lặng lẽ rời đi.

# **3\. HỆ THỐNG 5 KẾT THÚC (ENDING MATRIX)**

| Tên Ending | Nhóm | Điều kiện kích hoạt (Flags) | Nội dung kết cục |
| :---- | :---- | :---- | :---- |
| **Đò Không Người** | Bad Ending 1 | `DuongKhi <= 0` tại bất kỳ đêm nào | An cạn dương khí và bị cuốn vào sương mù sông. Sáng hôm sau người trong ngõ thấy tiệm vẫn mở cửa, nhưng chủ tiệm mới không còn là người sống. |
| **Kẻ Thế Mạng** | Bad Ending 2 | `DidScapegoatRitual == true` (đồng ý làm lễ ở Đêm 4 khi chưa vạch trần thủ phạm) VÀ `DuongKhi > 0` khi hết Đêm 5 | Cuối Đêm 5, các oán linh bến cũ cảm nhận được sát khí năm xưa bám trên người An từ lễ thế mạng nên đồng loạt tấn công khiến An thiệt mạng. |
| **Vòng Lặp Chưa Trọn** | Normal Ending 1 | `DidScapegoatRitual == false` VÀ `HasCraftedOffering == false` VÀ sống sót qua Đêm 5 | Sáng 16/7, ngõ phố yên bình trở lại, nhưng ông nội vẫn bặt vô âm tín và trên cuốn Sổ Hóa Vàng lại hiện dòng chữ đếm ngược cho năm sau. |
| **Công Lý Chưa Đủ** | Normal Ending 2 | `HasEvidence == true` VÀ `HasCraftedOffering == true` VÀ `LiberatedCount < TotalFerrySpirits` (bỏ sót ít nhất 1 oán linh Đêm 5\) VÀ sống sót qua Đêm 5 | Ngõ phố yên bình, ông nội vẫn mất tích và lời đếm ngược lặp lại. Tuy nhiên, An mang bằng chứng Đêm 4 báo công an khiến thủ phạm phải trả giá trước pháp luật, rồi tự hứa năm sau sẽ hoàn thành lễ siêu thoát. |
| **Chuyến Đò Bình Yên** | True Ending | `HasEvidence == true` VÀ `HasCraftedOffering == true` VÀ `LiberatedCount == TotalFerrySpirits` (siêu thoát đủ 100% oán linh Đêm 5\) | Oán khí tan biến. An báo công an bắt giữ thủ phạm. Lúc rạng sáng 16/7, An nhận được lời từ biệt thanh thản cuối cùng từ ông nội. Cảnh kết: chiếc đò trôi êm đềm trên dòng sông, chở toàn bộ các nạn nhân năm xưa (bao gồm người thân của An) đang vui vẻ, sinh hoạt hạnh phúc như thuở bình thường. |

# **4\. GAMEPLAY CHI TIẾT & HỆ THỐNG CƠ CHẾ (CORE MECHANICS)**

## **4.1. Vòng lặp mỗi lượt khách (Encounter Loop)**

* **Đón khách & Quan sát:** Khách bước vào ô cửa, trình bày nhu cầu và đặt đồ/giấy lên quầy. Người chơi quan sát ngoại hình, thái độ, lời thoại (một số chi tiết bị che mờ hoặc nói dối).  
* **Tra cứu Sổ Hóa Vàng:** Đối chiếu lời khách với quy tắc phong tục, dấu hiệu âm dương và ghi chép thu thập từ các đêm trước.  
* **Sử dụng Lá Bùa (Tùy chọn):** Kéo/chọn lá bùa từ khay để soi chi tiết ẩn, ép khách nói thật, thử phản ứng hoặc kích hoạt phòng thủ. Nếu không dùng bùa, người chơi vẫn có thể chốt quyết định nhưng mang tính rủi ro/ngẫu nhiên cao hơn.  
* **Chốt quyết định:** Chọn 1 trong các hành động: **Giao đúng món lễ**, **Siêu thoát (Đêm 5\)**, **Từ chối / Tiễn khách**, hoặc **Trấn yểm** (khi xác định là ác linh giả dạng).  
* **Kết quả & Thưởng/Phạt:** Cập nhật Dương khí, Hương hỏa, manh mối cốt truyện và phản ứng của khách.

## **4.2. Chỉ số & Tài nguyên**

* **Dương Khí (Máu/Tinh thần):** Khởi đầu 4/4 điểm. Đoán sai ác linh, dính bẫy hoặc phạm điều cấm trừ 1 điểm. Về 0 lập tức kích hoạt Bad Ending 1\.  
* **Hương Hỏa (Tiền tệ):** Nhận được sau mỗi lượt phục vụ đúng. **Thưởng thêm (Bonus)** nếu phán đoán đúng mà không tốn lá bùa nào. Dùng cuối mỗi đêm để chế tạo/bổ sung bùa cho đêm kế tiếp.  
* **Sổ Ghi Chép & Vật Chứng:** Tự động lưu các manh mối quan trọng (Trang nhật ký Đêm 3, Chứng cứ tội phạm & Công thức Đêm 4\) để người chơi tiện đối chiếu.

## **4.3. Danh sách 7 Lá Bùa (3 Nhóm chức năng)**

| Tên Lá Bùa | Nhóm | Thời điểm mở khóa | Tác dụng & Lưu ý chiến thuật |
| :---- | :---- | :---- | :---- |
| **Bùa Kính Chiếu** | Soi | Đêm 1 | Soi trực tiếp vào 1 vùng bị che/mờ trên người hoặc vật phẩm của khách để lộ dấu vết thật (vết bùn, sẹo, tên thật, vật giấu). |
| **Bùa Soi Bóng** | Soi | Đêm 1 | Kích hoạt ánh đèn dầu soi bóng khách lên vách tiệm — phân biệt bóng người thường, bóng mờ (vong thiện), bóng méo/không bóng (ác linh). |
| **Bùa Ép Khai (Hương Dẫn Hồn)** | Tương tác & Ép khai | Đêm 1 | Buộc khách trả lời thành thật 1 câu hỏi hoặc phơi bày lời nói dối. **Bắt buộc cần 1 lá để vạch trần thủ phạm ở Đêm 4\.** |
| **Bùa Tro Gạo** | Tương tác & Ép khai | Đêm 2 | Rắc ngang quầy thử phản ứng: ác linh/kẻ giả dạng giật mình lộ sơ hở, nhưng nếu dùng nhầm lên khách thiện sẽ khiến họ hoảng sợ (giảm Hương hỏa). |
| **Bùa Hộ Thân** | Phòng thủ & Bẻ luật | Đêm 3 (Thưởng khách đặc biệt) | Đặt sẵn dưới quầy; tự động cháy để chặn 1 lần mất Dương khí nếu người chơi phán đoán sai. |
| **Bùa Tịnh Quán** | Phòng thủ & Bẻ luật | Cửa hàng cuối đêm | Dùng giữa 2 đêm để hồi phục 1 điểm Dương khí (số lượng bán giới hạn). |

## **4.4. Phân loại 4 nhóm khách hàng**

* **Người sống bình thường & Khách quen:** Không có âm khí nhưng vẫn có thể nói dối vặt hoặc che giấu chuyện đời tư. Khách quen xuất hiện xuyên suốt các đêm để hỏi thăm ông nội, tạo nhịp nghỉ cảm xúc và rải gợi ý cốt truyện.  
* **Vong linh thiện:** Có dấu hiệu âm nhẹ (tay lạnh, bóng mờ, đồ cũ), lời kể nhất quán. Giao đúng lễ sẽ nhận Hương hỏa và mảnh thông tin quá khứ.  
* **Người sống mang tội / Kẻ nói dối:** Bề ngoài như người thường nhưng lời khai mâu thuẫn với đồ vật mang theo; cần dùng *Bùa Ép Khai* hoặc *Bùa Kính Chiếu* để lật tẩy.  
* **Ác linh / Kẻ giả dạng & Oán linh Bến Cũ:** Ngụy trang kỹ bằng ảo ảnh. Ác linh thường cần trấn yểm/từ chối; riêng Oán linh Bến Cũ ở Đêm 5 sau khi bị vạch trần sẽ than khóc và cần được mời lên *Chiếc Đò Siêu Thoát*.

## **4.5. Tính năng Chơi lại & Chất lượng Trải nghiệm (Replayability & QoL)**

* **Checkpoint từng Đêm:** Tự động lưu trạng thái tài nguyên, bùa và cờ cốt truyện (Flags) vào đầu mỗi đêm.  
* **Mở khóa Chọn Đêm (Night Select):** Sau khi người chơi hoàn thành bất kỳ 1 Ending nào, menu chính mở khóa mục Chọn Đêm cho phép quay lại chơi từ Đêm 3 hoặc Đêm 4 mà không phải đi lại từ Đêm 1\.  
* **Tua nhanh thoại đã đọc (Skip Seen Dialogue):** Lưu ID các đoạn thoại đã xem ở file Meta-Save; bật nút Tua nhanh khi chơi lại.  
* **Bộ sưu tập Kết thúc (Ending Gallery 5/5):** Hiển thị các kết thúc đã mở khóa và gợi ý mơ hồ cho các kết thúc còn thiếu.

# **5\. ĐỊNH HƯỚNG GIAO DIỆN (UI/UX), NGHỆ THUẬT & ÂM THANH**

## **5.1. Bố cục màn hình quầy hàng (16:9)**

* **Khu vực trung tâm:** Ô cửa gỗ đón khách (hiển thị chân dung nhân vật 2D, biểu cảm, hiệu ứng ánh đèn dầu và bóng trên tường).  
* **Khu vực mặt bàn phía dưới:** Vị trí đặt vật phẩm khách mang tới, khay **Lá Bùa** (bên trái), **Sổ Hóa Vàng** và **Chiếc Đò Giấy** (bên phải).  
* **Thanh trạng thái góc trên:** Thanh Dương khí (biểu tượng ngọn nến/hồn đăng), số Hương hỏa, Đêm hiện tại (11/7 – 15/7) và nút Menu/Skip.  
* **Hộp thoại:** Đặt gọn ở cạnh dưới, có highlight từ khóa quan trọng (màu đỏ son hoặc vàng nhạt) giúp người chơi dễ ghi nhớ manh mối.

## **5.2. Phong cách Nghệ thuật (Art Direction – Tối ưu cho quy trình AI)**

* **Style chủ đạo:** Tranh màu nước tối pha nét mực tàu / khắc gỗ dân gian Việt Nam cách điệu.  
* **Bảng màu (Color Palette):** Giới hạn trong 4 tông chính — Vàng giấy dó cũ, Đỏ son (bùa/mực), Đen mực tàu và Xanh rêu/xám sương mù sông nước.  
* **Đồng nhất Asset AI:** Chuẩn hóa prompt style cố định cho nhân vật và vật phẩm, tách nền sạch, sau đó áp dụng lớp **Post-Processing / Color Grading & Paper Grain Overlay** đồng bộ trực tiếp trong Unity để mọi hình ảnh hòa quyện như cùng một họa sĩ vẽ.

## **5.3. Thiết kế Âm thanh (Audio Design)**

* **Nhạc nền & Ambience:** Tiếng mưa rơi ngoài hiên, tiếng nước sông vỗ nhẹ, tiếng côn trùng đêm; cao trào Đêm 4–5 thêm âm sắc đàn bầu/sáo trúc trầm.  
* **Hiệu ứng (SFX):** Tiếng gõ cửa gỗ, tiếng lật trang sổ giấy, tiếng xé/cháy lá bùa, tiếng rắc gạo, tiếng chuông gió/khánh nhỏ khi siêu thoát thành công.

# **6\. KIẾN TRÚC KỸ THUẬT UNITY 2D (TECHNICAL ARCHITECTURE)**

## **6.1. Cấu trúc Scene (Tối giản để giảm lỗi)**

1. `MainMenuScene`: Menu chính, Tiếp tục, Chọn Đêm (sau khi mở khóa), Ending Gallery, Cài đặt.  
2. `GameplayScene`: Toàn bộ trải nghiệm 5 đêm diễn ra tại 1 Scene duy nhất (chuyển đổi ánh sáng, thời tiết, danh sách khách bằng code).  
3. `EndingScene`: Trình chiếu tranh minh họa (CG Slideshow) \+ thoại dẫn chuyện cho từng Ending (đặc biệt là cảnh chiếc đò bình yên trên sông của True Ending).

## **6.2. Kiến trúc dữ liệu hướng dữ liệu (Data-Driven với ScriptableObject)**

* `CustomerDataSO`: Chứa thông tin nhân vật (tên, loại khách, sprite gốc, sprite sau khi soi, sprite bóng, hội thoại, danh sách điểm ẩn, phản ứng với từng lá bùa, phần thưởng/hình phạt).  
* `TalismanDataSO`: Tên bùa, mô tả, giá Hương hỏa, loại hiệu ứng (`Inspect`, `Interrogate`, `React`, `Shield`), icon & animation cháy bùa.  
* `NightConfigSO`: Danh sách thứ tự khách của đêm đó, mức độ ánh sáng/mưa, điều kiện sự kiện đặc biệt.  
* `StoryFlagManager` (Singleton): Quản lý toàn bộ biến boolean/int quyết định Ending (`HasDiaryPage`, `DidScapegoatRitual`, `HasEvidence`, `HasCraftedOffering`, `LiberatedFerrySpiritsCount`, `TotalFerrySpirits`).

## **6.3. Hệ thống Lưu trữ (Save System – JSON)**

* **RunSave.json:** Lưu tiến trình lượt chơi hiện tại và danh sách **Checkpoint đầu mỗi đêm** (Dương khí, Hương hỏa, túi bùa, StoryFlags) phục vụ tính năng Chọn Đêm.  
* **MetaSave.json:** Lưu vĩnh viễn danh sách `UnlockedEndings` và `SeenDialogueIDs` phục vụ nút Tua nhanh thoại đã đọc.

## **6.4. Hiệu ứng 2D tạo điểm nhấn kỹ thuật**

* **URP 2D Lighting:** Ánh sáng đèn dầu rung nhẹ theo thời gian thực, đổ bóng môi trường.  
* **Shader Graph 2D:** Hiệu ứng đốt cháy lá bùa (Dissolve shader) và hiệu ứng soi kính chiếu (Mask reveal shader) giúp thao tác dùng bùa cực kỳ trực quan.

# **7\. LỘ TRÌNH PHÁT TRIỂN 4 THÁNG (16 TUẦN – SOLO DEV)**

| Giai đoạn | Thời gian | Mục tiêu & Đầu ra chính |
| :---- | :---- | :---- |
| **Giai đoạn 1: Khởi tạo & Core Prototype** | Tuần 1 – 4 | Dựng kiến trúc Unity 2D (URP), hệ thống ScriptableObject (`CustomerDataSO`, `TalismanDataSO`), vòng lặp 1 lượt khách hoàn chỉnh, UI Sổ Hóa Vàng cơ bản và prototype chơi được **Đêm 1** bằng hình tạm (placeholder). |
| **Giai đoạn 2: Hệ thống Bùa, Cốt truyện 5 Đêm & Ending** | Tuần 5 – 8 | Hoàn thiện đủ 7 lá bùa, cửa hàng Hương hỏa giữa đêm, `StoryFlagManager`, toàn bộ kịch bản thoại & logic sự kiện Đêm 1–5 (bao gồm Đêm 3 khách đặc biệt, Đêm 4 thủ phạm, Đêm 5 Chiếc Đò Siêu Thoát) và kiểm thử logic đủ **5 Ending**. |
| **Giai đoạn 3: Art AI, Âm thanh, Hiệu ứng & QoL** | Tuần 9 – 12 | Sinh & hậu kỳ đồng nhất toàn bộ Art nhân vật, vật phẩm, BG, CG Ending; tích hợp Shader cháy bùa/soi kính, URP 2D Lights, âm thanh SFX/BGM; hoàn thiện hệ thống **Save/Load Checkpoint, Chọn Đêm, Tua nhanh thoại đã đọc và Ending Gallery**. |
| **Giai đoạn 4: Playtest, Cân bằng & Báo cáo Đồ án** | Tuần 13 – 16 | Mời 5–10 người chơi thử (đặc biệt kiểm tra độ khó suy luận, cân bằng tài nguyên bùa Đêm 4 và cảm xúc Đêm 5), fix bug, đóng gói bản Build Windows hoàn chỉnh, quay video trailer demo và hoàn thiện quyển báo cáo/slide bảo vệ đồ án. |

