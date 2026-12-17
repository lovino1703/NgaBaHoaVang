# RULES - Dự án Ngã Ba Hóa Vàng

## 1. Môi trường kỹ thuật
- Unity version: 2022.3.16f1 LTS (Template: Universal 2D / URP)
- Ngôn ngữ: C#, TextMeshPro cho mọi UI text.
- Tài liệu thiết kế chính: `docs/GDD.md` (luôn bám sát GDD khi thiết kế logic).

## 2. Cấu trúc thư mục bắt buộc
- Toàn bộ code, dữ liệu và asset tự tạo đặt trong `UnityProject/Assets/_Game/`:
  - `Scripts/Core/` (GameManager, StoryFlagManager, SaveSystem)
  - `Scripts/Data/` (các ScriptableObject)
  - `Scripts/Gameplay/` (xử lý khách, bùa, sổ hóa vàng, giao dịch)
  - `Scripts/UI/` (mọi controller giao diện)
  - `ScriptableObjects/` (data khách, bùa, đêm)
  - `Prefabs/`, `Art/`, `Audio/`, `Scenes/`
- Không sửa hoặc xóa các file bên trong `Library/`, `Packages/` hoặc `ProjectSettings/` khi chưa được phép.

## 3. Quy tắc viết code C#
- Ưu tiên kiến trúc hướng dữ liệu bằng `ScriptableObject`.
- Tên file `.cs` phải trùng khớp hoàn toàn với tên class bên trong.
- Không hardcode lời thoại hoặc thông số khách trực tiếp trong script; tách ra data.
- Code đơn giản, dễ đọc, có comment tiếng Việt ngắn gọn ở các hàm quan trọng (để dễ giải thích khi bảo vệ đồ án).
- Khi cần dùng `TextMeshPro`, luôn dùng `using TMPro;` và `TMP_Text`.

## 4. Quy trình làm việc của Agent
- Luôn **lên kế hoạch ngắn và liệt kê các file sẽ tạo/sửa** trước khi thực hiện thay đổi lớn.
- Làm từng bước nhỏ theo đúng yêu cầu; không tự ý cài package mới hoặc refactor toàn bộ code đang chạy ổn.
- Sau khi tạo/sửa script, chỉ rõ cho tôi cần tạo object nào hoặc kéo thả field nào trong Unity Editor để chạy thử được ngay.