namespace NgaBaHoaVang.Data
{
    /// <summary>
    /// Trạng thái tổng thể của trò chơi.
    /// </summary>
    public enum GameState
    {
        MainMenu,
        NightIntro,
        Encounter,
        InterNightShop,
        NightTransition,
        Ending
    }

    /// <summary>
    /// Phân loại 4 nhóm khách hàng theo GDD (tách thêm Khách quen và Oán linh Bến Cũ để dễ xử lý logic).
    /// </summary>
    public enum CustomerType
    {
        LivingNormal,       // Người sống bình thường
        RegularCustomer,    // Khách quen đầu ngõ (nhả gợi ý, tạo nhịp nghỉ)
        BenevolentSpirit,   // Vong linh thiện
        GuiltyLiar,         // Người sống mang tội / kẻ nói dối
        EvilSpirit,         // Ác linh / kẻ giả dạng
        FerrySpirit         // Oán linh Bến Cũ (Đêm 5 - cần vạch trần và siêu thoát)
    }

    /// <summary>
    /// 6 lá bùa chính chia làm 3 nhóm chức năng theo GDD.
    /// </summary>
    public enum TalismanType
    {
        KinhChieu,  // Nhóm Soi - Đêm 1: Soi chi tiết bị che/mờ trên người hoặc vật phẩm
        SoiBong,    // Nhóm Soi - Đêm 1: Soi bóng khách lên vách tiệm qua ánh đèn dầu
        EpKhai,     // Nhóm Ép khai - Đêm 1: Hương Dẫn Hồn, buộc khai thật (bắt buộc ở Đêm 4)
        TroGao,     // Nhóm Ép khai - Đêm 2: Rắc ngang quầy thử phản ứng (trừ Hương hỏa nếu dùng lên khách thiện)
        HoThan,     // Nhóm Phòng thủ - Đêm 3: Đặt dưới quầy, tự động cháy chặn 1 lần mất Dương khí
        TinhQuan    // Nhóm Phòng thủ - Cửa hàng cuối đêm: Hồi 1 điểm Dương khí giữa 2 đêm
    }

    /// <summary>
    /// 3 nhóm chức năng của lá bùa.
    /// </summary>
    public enum TalismanCategory
    {
        Inspect,        // Soi
        Interrogate,    // Tương tác & Ép khai
        Defense         // Phòng thủ & Bẻ luật
    }

    /// <summary>
    /// Các hành động chốt quyết định với mỗi lượt khách.
    /// </summary>
    public enum DecisionAction
    {
        ServeOffering,          // Giao món lễ vàng mã
        Liberate,               // Mời lên Chiếc Đò Siêu Thoát (Đêm 5)
        Refuse,                 // Từ chối / Tiễn khách
        Exorcise,               // Trấn yểm ác linh giả dạng
        AcceptScapegoatRitual   // Đồng ý làm lễ thế mạng (chỉ xuất hiện Đêm 4 khi chưa vạch trần thủ phạm)
    }

    /// <summary>
    /// Loại bóng khách hiển thị trên vách tiệm khi dùng Bùa Soi Bóng.
    /// </summary>
    public enum ShadowType
    {
        Normal,             // Bóng người thường rõ nét
        FaintSpirit,        // Bóng mờ nhẹ (vong linh thiện / oán linh Bến Cũ)
        DistortedOrNone     // Bóng méo mó hoặc không có bóng (ác linh / giả dạng)
    }

    /// <summary>
    /// 5 kết thúc rẽ nhánh theo Ending Matrix trong GDD.
    /// </summary>
    public enum EndingType
    {
        None = 0,
        DoKhongNguoi = 1,       // Bad Ending 1: DuongKhi <= 0
        KeTheMang = 2,          // Bad Ending 2: Làm lễ thế mạng Đêm 4 & sống hết Đêm 5
        VongLapChuaTron = 3,    // Normal Ending 1: Không làm lễ thế mạng, không chế tạo Đò Siêu Thoát
        CongLyChuaDu = 4,       // Normal Ending 2: Có chứng cứ & Đò Siêu Thoát nhưng siêu thoát thiếu Oán linh
        ChuyenDoBinhYen = 5     // True Ending: Có chứng cứ, Đò Siêu Thoát & siêu thoát 100% Oán linh Đêm 5
    }

    /// <summary>
    /// 3 tab nội dung trong Sổ Hóa Vàng.
    /// </summary>
    public enum LedgerTabType
    {
        CustomRules,        // Quy tắc phong tục & Món lễ vàng mã
        YinYangSigns,       // Dấu hiệu âm dương & Cách dùng bùa
        JournalAndEvidence  // Ghi chép cốt truyện, Nhật ký ông nội & Vật chứng
    }
}
