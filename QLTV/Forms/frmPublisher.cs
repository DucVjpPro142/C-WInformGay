using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using QLTV.Models;
using QLTV.Services;

namespace QLTV
{
    public partial class frmPublisher : Form
    {
        private SaveMode _saveMode = SaveMode.Insert;
        private PublisherService publisherService = new PublisherService();
        public frmPublisher() { InitializeComponent(); }
        private void frmPublisher_Load(object sender, EventArgs e)
        {
            UIService.SetInputsEnabled(this, false);
            UIService.SetButtonsEnabled(this, false);
            UIService.StyleButtons(this);
            UIService.SetGridStyle(dgvPublisher);
            LoadData();
            UIService.SetGridHeader(dgvPublisher, "Mã NXB", "Tên nhà xuất bản", "Địa chỉ", "Điện thoại", "Email");
        }
        private void btnNew_Click(object sender, EventArgs e)
        {
            _saveMode = SaveMode.Insert;
            UIService.ClearInputs(this);
            UIService.SetInputsEnabled(this, true);
            UIService.SetButtonsEnabled(this, true);
            txtPublisherName.Focus();
        }
        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvPublisher.CurrentRow == null) return;
            _saveMode = SaveMode.Update;
            UIService.SetInputsEnabled(this, true);
            UIService.SetButtonsEnabled(this, true);
            txtPublisherName.Focus();
        }
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvPublisher.CurrentRow == null) return;
            if (UIService.ConfirmDelete() == false) return;

            int publisherID = GetCurrentID();

            if (IsUsed(publisherID))
            {
                MessageBox.Show("Không thể xóa NXB này vì đã có sách liên quan!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DeleteData(publisherID);
            LoadData();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateInput()) return;

            string publisherName = txtPublisherName.Text.Trim();
            string address = txtAddress.Text.Trim();
            string phone = txtPhone.Text;
            string email = txtEmail.Text;

            if (_saveMode == SaveMode.Insert)
            {
                if (NameExists(publisherName))
                {
                    MessageBox.Show("Tên nhà xuất bản đã tồn tại!",
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                    txtPublisherName.Focus();
                    return;
                }

                InsertData(publisherName, address, phone, email);
            }
            else
            {
                if (dgvPublisher.CurrentRow == null) return;

                int publisherID = GetCurrentID();

                if (NameExists(publisherName, publisherID))
                {
                    MessageBox.Show("Tên nhà xuất bản đã tồn tại!",
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                    txtPublisherName.Focus();
                    return;
                }

                UpdateData(publisherID, publisherName, address, phone, email);
            }

            LoadData();

            UIService.SetInputsEnabled(this, false);
            UIService.SetButtonsEnabled(this, false);
        }
        private void btnCancel_Click(object sender, EventArgs e)
        {
            UIService.SetInputsEnabled(this, false);
            UIService.SetButtonsEnabled(this, false);
            BindData();
        }
        private void txtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) { LoadData(); e.Handled = true; e.SuppressKeyPress = true; }
        }
        private void dgvPublisher_SelectionChanged(object sender, EventArgs e) { BindData(); }
        private void btnClose_Click(object sender, EventArgs e) { Close(); }
        private void txtPublisherName_KeyDown(object sender, KeyEventArgs e) { UIService.MoveFocus((Control)sender, e); }
        private void txtAddress_KeyDown(object sender, KeyEventArgs e) { UIService.MoveFocus((Control)sender, e); }
        private void txtPhone_KeyDown(object sender, KeyEventArgs e) { UIService.MoveFocus((Control)sender, e); }
        private void txtEmail_KeyDown(object sender, KeyEventArgs e) { UIService.MoveFocus((Control)sender, e); }
        private bool ValidateInput()
        {
            if (!UIService.Require(txtPublisherName, "Yêu cầu phải nhập tên nhà xuất bản!")) return false;
            if (!UIService.Require(txtAddress, "Yêu cầu phải nhập địa chỉ!")) return false;
            if (!UIService.Require(txtPhone, "Yêu cầu phải nhập điện thoại!")) return false;
            return true;
        }
        private bool IsUsed(int publisherID) { return publisherService.IsUsed(publisherID); }
        private bool NameExists(string publisherName, int publisherID = 0) { return publisherService.NameExists(publisherName, publisherID); }
        private void LoadData()
        {
            string keyword = txtSearch.Text;
            int type = rdoPublisherName.Checked ? 1 : 2;
            dgvPublisher.DataSource = publisherService.Search(keyword, type);
        }
        private void BindData()
        {
            if (dgvPublisher.CurrentRow == null) return;
            txtPublisherName.Text = dgvPublisher.CurrentRow.Cells["PublisherName"].Value?.ToString();
            txtAddress.Text = dgvPublisher.CurrentRow.Cells["Address"].Value?.ToString();
            txtPhone.Text = dgvPublisher.CurrentRow.Cells["Phone"].Value?.ToString();
            txtEmail.Text = dgvPublisher.CurrentRow.Cells["Email"].Value?.ToString();
        }
        private void InsertData(string publisherName, string address, string phone, string email)
        {
            Publisher publisher = new Publisher { PublisherName = publisherName, Address = address, Phone = phone, Email = email };
            publisherService.Add(publisher);
        }
        private void UpdateData(int publisherID, string publisherName, string address, string phone, string email)
        {
            Publisher publisher = new Publisher { PublisherID = publisherID, PublisherName = publisherName, Address = address, Phone = phone, Email = email };
            publisherService.Update(publisher);
        }
        private void DeleteData(int publisherID) { publisherService.Delete(publisherID); }
        private int GetCurrentID()
        {
            if (dgvPublisher.CurrentRow == null) return 0;
            int row = dgvPublisher.CurrentRow.Index;
            return Convert.ToInt32(dgvPublisher.Rows[row].Cells["PublisherID"].Value);
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void tlpSearch_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}

