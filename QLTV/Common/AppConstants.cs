namespace QLTV
{
    public enum SaveMode { Insert, Update }

    public enum ChildFormMode { Fill, Center }

    public enum RevenueGroupBy { Day, Month, Year }

    /// <summary>
    /// Cấu hình phí mượn / phí trễ hạn dùng để tính doanh thu báo cáo.
    /// Có thể chỉnh các hằng số dưới đây cho phù hợp với chính sách của thư viện.
    /// </summary>
    public static class FeeConfig
    {
        // Phí mượn cho mỗi cuốn sách (VND)
        public const decimal BookFee = 5000m;

        // Phí trễ hạn cho mỗi cuốn / mỗi ngày trễ (VND)
        public const decimal LateFeePerDay = 1000m;

        // Thời hạn mượn tiêu chuẩn (ngày)
        public const int StandardBorrowDays = 14;
    }
}
