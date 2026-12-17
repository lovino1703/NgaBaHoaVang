(1) Đã hoàn thành & các file đã tạo/sửa

Đã hoàn tất Bước 1 (Cấu trúc, Font tiếng Việt, Core/Data) và Bước 2 (Vòng lặp khách, UI quầy hàng 16:9, Prototype Đêm 1 với 10 khách, kèm đợt fix 5 lỗi UI/font/UX).

Cấu trúc thư mục & Font tiếng Việt:
Đã tạo đủ thư mục trong UnityProject/Assets/_Game/ (Art, Audio, Prefabs, Scenes, ScriptableObjects, Scripts/{Core,Data,Gameplay,UI,Editor}, Shaders).
Đã copy PalatinoLinotype-Regular.ttf, PalatinoLinotype-Bold.ttf, SegoeUI-Regular.ttf vào Assets/_Game/Art/Fonts/ và tạo 3 TMP SDF Font Assets (VietnameseSerif_SDF.asset, VietnameseSerifBold_SDF.asset, VietnameseUI_SDF.asset).
Tầng Data (Assets/_Game/Scripts/Data/) – 11 file:
GameEnums.cs, DialogueLineData.cs, HiddenClueData.cs, OfferingDataSO.cs, TalismanDataSO.cs, LedgerEntrySO.cs, CustomerDataSO.cs, NightConfigSO.cs, EndingDataSO.cs, EndingSlideData.cs, GameDatabaseSO.cs.
Tầng Core (Assets/_Game/Scripts/Core/) – 6 file:
GameEvents.cs, RunSaveData.cs, MetaSaveData.cs, SaveSystem.cs, StoryFlagManager.cs, AudioManager.cs, GameManager.cs.
Tầng Gameplay & UI (Assets/_Game/Scripts/Gameplay/ & UI/) – 8 file:
EncounterController.cs, NightFlowController.cs.
DialogueUI.cs, HUDController.cs, LedgerUI.cs, CustomerStageUI.cs, DecisionPanelUI.cs, NightSummaryUI.cs.
Editor Tools (Assets/_Game/Scripts/Editor/) – 2 file:
VietnameseFontSetupTool.cs (menu NgaBaHoaVang/1. Tao TMP Font Tieng Viet, tự import TMP Essential Resources & gắn vào TMP Settings).
Step2PrototypeSetupTool.cs (menu NgaBaHoaVang/2. Dung Prototype Dem 1 & GameplayScene, sinh toàn bộ SO Đêm 1 + dựng GameplayScene.unity).
(2) Các quyết định kỹ thuật & logic đã chốt
Môi trường & Quy tắc: Unity 2022.3.16f1 (URP 2D + TextMeshPro), bám sát GDD.md và RULES.md; toàn bộ asset/code nằm trong Assets/_Game/; 1 class/file trùng tên; không hardcode thoại/thông số; không sửa Packages/ hay ProjectSettings/.
6 Lá Bùa (đã chốt thay vì 7): KinhChieu, SoiBong, EpKhai, TroGao, HoThan, TinhQuan.
Quy mô khách & HUD: Mỗi đêm có 10 khách (phần lớn là khách lạ/khách vãng lai/vong thiện/ác linh; người quen đầu ngõ chỉ chiếm số ít). Không hiển thị bộ đếm số lượng khách còn lại trên HUD.
Chiếc Đò Giấy Không Người: Không hiện trong danh sách Giao Món Lễ ở các ngày thường; chỉ cho phép chọn vào Đêm 4 khi thủ phạm hỏi mượn (và chưa bị vạch trần bằng Bùa Ép Khai); không ghi chữ (CẤM GIAO) trên nút chọn.
Xem lại hội thoại: Trong pha InspectAndDecide, người chơi bấm vào chân dung khách (CustomerPortraitButton) để mở popup xem lại toàn bộ các dòng thoại đã nghe của khách đó.
Kỹ thuật Font TMP trong Editor Script: Phải nạp lại TMP_FontAsset sau EditorSceneManager.NewScene(...), ghi trực tiếp m_fontAsset + m_sharedMaterial qua SerializedObject, đồng thời đăng ký VietnameseSerif_SDF & VietnameseUI_SDF vào TMP Settings.asset (Default + Fallback) để không bị rơi về LiberationSans SDF.
Phạm vi hoàn thiện: Agent làm trọn gói cả Code, Data 5 đêm & 5 Ending, Art 2D đồng nhất (4 màu GDD), Shader 2D/URP Lights và Âm thanh BGM/Ambience/SFX.
(3) Việc đang làm dở / Tồn đọng
Đợt fix 5 lỗi Bước 2 vừa sửa xong trong code (VietnameseFontSetupTool.cs, Step2PrototypeSetupTool.cs, HUDController.cs, CustomerStageUI.cs, DecisionPanelUI.cs, EncounterController.cs, NightFlowController.cs), chưa có phản hồi xác nhận từ người dùng sau khi chạy lại menu 1. và 2. trong Unity Editor.
TalismanTray_Left trong GameplayScene.unity hiện mới là khung placeholder; các hook NotifyKinhChieuUsed, NotifySoiBongUsed, NotifyEpKhaiUsed, NotifyTroGaoUsed đã có sẵn trên EncounterController chờ nối vào Bước 3.
Các bước còn lại theo lộ trình 10 bước: Bước 3 (6 Lá Bùa & Cửa hàng Hương Hỏa) → Bước 4 (Kịch bản đủ 5 Đêm x 10 khách & 5 Ending SO) → Bước 5 (MainMenuScene, EndingScene, Night Select, Ending Gallery) → Bước 6 (Art 2D đồng nhất) → Bước 7 (Shader Burn/Kính Chiếu/PaperGrain & URP 2D Lights) → Bước 8 (BGM/Ambience/SFX) → Bước 9 (Polish & cân bằng) → Bước 10 (Build Windows).
(4) Bước tiếp theo cần làm ngay
Xác nhận với người dùng rằng sau khi chạy lại menu 1. Tao TMP Font Tieng Viet → 2. Dung Prototype Dem 1 & GameplayScene trong Unity, cả 5 lỗi (font tiếng Việt, 10 khách/bỏ đếm khách, Sổ Hóa Vàng hết trùng dòng, ẩn Đò Không Người, bấm khách xem lại thoại) đã ổn.
Triển khai ngay Bước 3 – Hệ thống tương tác 6 Lá Bùa & Cửa hàng Hương Hỏa giữa đêm:
Viết TalismanController.cs (Scripts/Gameplay/) và TalismanTrayUI.cs (Scripts/UI/) thay thế placeholder khay bùa bên trái: hỗ trợ dùng trực tiếp Kính Chiếu, Soi Bóng, Ép Khai, Tro Gạo, đặt Hộ Thân xuống dưới quầy, cập nhật số lượng real-time theo GameEvents.OnTalismanCountChanged và khóa bùa chưa mở theo đêm.
Viết InterNightShopUI.cs (Scripts/UI/) tích hợp vào luồng kết thúc đêm của NightFlowController để mua/chế tạo bùa bằng Hương Hỏa (giới hạn tồn kho mỗi đêm) và dùng Bùa Tịnh Quán hồi +1 Dương Khí.
Cập nhật Editor setup tool để tự động gắn TalismanController, TalismanTrayUI, InterNightShopUI vào GameplayScene.unity chạy thử được ngay.