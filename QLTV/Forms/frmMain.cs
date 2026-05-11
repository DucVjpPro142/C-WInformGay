using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QLTV
{
    public partial class frmMain : Form
    {
        public frmMain() { InitializeComponent(); }
        private void frmMain_Load(object sender, EventArgs e)
        {
            ShowDashboard();
        }

        private void ShowDashboard()
        {
            pnlMain.Controls.Clear();
            pnlMain.BackColor = Color.FromArgb(245, 247, 250); // Màu nền xám nhạt hiện đại
            pnlMain.BackgroundImage = null;

            // Title Label
            Label lblWelcome = new Label();
            lblWelcome.Text = "TỔNG QUAN HỆ THỐNG THƯ VIỆN";
            lblWelcome.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            lblWelcome.ForeColor = Color.FromArgb(41, 128, 185);
            lblWelcome.AutoSize = true;
            lblWelcome.Location = new Point(50, 40);
            lblWelcome.BackColor = Color.Transparent;
            pnlMain.Controls.Add(lblWelcome);

            // Fetch Statistics
            int totalBooks = 0, totalReaders = 0, totalCategories = 0, totalPublishers = 0;
            try
            {
                using (var db = new QLTV.Data.LibraryDbContext())
                {
                    totalBooks = db.Books.Count();
                    totalReaders = db.Readers.Count();
                    totalCategories = db.Categories.Count();
                    totalPublishers = db.Publishers.Count();
                }
            }
            catch { } // Ignore DB errors if not setup

            // Create Cards layout
            FlowLayoutPanel flpCards = new FlowLayoutPanel();
            flpCards.Location = new Point(50, 120);
            flpCards.Size = new Size(pnlMain.Width - 100, pnlMain.Height - 150);
            flpCards.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
            flpCards.BackColor = Color.Transparent;
            pnlMain.Controls.Add(flpCards);

            // Add Cards
            flpCards.Controls.Add(CreateStatCard("Tổng số Đầu Sách", totalBooks.ToString(), Color.FromArgb(41, 128, 185)));
            flpCards.Controls.Add(CreateStatCard("Độc giả Đăng ký", totalReaders.ToString(), Color.FromArgb(46, 204, 113)));
            flpCards.Controls.Add(CreateStatCard("Thể loại Sách", totalCategories.ToString(), Color.FromArgb(243, 156, 18)));
            flpCards.Controls.Add(CreateStatCard("Nhà Xuất Bản", totalPublishers.ToString(), Color.FromArgb(155, 89, 182)));
        }

        private Panel CreateStatCard(string title, string value, Color bgColor)
        {
            Panel card = new Panel();
            card.Size = new Size(250, 150);
            card.Margin = new Padding(15);
            card.BackColor = bgColor;
            card.BorderStyle = BorderStyle.None;

            Label lblValue = new Label();
            lblValue.Text = value;
            lblValue.Font = new Font("Segoe UI", 36F, FontStyle.Bold);
            lblValue.ForeColor = Color.White;
            lblValue.Dock = DockStyle.Fill;
            lblValue.TextAlign = ContentAlignment.MiddleCenter;
            card.Controls.Add(lblValue);

            Label lblTitle = new Label();
            lblTitle.Text = title;
            lblTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblTitle.ForeColor = Color.WhiteSmoke;
            lblTitle.Dock = DockStyle.Bottom;
            lblTitle.Height = 40;
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            card.Controls.Add(lblTitle);

            // Click effect
            card.Cursor = Cursors.Hand;
            // Fix click propagation
            EventHandler clickHandler = (s, e) => {
                if (title.Contains("Đầu Sách")) { /* Open Book form */ }
                else if (title.Contains("Độc giả")) mnuReader_Click(null, null);
                else if (title.Contains("Thể loại")) mnuCategory_Click(null, null);
                else if (title.Contains("Xuất Bản")) mnuPublisher_Click(null, null);
            };
            card.Click += clickHandler;
            lblValue.Click += clickHandler;
            lblTitle.Click += clickHandler;

            return card;
        }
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

        private void mnuLogout_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Bạn có muốn tiếp tục không?", "Xác nhận",
                                                  MessageBoxButtons.YesNo,
                                                  MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                this.Hide();
                frmLogin login = new frmLogin();
                if (login.ShowDialog() == DialogResult.OK)
                {
                    pnlMain.Controls.Clear();
                    this.Show();
                }
                else
                {
                    Application.Exit();
                }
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
            if (child.Dock == DockStyle.None)
            {
                child.Left = (pnlMain.Width - child.Width) / 2;
                child.Top = (pnlMain.Height - child.Height) / 2;
            }
        }
    }
}


