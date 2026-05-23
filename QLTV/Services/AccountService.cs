using System.Linq;
using QLTV.Data;
using QLTV.Models;

namespace QLTV.Services
{
    public class AccountService : BaseService<Account>
    {
        /// <summary>
        /// Kiểm tra cặp username/password đúng hay không.
        /// </summary>
        public Account Authenticate(string username, string password)
        {
            using (LibraryDbContext db = new LibraryDbContext())
            {
                return db.Accounts
                    .FirstOrDefault(a => a.Username == username && a.Password == password);
            }
        }

        /// <summary>
        /// Đổi mật khẩu cho tài khoản. Trả về true nếu thành công.
        /// </summary>
        public bool ChangePassword(string username, string oldPassword, string newPassword)
        {
            using (LibraryDbContext db = new LibraryDbContext())
            {
                var account = db.Accounts
                    .FirstOrDefault(a => a.Username == username && a.Password == oldPassword);

                if (account == null)
                    return false;

                account.Password = newPassword;
                db.SaveChanges();
                return true;
            }
        }

        /// <summary>
        /// Kiểm tra mật khẩu hiện tại của một username.
        /// </summary>
        public bool VerifyPassword(string username, string password)
        {
            using (LibraryDbContext db = new LibraryDbContext())
            {
                return db.Accounts.Any(a => a.Username == username && a.Password == password);
            }
        }
    }
}
