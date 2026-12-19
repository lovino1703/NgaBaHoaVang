using System.Collections.Generic;
using UnityEngine;

namespace NgaBaHoaVang.Data
{
    /// <summary>
    /// Dữ liệu đầy đủ của một vị khách ghé tiệm vàng mã.
    /// Toàn bộ lời thoại, dấu vết ẩn, phản ứng với bùa và thưởng/phạt đều cấu hình tại đây (không hardcode).
    /// </summary>
    [CreateAssetMenu(fileName = "Customer_", menuName = "NgaBaHoaVang/Customer Data")]
    public class CustomerDataSO : ScriptableObject
    {
        [Header("1. Định danh & Phân loại")]
        public string customerId;
        public string displayName;
        public CustomerType customerType;

        [TextArea(2, 3)]
        [Tooltip("Ghi chú ngắn mô tả ngoại hình/thái độ ban đầu khi bước tới ô cửa.")]
        public string appearanceNote;

        [Header("2. Hình ảnh & Bóng trên vách")]
        public Sprite baseSprite;
        [Tooltip("Chân dung khi bị soi bằng Kính Chiếu hoặc bị vạch trần bằng Bùa Ép Khai / Tro Gạo.")]
        public Sprite revealedSprite;
        [Tooltip("Hình bóng đổ lên vách tiệm khi dùng Bùa Soi Bóng.")]
        public Sprite shadowSprite;
        public ShadowType shadowType = ShadowType.Normal;
        [Tooltip("Mô tả hiện tượng bóng hiển thị cho người chơi khi soi bóng.")]
        public string shadowDescription;

        [Header("3. Vật phẩm đặt lên quầy & Điểm ẩn (Bùa Kính Chiếu)")]
        public string counterItemName;
        [TextArea(2, 3)]
        public string counterItemDescription;
        public Sprite counterItemSprite;
        public Sprite revealedCounterItemSprite;
        public List<HiddenClueData> hiddenClues = new List<HiddenClueData>();

        [Header("4. Hội thoại theo giai đoạn")]
        public List<DialogueLineData> introDialogues = new List<DialogueLineData>();

        [Tooltip("Thoại khi người chơi dùng Bùa Ép Khai (Hương Dẫn Hồn).")]
        public List<DialogueLineData> epKhaiDialogues = new List<DialogueLineData>();

        [Tooltip("Thoại/phản ứng khi rắc Bùa Tro Gạo ngang quầy.")]
        public List<DialogueLineData> troGaoReactionDialogues = new List<DialogueLineData>();

        [Header("5. Quy tắc chốt quyết định & Thưởng/Phạt")]
        [Tooltip("Danh sách hành động được coi là XỬ LÝ ĐÚNG cho vị khách này.")]
        public List<DecisionAction> correctActions = new List<DecisionAction> { DecisionAction.ServeOffering };

        [Tooltip("Món lễ đúng cần giao nếu hành động là ServeOffering.")]
        public OfferingDataSO requiredOffering;

        [Tooltip("Bắt buộc phải vạch trần trước khi chọn Siêu Thoát (dành cho Oán linh Bến Cũ Đêm 5).")]
        public bool requiresExposeToLiberate;

        [Tooltip("True nếu Bùa Tro Gạo sẽ vạch trần/làm lộ sơ hở khách này (Ác linh / Giả dạng / Oán linh).")]
        public bool troGaoExposesCustomer;

        [Tooltip("True nếu dùng Bùa Tro Gạo lên khách này là sai (khách thiện/người sống sẽ hoảng sợ, giảm Hương hỏa).")]
        public bool troGaoScaresCustomer;

        public int huongHoaReward = 25;
        public int noTalismanBonus = 10;
        public int wrongDecisionDuongKhiPenalty = 1;
        public int troGaoPenaltyHuongHoa = 10;

        [Header("6. Thoại kết quả theo quyết định")]
        public List<DialogueLineData> outcomeCorrectDialogues = new List<DialogueLineData>();
        public List<DialogueLineData> outcomeWrongDialogues = new List<DialogueLineData>();
        public List<DialogueLineData> outcomeRefuseDialogues = new List<DialogueLineData>();
        public List<DialogueLineData> outcomeExorciseDialogues = new List<DialogueLineData>();
        public List<DialogueLineData> outcomeLiberateDialogues = new List<DialogueLineData>();
        public List<DialogueLineData> outcomeScapegoatAcceptDialogues = new List<DialogueLineData>();
        [Tooltip("Thoại kết quả đặc biệt khi xử lý Khách Đặc Biệt Đêm 3 hoặc Thủ Phạm Đêm 4 ở trạng thái CHƯA vạch trần.")]
        public List<DialogueLineData> outcomeUnexposedSpecialDialogues = new List<DialogueLineData>();

        [Header("7. Cờ sự kiện cốt truyện đặc biệt (Đêm 3, Đêm 4, Đêm 5)")]
        [Tooltip("Khách đặc biệt Đêm 3: Vạch trần và xử lý đúng sẽ nhận Trang Nhật Ký + Bùa Hộ Thân.")]
        public bool isNight3SpecialGuest;

        [Tooltip("Kẻ thủ phạm Đêm 4: Nếu chưa dùng Bùa Ép Khai sẽ hiện lựa chọn Đồng ý làm lễ thế mạng.")]
        public bool isNight4Culprit;

        [Tooltip("Oán linh Bến Cũ Đêm 5: Có thể siêu thoát nếu đã chế tạo Chiếc Đò Siêu Thoát.")]
        public bool isNight5FerrySpirit;

        [Tooltip("Ghi chép tự động mở khóa trong Sổ Hóa Vàng sau khi xử lý xong/vạch trần vị khách này.")]
        public LedgerEntrySO unlockedLedgerEntryOnSuccess;

        /// <summary>
        /// Kiểm tra một hành động có nằm trong danh sách quyết định đúng của khách hay không.
        /// </summary>
        public bool IsActionCorrect(DecisionAction action, OfferingDataSO selectedOffering)
        {
            if (!correctActions.Contains(action))
            {
                return false;
            }

            if (action == DecisionAction.ServeOffering && requiredOffering != null)
            {
                return selectedOffering != null && selectedOffering.offeringId == requiredOffering.offeringId;
            }

            return true;
        }
    }
}
