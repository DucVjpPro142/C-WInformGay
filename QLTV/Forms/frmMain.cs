using System;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using QLTV.Services;

namespace QLTV
{
    public partial class frmMain : Form
    {
        private readonly BorrowService _borrowService = new BorrowService();

        public frmMain() { InitializeComponent(); }

        private void frmMain_Load(object sender, EventArgs e)
        {
            ShowDashboard();
        }

        // ============================================================
        // DASHBOARD
        // ============================================================
        private void ShowDashboard()
        {
            pnlMain.Controls.Clear();
            pnlMain.BackColor = Color.FromArgb(245, 247, 250);
            pnlMain.BackgroundImage = null;
            pnlMain.AutoScroll = true;

            // ----- Hero header (chào mừng + ngày tháng) -----
            RoundedPanel hero = new RoundedPanel
            {
                CornerRadius = 18,
                BackColor = Color.FromArgb(41, 128, 185),
                Width = pnlMain.ClientSize.Width - 60,
                Height = 110,
                Location = new Point(30, 25),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };

            string greeting = GetGreeting();
            string user = AppSession.IsLoggedIn ? AppSession.CurrentUsername : "Quản trị viên";

            Label lblHi = new Label
            {
                Text = greeting + ", " + user + "!",
                Font = new Font("Segoe UI", 22F, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.Transparent,
                AutoSize = true,
                Location = new Point(28, 18)
            };
            Label lblSub = new Label
            {
                Text = "Chào mừng quay lại Hệ thống Quản lý Thư viện · "
                       + DateTime.Now.ToString("dddd, dd/MM/yyyy", new CultureInfo("vi-VN")),
                Font = new Font("Segoe UI", 11F, FontStyle.Regular),
                ForeColor = Color.FromArgb(220, 235, 245),
                BackColor = Color.Transparent,
                AutoSize = true,
                Location = new Point(30, 65)
            };
            hero.Controls.Add(lblHi);
            hero.Controls.Add(lblSub);
            pnlMain.Controls.Add(hero);

            // ----- Lấy dữ liệu thống kê -----
            int totalBooks = 0, totalReaders = 0, totalCategories = 0, totalPublishers = 0;
            int monthBorrowCount = 0;
            decimal monthRevenue = 0m;
            try
            {
                using (var db = new QLTV.Data.LibraryDbContext())
                {
                    totalBooks = db.Books.Count();
                    totalReaders = db.Readers.Count();
                    totalCategories = db.Categories.Count();
                    totalPublishers = db.Publishers.Count();
                }

                var now = DateTime.Now;
                DateTime from = new DateTime(now.Year, now.Month, 1);
                DateTime to = from.AddMonths(1).AddDays(-1);
                monthRevenue = _borrowService.GetTotalRevenue(from, to, out monthBorrowCount);
            }
            catch { }

            // ----- Hàng thẻ thống kê -----
            FlowLayoutPanel flpCards = new FlowLayoutPanel
            {
                Location = new Point(30, 150),
                Size = new Size(pnlMain.ClientSize.Width - 60, 200),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                BackColor = Color.Transparent,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = true
            };
            pnlMain.Controls.Add(flpCards);

            flpCards.Controls.Add(BuildStatCard("📚", "Tổng đầu sách", totalBooks.ToString("N0"),
                Color.FromArgb(41, 128, 185), () => mnuCategory_Click(null, null)));
            flpCards.Controls.Add(BuildStatCard("👤", "Độc giả", totalReaders.ToString("N0"),
                Color.FromArgb(46, 204, 113), () => mnuReader_Click(null, null)));
            flpCards.Controls.Add(BuildStatCard("🏷️", "Thể loại", totalCategories.ToString("N0"),
                Color.FromArgb(243, 156, 18), () => mnuCategory_Click(null, null)));
            flpCards.Controls.Add(BuildStatCard("🏢", "Nhà xuất bản", totalPublishers.ToString("N0"),
                Color.FromArgb(155, 89, 182), () => mnuPublisher_Click(null, null)));
            flpCards.Controls.Add(BuildStatCard("💰",
                "Doanh thu tháng " + DateTime.Now.Month.ToString("D2"),
                monthRevenue.ToString("N0", new CultureInfo("vi-VN")) + " đ",
                Color.FromArgb(231, 76, 60), () => OpenChildForm(new frmRevenue(), ChildFormMode.Fill)));

            flpCards.Controls.Add(BuildStatCard("📖", "Mượn sách", "+",
                Color.FromArgb(52, 152, 219), () => OpenChildForm(new frmBorrow(), ChildFormMode.Fill)));
            flpCards.Controls.Add(BuildStatCard("↩️", "Trả sách", "•",
                Color.FromArgb(26, 188, 156), () => OpenChildForm(new frmReturn(), ChildFormMode.Fill)));

            // ----- Bảng "Phiếu mượn gần đây" -----
            RoundedPanel pnlRecent = new RoundedPanel
            {
                CornerRadius = 18,
                BackColor = Color.White,
                Location = new Point(30, 365),
                Size = new Size(pnlMain.ClientSize.Width - 60, pnlMain.ClientSize.Height - 395),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom,
                Padding = new Padding(20, 18, 20, 18)
            };
            Label lblRecentTitle = new Label
            {
                Text = "Phiếu mượn gần đây",
                Dock = DockStyle.Top,
                Height = 35,
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = Color.FromArgb(41, 128, 185),
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.MiddleLeft
            };
            DataGridView dgvRecent = new DataGridView
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White
            };
            UIService.SetGridStyle(dgvRecent);

            try
            {
                var recent = _borrowService.GetRecent(5)
                    .Select(b => new
                    {
                        Mã = b.BorrowID,
                        Độc_giả = b.Reader != null ? b.Reader.ReaderName : "—",
                        Ngày_mượn = b.BorrowDate.ToString("dd/MM/yyyy"),
                        Ngày_trả = b.ReturnDate.HasValue
                                    ? b.ReturnDate.Value.ToString("dd/MM/yyyy")
                                    : "(chưa trả)",
                        Số_cuốn = b.TotalBooks
                    })
                    .ToList();
                dgvRecent.DataSource = recent;
            }
            catch
            {
                Label lblEmpty = new Label
                {
                    Text = "Chưa có dữ liệu phiếu mượn",
                    Dock = DockStyle.Fill,
                    Font = new Font("Segoe UI", 11F, FontStyle.Italic),
                    ForeColor = Color.Gray,
                    TextAlign = ContentAlignment.MiddleCenter
                };
                pnlRecent.Controls.Add(lblEmpty);
                pnlRecent.Controls.Add(lblRecentTitle);
                pnlMain.Controls.Add(pnlRecent);
                return;
            }

            pnlRecent.Controls.Add(dgvRecent);
            pnlRecent.Controls.Add(lblRecentTitle);
            pnlMain.Controls.Add(pnlRecent);
        }

        private static string GetGreeting()
        {
            int h = DateTime.Now.Hour;
            if (h < 11) return "Chào buổi sáng";
            if (h < 13) return "Chúc buổi trưa vui vẻ";
            if (h < 18) return "Chào buổi chiều";
            return "Chào buổi tối";
        }

        private RoundedPanel BuildStatCard(string icon, string title, string value,
            Color bgColor, Action onClick)
        {
            RoundedPanel card = new RoundedPanel
            {
                CornerRadius = 16,
                Size = new Size(240, 170),
                Margin = new Padding(0, 0, 18, 0),
                BackColor = bgColor,
                Cursor = Cursors.Hand
            };

            Label lblIcon = new Label
            {
                Text = icon,
                Font = new Font("Segoe UI Emoji", 22F, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.Transparent,
                AutoSize = true,
                Location = new Point(20, 16)
            };
            Label lblTitle = new Label
            {
                Text = title,
                Font = new Font("Segoe UI", 11F, FontStyle.Regular),
                ForeColor = Color.FromArgb(240, 240, 240),
                BackColor = Color.Transparent,
                AutoSize = true,
                Location = new Point(20, 60)
            };
            Label lblValue = new Label
            {
                Text = value,
                Font = new Font("Segoe UI", 22F, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.Transparent,
                AutoSize = true,
                Location = new Point(20, 95)
            };

            card.Controls.Add(lblIcon);
            card.Controls.Add(lblTitle);
            card.Controls.Add(lblValue);

            EventHandler handler = (s, e) => onClick?.Invoke();
            card.Click += handler;
            lblIcon.Click += handler;
            lblTitle.Click += handler;
            lblValue.Click += handler;

            // Hiệu ứng hover
            Color baseColor = bgColor;
            Color hoverColor = ControlPaint.Light(bgColor, 0.15f);
            card.MouseEnter += (s, e) => card.BackColor = hoverColor;
            card.MouseLeave += (s, e) => card.BackColor = baseColor;
            foreach (Control c in card.Controls)
            {
                c.MouseEnter += (s, e) => card.BackColor = hoverColor;
                c.MouseLeave += (s, e) => card.BackColor = baseColor;
            }

            return card;
        }

        // ============================================================
        // CHILD FORM HOST
        // ============================================================
        private void OpenChildForm(Form child, ChildFormMode mode)
        {
            pnlMain.Controls.Clear();
            pnlMain.BackColor = Color.WhiteSmoke;
            child.TopLevel = false;
            child.FormBorderStyle = FormBorderStyle.None;
            child.AutoScaleMode = AutoScaleMode.Dpi;
            child.BackColor = Color.White;
            pnlMain.Controls.Add(child);
            if (mode == ChildFormMode.Fill) { child.Dock = DockStyle.Fill; }
            else
            {
                child.Dock = DockStyle.None;
                child.Left = (pnlMain.Width - child.Width) / 2;
                child.Top = (pnlMain.Height - child.Height) / 2;
            }
            child.Show();
        }

        private void mnuCategory_Click(object sender, EventArgs e) { OpenChildForm(new frmCategory(), ChildFormMode.Center); }
        private void mnuReader_Click(object sender, EventArgs e) { OpenChildForm(new frmReader(), ChildFormMode.Fill); }
        private void mnuPublisher_Click(object sender, EventArgs e) { OpenChildForm(new frmPublisher(), ChildFormMode.Fill); }
        private void mnuRevenue_Click(object sender, EventArgs e) { OpenChildForm(new frmRevenue(), ChildFormMode.Fill); }
        private void mnuBorrow_Click(object sender, EventArgs e) { OpenChildForm(new frmBorrow(), ChildFormMode.Fill); }
        private void mnuReturn_Click(object sender, EventArgs e) { OpenChildForm(new frmReturn(), ChildFormMode.Fill); }
        private void mnuDashboard_Click(object sender, EventArgs e) { ShowDashboard(); }

        private void mnuLogout_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Bạn có muốn tiếp tục không?", "Xác nhận",
                                                  MessageBoxButtons.YesNo,
                                                  MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                AppSession.Clear();
                this.Hide();
                frmLogin login = new frmLogin();
                if (login.ShowDialog() == DialogResult.OK)
                {
                    pnlMain.Controls.Clear();
                    this.Show();
                    ShowDashboard();
                }
                else
                {
                    Application.Exit();
                }
            }
        }

        private void mnuChangePassword_Click(object sender, EventArgs e)
        {
            using (frmChangePassword frm = new frmChangePassword())
            {
                frm.ShowDialog(this);
            }
        }

        private void mnuExit_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Bạn có muốn tiếp tục không?", "Xác nhận",
                                                  MessageBoxButtons.YesNo,
                                                  MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            stsLblTime.Text = "Time: " + DateTime.Now.ToString("HH:mm:ss - dd/MM/yyyy");
        }

        private void pnlMain_Resize(object sender, EventArgs e)
        {
            if (pnlMain.Controls.Count == 0) return;
            Control child = pnlMain.Controls[0];
            if (child.Dock == DockStyle.None && !(child is RoundedPanel))
            {
                child.Left = (pnlMain.Width - child.Width) / 2;
                child.Top = (pnlMain.Height - child.Height) / 2;
            }
        }

        private void mnuSystem_Click(object sender, EventArgs e) { }
    }
}
