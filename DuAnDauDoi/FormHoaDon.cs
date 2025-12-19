using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Data.Entity;
using DuAnDauDoi.Models;

namespace DuAnDauDoi
{
    public partial class FormHoaDon : Form
    {
        private Ban _table;
        private Hoadon _currentHoadon;

        public FormHoaDon()
        {
            InitializeComponent();
        }

        // Constructor nhận đối tượng Bàn từ Form chính
        public FormHoaDon(Ban table) : this()
        {
            try
            {
                _table = table ?? throw new ArgumentNullException(nameof(table));

                lbBAN.Text = $"Số Bàn: {_table.Soban}";
                btnHuy.Click += (s, e) => Close();
                btnIn.Click += (s, e) => MessageBox.Show("Đã In.");
                btnIn.Click += (s, e) => Close();
                LoadExistingUnpaidOrder();
                lbTongTien.Text = $"Tổng Tiền: {CalculateTotal():N0} VND";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khởi tạo hóa đơn: " + ex.Message);
            }
        }

        private void LoadExistingUnpaidOrder()
        {
            dgvMon.Rows.Clear();

            using (var context = new Model1())
            {
                // EF6: Sử dụng Include để lấy thông tin Chi tiết hóa đơn và thông tin Món tương ứng
                // Cú pháp Include(h => h.Cthds.Select(c => c.Mon)) tùy thuộc vào Navigation Property trong Model1
                var hoadon = context.Hoadons
                    .Include("Cthds.MamonNavigation") // Load danh sách CTHD và đối tượng Mon bên trong mỗi CTHD
                    .Where(h => h.Maban == _table.Maban && h.Status == 0) // Giả định Status = 0 là chưa thanh toán
                    .OrderByDescending(h => h.Mahd) // EF6 thường dùng mã hoặc ngày để sắp xếp
                    .FirstOrDefault();

                if (hoadon == null)
                {
                    _currentHoadon = null;
                    return;
                }

                _currentHoadon = hoadon;

                foreach (var cthd in hoadon.Cthds)
                {
                    var mon = cthd.MamonNavigation;
                    decimal unitPrice = mon?.Giamon ?? 0m;
                    decimal lineTotal = unitPrice * (cthd.Sl ?? 0);

                    int idx = dgvMon.Rows.Add(
                        mon?.Tenmon ?? $"MÃ MÓN: {cthd.Mamon}", // Cột Tên món
                        cthd.Sl,                               // Cột Số lượng
                        lineTotal                             // Cột Thành tiền
                    );

                    // Lưu đối tượng chi tiết hóa đơn vào Tag để xử lý nếu cần (ví dụ: cập nhật số lượng)
                    dgvMon.Rows[idx].Tag = cthd;
                }
            }
        }

        // Hàm tính tổng tiền từ DataGridView
        private decimal CalculateTotal()
        {
            decimal total = 0m;
            foreach (DataGridViewRow row in dgvMon.Rows)
            {
                if (row.IsNewRow) continue;

                var val = row.Cells["ColGia"].Value; // Đảm bảo tên cột trong Designer là "ColGia"
                if (val == null) continue;

                if (val is decimal d) total += d;
                else if (val is double db) total += Convert.ToDecimal(db);
                else if (val is int i) total += Convert.ToDecimal(i);
                else
                {
                    string s = val.ToString().Replace(",", "");
                    if (decimal.TryParse(s, out decimal parsed)) total += parsed;
                }
            }
            return total;
        }

    }
}