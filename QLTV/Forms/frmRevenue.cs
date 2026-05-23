using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using QLTV.Services;

namespace QLTV
{
    public partial class frmRevenue : Form
    {
        private readonly BorrowService borrowService = new BorrowService();
        private List<RevenueReportRow> _currentRows = new List<RevenueReportRow>();

        public frmRevenue()
        {
            InitializeComponent();
        }

        private void frmRevenue_Load(object sender, EventArgs e)
        {
            // Mặc định: từ đầu tháng hiện tại tới cuối tháng
            var now = DateTime.Now;
            dtpFrom.Value = new DateTime(now.Year, now.Month, 1);
            dtpTo.Value = new DateTime(now.Year, now.Month, DateTime.DaysInMonth(now.Year, now.Month));

            cboGroupBy.SelectedIndex = 0; // Theo ngày

            ConfigureGrid();
            LoadReport();
        }

        private void ConfigureGrid()
        {
            UIService.SetGridStyle(dgvReport);
            dgvReport.AutoGenerateColumns = false;
            dgvReport.Columns.Clear();

            dgvReport.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Period",
                DataPropertyName = "Period",
                HeaderText = "Kỳ"
            });
            dgvReport.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "BorrowCount",
                DataPropertyName = "BorrowCount",
                HeaderText = "Số phiếu"
            });
            dgvReport.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "TotalBooks",
                DataPropertyName = "TotalBooks",
                HeaderText = "Số cuốn"
            });
            dgvReport.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "BaseFee",
                DataPropertyName = "BaseFee",
                HeaderText = "Phí mượn (đ)",
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Format = "N0",
                    Alignment = DataGridViewContentAlignment.MiddleRight,
                    Padding = new Padding(5)
                }
            });
            dgvReport.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "LateFee",
                DataPropertyName = "LateFee",
                HeaderText = "Phí trễ hạn (đ)",
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Format = "N0",
                    Alignment = DataGridViewContentAlignment.MiddleRight,
                    ForeColor = System.Drawing.Color.FromArgb(231, 76, 60),
                    Padding = new Padding(5)
                }
            });
            dgvReport.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "TotalRevenue",
                DataPropertyName = "TotalRevenue",
                HeaderText = "Tổng doanh thu (đ)",
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Format = "N0",
                    Alignment = DataGridViewContentAlignment.MiddleRight,
                    Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold),
                    ForeColor = System.Drawing.Color.FromArgb(41, 128, 185),
                    Padding = new Padding(5)
                }
            });
        }

        private void btnView_Click(object sender, EventArgs e)
        {
            LoadReport();
        }

        private void LoadReport()
        {
            if (dtpFrom.Value.Date > dtpTo.Value.Date)
            {
                MessageBox.Show("Ngày bắt đầu phải nhỏ hơn hoặc bằng ngày kết thúc!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            RevenueGroupBy groupBy;
            switch (cboGroupBy.SelectedIndex)
            {
                case 1: groupBy = RevenueGroupBy.Month; break;
                case 2: groupBy = RevenueGroupBy.Year; break;
                default: groupBy = RevenueGroupBy.Day; break;
            }

            try
            {
                _currentRows = borrowService.GetRevenueReport(dtpFrom.Value, dtpTo.Value, groupBy);
                dgvReport.DataSource = null;
                dgvReport.DataSource = _currentRows;
                UpdateSummary();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể tải báo cáo: " + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateSummary()
        {
            int totalCount = _currentRows.Sum(r => r.BorrowCount);
            decimal totalBase = _currentRows.Sum(r => r.BaseFee);
            decimal totalLate = _currentRows.Sum(r => r.LateFee);
            decimal grandTotal = totalBase + totalLate;

            CultureInfo vi = new CultureInfo("vi-VN");
            lblSummaryCount.Text = "Số phiếu: " + totalCount.ToString("N0", vi);
            lblSummaryBase.Text = "Phí mượn: " + totalBase.ToString("N0", vi) + " đ";
            lblSummaryLate.Text = "Phí trễ hạn: " + totalLate.ToString("N0", vi) + " đ";
            lblSummaryTotal.Text = "TỔNG: " + grandTotal.ToString("N0", vi) + " đ";
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            if (_currentRows == null || _currentRows.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu để xuất!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (SaveFileDialog dlg = new SaveFileDialog())
            {
                dlg.Filter = "CSV file (*.csv)|*.csv";
                dlg.FileName = "BaoCaoDoanhThu_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".csv";
                if (dlg.ShowDialog() != DialogResult.OK) return;

                try
                {
                    var sb = new StringBuilder();
                    sb.AppendLine("Ky,So phieu,So cuon,Phi muon,Phi tre han,Tong doanh thu");
                    foreach (var r in _currentRows)
                    {
                        sb.AppendLine(string.Format("{0},{1},{2},{3},{4},{5}",
                            r.Period, r.BorrowCount, r.TotalBooks,
                            r.BaseFee, r.LateFee, r.TotalRevenue));
                    }
                    File.WriteAllText(dlg.FileName, sb.ToString(), Encoding.UTF8);

                    MessageBox.Show("Đã xuất báo cáo ra: " + dlg.FileName,
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi xuất file: " + ex.Message,
                        "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
