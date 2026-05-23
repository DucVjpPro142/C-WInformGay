using QLTV.Models;

namespace QLTV
{
    /// <summary>
    /// Lưu thông tin phiên làm việc hiện tại sau khi đăng nhập.
    /// Dùng cho phân quyền và các form cần biết user đang đăng nhập (vd: đổi mật khẩu).
    /// </summary>
    public static class AppSession
    {
        public static Account CurrentAccount { get; set; }

        public static string CurrentUsername
        {
            get { return CurrentAccount?.Username ?? string.Empty; }
        }

        public static string CurrentRole
        {
            get { return CurrentAccount?.Role ?? string.Empty; }
        }

        public static bool IsLoggedIn
        {
            get { return CurrentAccount != null; }
        }

        public static void Clear()
        {
            CurrentAccount = null;
        }
    }
}
