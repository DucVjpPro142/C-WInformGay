using System;
using System.Windows.Forms;
using QLTV.Services;

namespace QLTV
{
    public partial class frmChangePassword : Form
    {
        private readonly AccountService accountService = new AccountService();

        public frmChangePassword()
        {
            InitializeComponent();
        }

        private void frmChangePassword_Load(object sender, EventArgs e)
        {
            // Hiển thị tên đăng nhập từ phiên hiện tại (chỉ đọc)
            txtUsername.Text = AppSession.IsLoggedIn
                ? AppSession.CurrentUsername
                : string.Empty;

            txtOld.Focus();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!AppSession.IsLoggedIn)
            {
                MessageBox.Show("Phiên đăng nhập đã hết hạn. Vui lòng đăng nhập lại!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ValidateInput()) return;

            string username = AppSession.CurrentUsername;
            string oldPwd = txtOld.Text;
            string newPwd = txtNew.Text;

            // Kiểm tra mật khẩu cũ
            if (!accountService.VerifyPassword(username, oldPwd))
            {
                MessageBox.Show("Mật khẩu cũ không đúng!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtOld.Focus();
                txtOld.SelectAll();
                return;
            }

            if (oldPwd == newPwd)
            {
                MessageBox.Show("Mật khẩu mới phải khác mật khẩu cũ!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNew.Focus();
                txtNew.SelectAll();
                return;
            }

            try
            {
                bool ok = accountService.ChangePassword(username, oldPwd, newPwd);
                if (!ok)
                {
                    MessageBox.Show("Đổi mật khẩu không thành công!",
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Cập nhật lại session
                if (AppSession.CurrentAccount != null)
                    AppSession.CurrentAccount.Password = newPwd;

                MessageBox.Show("Đổi mật khẩu thành công!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi đổi mật khẩu: " + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            Close();
        }

        private void chkShow_CheckedChanged(object sender, EventArgs e)
        {
            char ch = chkShow.Checked ? '\0' : '*';
            txtOld.PasswordChar = ch;
            txtNew.PasswordChar = ch;
            txtConfirm.PasswordChar = ch;
        }

        private void txt_KeyDown(object sender, KeyEventArgs e)
        {
            UIService.MoveFocus((Control)sender, e);
        }

        private bool ValidateInput()
        {
            if (!UIService.Require(txtOld, "Yêu cầu phải nhập mật khẩu cũ!")) return false;
            if (!UIService.Require(txtNew, "Yêu cầu phải nhập mật khẩu mới!")) return false;
            if (!UIService.Require(txtConfirm, "Yêu cầu phải nhập lại mật khẩu mới!")) return false;

            string newPwd = txtNew.Text;
            string confirm = txtConfirm.Text;

            if (newPwd.Length < 6)
            {
                MessageBox.Show("Mật khẩu mới phải có ít nhất 6 ký tự!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtNew.Focus();
                return false;
            }

            if (newPwd.Length > 250)
            {
                MessageBox.Show("Mật khẩu mới không dài hơn 250 ký tự!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtNew.Focus();
                return false;
            }

            if (newPwd != confirm)
            {
                MessageBox.Show("Mật khẩu nhập lại không khớp!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtConfirm.Focus();
                txtConfirm.SelectAll();
                return false;
            }

            return true;
        }

        private void txtUsername_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
