using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows.Forms;
using QLTV.Models;
using QLTV.Services;

namespace QLTV
{
    public partial class frmBorrow : Form
    {
        private readonly ReaderService _readerService = new ReaderService();
        private readonly EmployeeService _employeeService = new EmployeeService();
        private readonly BookService _bookService = new BookService();
        private readonly BorrowService _borrowService = new BorrowService();

        private readonly BindingList<BorrowItem> _cart = new BindingList<BorrowItem>();
        private List<Book> _books = new List<Book>();

        public frmBorrow()
        {
            InitializeComponent();
        }

        private void frmBorrow_Load(object sender, EventArgs e)
        {
            UIService.SetGridStyle(dgvCart);
            ConfigureGrid();
            LoadCombos();

            dtpBorrowDate.Value = DateTime.Now;
            dgvCart.DataSource = _cart;
            UpdateTotal();
        }

        private void ConfigureGrid()
        {
            dgvCart.AllowUserToAddRows = false;
            dgvCart.AllowUserToDeleteRows = true;
            dgvCart.ReadOnly = true;
            dgvCart.AutoGenerateColumns = false;
            dgvCart.Columns.Clear();

            dgvCart.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "BookID",
                DataPropertyName = "BookID",
                HeaderText = "Mã sách",
                Width = 80
            });
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "BookTitle",
                DataPropertyName = "BookTitle",
                HeaderText = "Tên sách",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Author",
                DataPropertyName = "Author",
                HeaderText = "Tác giả",
                Width = 180
            });
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Quantity",
                DataPropertyName = "Quantity",
                HeaderText = "Số lượng",
                Width = 90
            });
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Available",
                DataPropertyName = "Available",
                HeaderText = "Còn lại",
                Width = 90
            });
        }

        private void LoadCombos()
        {
            try
            {
                cboReader.DisplayMember = "ReaderName";
                cboReader.ValueMember = "ReaderID";
                cboReader.DataSource = _readerService.Search();

                cboEmployee.DisplayMember = "EmployeeName";
                cboEmployee.ValueMember = "EmployeeID";
                cboEmployee.DataSource = _employeeService.GetAllOrdered();

                _books = _bookService.GetAllWithDetails();
                cboBook.DisplayMember = "BookTitle";
                cboBook.ValueMember = "BookID";
                cboBook.DataSource = _books;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể tải dữ liệu: " + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (cboBook.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn sách!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int bookID = (int)cboBook.SelectedValue;
            int qty = (int)numQuantity.Value;

            var book = _books.FirstOrDefault(b => b.BookID == bookID);
            if (book == null) return;

            // Đã có trong giỏ → cộng dồn
            var existing = _cart.FirstOrDefault(x => x.BookID == bookID);
            int totalRequested = qty + (existing?.Quantity ?? 0);

            if (totalRequested > book.Quantity)
            {
                MessageBox.Show(
                    $"Sách \"{book.BookTitle}\" chỉ còn {book.Quantity} cuốn.",
                    "Không đủ tồn kho",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (existing != null)
            {
                existing.Quantity = totalRequested;
                dgvCart.Refresh();
            }
            else
            {
                _cart.Add(new BorrowItem
                {
                    BookID = book.BookID,
                    BookTitle = book.BookTitle,
                    Author = book.Author,
                    Quantity = qty,
                    Available = book.Quantity
                });
            }

            numQuantity.Value = 1;
            UpdateTotal();
        }

        private void dgvCart_UserDeletingRow(object sender, DataGridViewRowCancelEventArgs e)
        {
            // Cho phép Delete row → BindingList tự xoá
        }

        private void dgvCart_UserDeletedRow(object sender, DataGridViewRowEventArgs e)
        {
            UpdateTotal();
        }

        private void UpdateTotal()
        {
            int total = _cart.Sum(c => c.Quantity);
            lblTotal.Text = "Tổng số cuốn: " + total;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (cboReader.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn độc giả!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (cboEmployee.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn nhân viên!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (_cart.Count == 0)
            {
                MessageBox.Show("Giỏ sách đang trống. Vui lòng thêm ít nhất 1 đầu sách!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int readerID = (int)cboReader.SelectedValue;
            int employeeID = (int)cboEmployee.SelectedValue;
            DateTime borrowDate = dtpBorrowDate.Value.Date;

            try
            {
                int id = _borrowService.CreateBorrow(readerID, employeeID, borrowDate, _cart);
                MessageBox.Show("Đã tạo phiếu mượn #" + id + " thành công!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Reset form
                _cart.Clear();
                UpdateTotal();
                _books = _bookService.GetAllWithDetails();
                cboBook.DataSource = _books;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể tạo phiếu mượn: " + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
