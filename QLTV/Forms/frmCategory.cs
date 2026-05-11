using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using QLTV.Services;
using QLTV.Models;

namespace QLTV
{
    public partial class frmCategory : Form
    {
        private SaveMode _saveMode;
        private CategoryService categoryService = new CategoryService();
        public frmCategory()
        {
            InitializeComponent();
        }
        private void frmCategory_Load(object sender, EventArgs e)
        {     
            UIService.SetInputsEnabled(this, false);
            UIService.SetButtonsEnabled(this, false);
            UIService.StyleButtons(this);
            UIService.SetGridStyle(dgvCategory);
            LoadData();
            UIService.SetGridHeader(dgvCategory,"Mã thể loại","Tên thể loại","Mô tả");
        }
        private void btnNew_Click(object sender, EventArgs e)
        {
            _saveMode = SaveMode.Insert;
            UIService.ClearInputs(this);
            UIService.SetInputsEnabled(this, true);
            UIService.SetButtonsEnabled(this, true);            
            txtCategoryName.Focus();
        }        
        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvCategory.CurrentRow == null) return;
            _saveMode = SaveMode.Update;
            UIService.SetInputsEnabled(this, true);
            UIService.SetButtonsEnabled(this, true);
            txtCategoryName.Focus();
        }
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvCategory.CurrentRow == null) return;
            if (UIService.ConfirmDelete() == false) return;
            int categoryID = GetCurrentID();
            DeleteData(categoryID);
            LoadData();
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateInput()) return;
            string categoryName = txtCategoryName.Text.Trim();
            string description = txtDescription.Text.Trim();
            if (_saveMode == SaveMode.Insert)
            {
                InsertData(categoryName, description);
            }
            else
            {
                if (dgvCategory.CurrentRow == null) return;
                int categoryID = GetCurrentID();
                UpdateData(categoryID, categoryName, description);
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
            if (e.KeyCode == Keys.Enter)
            {
                LoadData();
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
        }
        private void dgvCategory_SelectionChanged(object sender, EventArgs e)
        {
            BindData();
        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
        private void txtCategoryName_KeyDown(object sender, KeyEventArgs e)
        {
            UIService.MoveFocus((Control)sender, e);
        }
        private void txtDescription_KeyDown(object sender, KeyEventArgs e)
        {
            UIService.MoveFocus((Control)sender, e);
        }
        private bool ValidateInput()
        {
            if (!UIService.Require(txtCategoryName, "YÃªu cáº§u pháº£i nháº­p tÃªn thá»ƒ loáº¡i!"))
                return false;
            if (!UIService.MaxLength(txtCategoryName, 50, "TÃªn thá»ƒ loáº¡i khÃ´ng dÃ i hÆ¡n 50 kÃ½ tá»±!"))
                return false;
            if (!UIService.MaxLength(txtDescription, 250, "MÃ´ táº£ khÃ´ng dÃ i hÆ¡n 250 kÃ½ tá»±!"))
                return false;
            return true;
        }
        private void LoadData()
        {
            string keyword = txtSearch.Text.Trim();
            dgvCategory.DataSource = categoryService.Search(keyword);
        }
        private void BindData()
        {
            if (dgvCategory.CurrentRow == null) return;
            txtCategoryName.Text = dgvCategory.CurrentRow.Cells["CategoryName"].Value?.ToString();
            txtDescription.Text = dgvCategory.CurrentRow.Cells["Description"].Value?.ToString();
        }
        private void InsertData(string categoryName, string description)
        {
            Category category = new Category
            {
                CategoryName = categoryName,
                Description = description
            };
            categoryService.Add(category);
        }
        private void UpdateData(int categoryID, string categoryName, string description)
        {
            Category category = new Category
            {
                CategoryID = categoryID,
                CategoryName = categoryName,
                Description = description
            };
            categoryService.Update(category);
        }
        private void DeleteData(int categoryID)
        {
            categoryService.Delete(categoryID);
        }
        private int GetCurrentID()
        {
            if (dgvCategory.CurrentRow == null) return 0;
            int row = dgvCategory.CurrentRow.Index;
            return Convert.ToInt32(dgvCategory.Rows[row].Cells["CategoryID"].Value);
        }
    }
}

