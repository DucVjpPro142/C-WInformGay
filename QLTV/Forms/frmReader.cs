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
    public partial class frmReader : Form
    {
        private SaveMode _saveMode = SaveMode.Insert;
        private ReaderService readerService = new ReaderService();
        public frmReader() { InitializeComponent(); }
        private void frmReader_Load(object sender, EventArgs e)
        {
            UIService.SetInputsEnabled(this, false);
            UIService.SetButtonsEnabled(this, false);
            UIService.StyleButtons(this);
            UIService.SetGridStyle(dgvReader);
            LoadData();
            UIService.SetGridHeader(dgvReader, "Mã ĐG", "Tên độc giả", "Địa chỉ", "Điện thoại", "Email", "Số lần mượn");
        }
        private void btnNew_Click(object sender, EventArgs e)
        {
            _saveMode = SaveMode.Insert;
            UIService.ClearInputs(this);
            UIService.SetInputsEnabled(this, true);
            UIService.SetButtonsEnabled(this, true);
            txtReaderName.Focus();
        }
        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvReader.CurrentRow == null) return;
            _saveMode = SaveMode.Update;
            UIService.SetInputsEnabled(this, true);
            UIService.SetButtonsEnabled(this, true);
            txtReaderName.Focus();
        }
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvReader.CurrentRow == null) return;
            if (UIService.ConfirmDelete() == false) return;
            int readerID = GetCurrentID();
            if (IsUsed(readerID))
            {
                MessageBox.Show("KhÃ´ng thá»ƒ xÃ³a Ä‘á»™c giáº£ nÃ y vÃ¬ Ä‘Ã£ cÃ³ phiáº¿u mÆ°á»£n!",
                    "ThÃ´ng bÃ¡o", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            DeleteData(readerID);
            LoadData();
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateInput()) return;
            string readerName = txtReaderName.Text.Trim();
            string address = txtAddress.Text.Trim();
            string phone = txtPhone.Text;
            string email = txtEmail.Text;
            int borrowCount = Convert.ToInt32(txtBorrowCount.Text);
            if (_saveMode == SaveMode.Insert)
            {
                if (PhoneExists(phone))
                {
                    MessageBox.Show("Sá»‘ Ä‘iá»‡n thoáº¡i Ä‘Ã£ tá»“n táº¡i!", "ThÃ´ng bÃ¡o", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtPhone.Focus();
                    return;
                }
                InsertData(readerName, address, phone, email, borrowCount);
            }
            else
            {
                if (dgvReader.CurrentRow == null) return;
                int readerID = GetCurrentID();
                if (PhoneExists(phone, readerID))
                {
                    MessageBox.Show("Sá»‘ Ä‘iá»‡n thoáº¡i Ä‘Ã£ tá»“n táº¡i!", "ThÃ´ng bÃ¡o", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtPhone.Focus();
                    return;
                }
                UpdateData(readerID, readerName, address, phone, email, borrowCount);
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
        private void dgvReader_SelectionChanged(object sender, EventArgs e) { BindData(); }
        private void btnClose_Click(object sender, EventArgs e) { Close(); }
        private void txtReaderName_KeyDown(object sender, KeyEventArgs e) { UIService.MoveFocus((Control)sender, e); }
        private void txtAddress_KeyDown(object sender, KeyEventArgs e) { UIService.MoveFocus((Control)sender, e); }
        private void txtPhone_KeyDown(object sender, KeyEventArgs e) { UIService.MoveFocus((Control)sender, e); }
        private void txtEmail_KeyDown(object sender, KeyEventArgs e) { UIService.MoveFocus((Control)sender, e); }
        private void txtBorrowCount_KeyDown(object sender, KeyEventArgs e) { UIService.MoveFocus((Control)sender, e); }
        private bool ValidateInput()
        {
            if (!UIService.Require(txtReaderName, "YÃªu cáº§u pháº£i nháº­p tÃªn Ä‘á»™c giáº£!")) return false;
            if (!UIService.Require(txtAddress, "YÃªu cáº§u pháº£i nháº­p Ä‘á»‹a chá»‰!")) return false;
            if (!UIService.Require(txtPhone, "YÃªu cáº§u pháº£i nháº­p Ä‘iá»‡n thoáº¡i!")) return false;
            if (!UIService.IsNumber(txtBorrowCount, "Sá»‘ láº§n mÆ°á»£n pháº£i lÃ  sá»‘!")) return false;
            return true;
        }
        private bool IsUsed(int readerID) { return readerService.IsUsed(readerID); }
        private bool PhoneExists(string phone, int readerID = 0) { return readerService.PhoneExists(phone, readerID); }
        private void LoadData()
        {
            string keyword = txtSearch.Text.Trim();
            int type = rdoReaderName.Checked ? 1 : 2;
            dgvReader.DataSource = readerService.Search(keyword, type);
        }
        private void BindData()
        {
            if (dgvReader.CurrentRow == null) { UIService.ClearInputs(this); return; }
            txtReaderName.Text = dgvReader.CurrentRow.Cells["ReaderName"].Value?.ToString() ?? "";
            txtAddress.Text = dgvReader.CurrentRow.Cells["Address"].Value?.ToString() ?? "";
            txtPhone.Text = dgvReader.CurrentRow.Cells["Phone"].Value?.ToString() ?? "";
            txtEmail.Text = dgvReader.CurrentRow.Cells["Email"].Value?.ToString() ?? "";
            txtBorrowCount.Text = dgvReader.CurrentRow.Cells["BorrowCount"].Value?.ToString() ?? "";
        }
        private void InsertData(string readerName, string address, string phone, string email, int borrowCount)
        {
            Reader reader = new Reader { ReaderName = readerName, Address = address, Phone = phone, Email = email, BorrowCount = borrowCount };
            readerService.Add(reader);
        }
        private void UpdateData(int readerID, string readerName, string address, string phone, string email, int borrowCount)
        {
            Reader reader = new Reader { ReaderID = readerID, ReaderName = readerName, Address = address, Phone = phone, Email = email, BorrowCount = borrowCount };
            readerService.Update(reader);
        }
        private void DeleteData(int readerID) { readerService.Delete(readerID); }
        private int GetCurrentID()
        {
            if (dgvReader.CurrentRow == null) return 0;
            int row = dgvReader.CurrentRow.Index;
            return Convert.ToInt32(dgvReader.Rows[row].Cells["ReaderID"].Value);
        }
    }
}

