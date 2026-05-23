using System;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using QLTV.Services;

namespace QLTV
{
    public partial class frmReturn : Form
    {
        private readonly BorrowService _borrowService = new BorrowService();

        public frmReturn()
        {
            InitializeComponent();
        }

        private void frmReturn_Load(object sender, EventArgs e)
        {
            UIService.SetGridStyle(dgvBorrow);
            UIService.SetGridStyle(dgvDetail);
            ConfigureGrids();

            chkOnlyActive.Checked = true;
            dtpReturn.Value = DateTime.Now;
            LoadList();
        }

        private void ConfigureGrids()
        {
            dgvBorrow.AutoGenerateColumns = false;
            dgvBorrow.Columns.Clear();
            dgvBorrow.Columns.Add(new DataGridViewTextBoxColumn { Name = "BorrowID", DataPropertyName = "BorrowID", HeaderText = "Mã phiếu", Width = 90 });
            dgvBorrow.Columns.Add(new DataGridViewTextBoxColumn { Name = "ReaderName", DataPropertyName = "ReaderName", HeaderText = "Độc giả", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
            dgvBorrow.Columns.Add(new DataGridViewTextBoxColumn { Name = "EmployeeName", DataPropertyName = "EmployeeName", HeaderText = "Nhân viên", Width = 180 });
            dgvBorrow.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "BorrowDate",
                DataPropertyName = "BorrowDate",
                HeaderText = "Ngày mượn",
                Width = 130,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy", Padding = new Padding(5) }
            });
            dgvBorrow.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "ReturnDate",
                DataPropertyName = "ReturnDate",
                HeaderText = "Ngày trả",
                Width = 130,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy", Padding = new Padding(5), NullValue = "" }
            });
            dgvBorrow.Columns.Add(new DataGridViewTextBoxColumn { Name = "TotalBooks", DataPropertyName = "TotalBooks", HeaderText = "Số cuốn", Width = 90 });
            dgvBorrow.Columns.Add(new DataGridViewTextBoxColumn { Name = "Status", DataPropertyName = "Status", HeaderText = "Trạng thái", Width = 110 });

            dgvDetail.AutoGenerateColumns = false;
            dgvDetail.Columns.Clear();
            dgvDetail.Columns.Add(new DataGridViewTextBoxColumn { Name = "BookID", DataPropertyName = "BookID", HeaderText = "Mã sách", Width = 80 });
            dgvDetail.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "BookTitle",
                HeaderText = "Tên sách",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });
            dgvDetail.Columns.Add(new DataGridViewTextBoxColumn { Name = "Quantity", DataPropertyName = "Quantity", HeaderText = "Số lượng", Width = 100 });
        }

        private void LoadList()
        {
            try
            {
                string keyword = txtSearch.Text.Trim();
                bool onlyActive = chkOnlyActive.Checked;
                dgvBorrow.DataSource = _borrowService.Search(keyword, onlyActive);
                LoadDetailForCurrent();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể tải danh sách: " + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadDetailForCurrent()
        {
            dgvDetail.Rows.Clear();
            lblFee.Text = "Phí: 0 đ";

            if (dgvBorrow.CurrentRow == null) return;

            var view = dgvBorrow.CurrentRow.DataBoundItem as BorrowView;
            if (view == null) return;

            var details = _borrowService.GetDetails(view.BorrowID);
            foreach (var d in details)
            {
                int idx = dgvDetail.Rows.Add();
                var row = dgvDetail.Rows[idx];
                row.Cells["BookID"].Value = d.BookID;
                row.Cells["BookTitle"].Value = d.Book?.BookTitle ?? "(không rõ)";
                row.Cells["Quantity"].Value = d.Quantity;
            }

            // Ước tính phí
            DateTime end = view.ReturnDate ?? dtpReturn.Value.Date;
            int days = (int)(end.Date - view.BorrowDate.Date).TotalDays;
            int lateDays = days - FeeConfig.StandardBorrowDays;
            decimal baseFee = view.TotalBooks * FeeConfig.BookFee;
            decimal lateFee = lateDays > 0 ? lateDays * FeeConfig.LateFeePerDay * view.TotalBooks : 0m;
            decimal total = baseFee + lateFee;

            CultureInfo vi = new CultureInfo("vi-VN");
            string lateInfo = lateDays > 0 ? $" (trễ {lateDays} ngày)" : "";
            lblFee.Text = $"Phí mượn: {baseFee.ToString("N0", vi)} đ · Phí trễ: {lateFee.ToString("N0", vi)} đ{lateInfo} · TỔNG: {total.ToString("N0", vi)} đ";
        }

        private void dgvBorrow_SelectionChanged(object sender, EventArgs e)
        {
            LoadDetailForCurrent();
        }

        private void btnReturn_Click(object sender, EventArgs e)
        {
            if (dgvBorrow.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn phiếu cần trả!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var view = dgvBorrow.CurrentRow.DataBoundItem as BorrowView;
            if (view == null) return;

            if (view.ReturnDate.HasValue)
            {
                MessageBox.Show("Phiếu này đã được trả ngày "
                    + view.ReturnDate.Value.ToString("dd/MM/yyyy") + ".",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult dr = MessageBox.Show(
                $"Xác nhận trả phiếu #{view.BorrowID} của \"{view.ReaderName}\"?\n" +
                $"Số cuốn: {view.TotalBooks}\n" +
                $"Ngày trả: {dtpReturn.Value:dd/MM/yyyy}",
                "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dr != DialogResult.Yes) return;

            try
            {
                _borrowService.ReturnBorrow(view.BorrowID, dtpReturn.Value.Date);
                MessageBox.Show("Đã trả sách thành công!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadList();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể trả sách: " + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadList();
        }

        private void txtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                LoadList();
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
        }

        private void chkOnlyActive_CheckedChanged(object sender, EventArgs e)
        {
            LoadList();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
