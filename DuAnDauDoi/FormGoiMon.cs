using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Entity; // Quan trọng: Dùng cho EF6
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using DuAnDauDoi.Models; // Namespace chứa Model1 của bạn

namespace DuAnDauDoi
{
    public partial class FormGoiMon : Form
    {
        private readonly Random _random = new Random();
        private const string Chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";

        // Sử dụng đối tượng Ban từ Model1
        private Ban _table;
        private Mon _selectedMon;

        // Filter combo
        private ComboBox cmbLoai = null;

        // Class hỗ trợ hiển thị Combobox
        private class LoaiItem
        {
            public int? Id { get; set; }
            public string Name { get; set; }
            public LoaiItem(int? id, string name) { Id = id; Name = name; }
        }

        // Constructor mặc định (để tránh lỗi Designer)
        public FormGoiMon()
        {
            InitializeComponent();
        }

        // Constructor chính nhận tham số là Bàn
        public FormGoiMon(Ban table)
        {
            InitializeComponent();
            _table = table;
            flowLayoutPanel1.AutoScroll = true;
            flowLayoutPanel1.WrapContents = true;
            // Hiển thị thông tin bàn (Lưu ý: Tên property phải khớp Model1, ví dụ Soban)
            lbBAN.Text = $"Số Bàn: {_table.Soban}";

            btnXacnhan.Click += BtnXacnhan_Click;
            btnHuy.Click += (s, e) => this.Close();
            lbSL.Click += lbSL_Click;

            // Chỉ chạy code tạo UI động khi ứng dụng đang chạy (không phải trong Designer)
            if (LicenseManager.UsageMode != LicenseUsageMode.Designtime)
            {
                LoadMonButtons(null);
            }
            cboLoaimon.SelectedIndexChanged += CboLoaimon_SelectedIndexChanged;

            // Load dữ liệu mặc định ban đầu
            LoadMonButtonsByTenLoai(null);
        }

        // --- CÁC HÀM HỖ TRỢ SINH MÃ ---

        private string GenerateRandomString(int length)
        {
            char[] stringChars = new char[length];
            for (int i = 0; i < length; i++)
            {
                stringChars[i] = Chars[_random.Next(Chars.Length)];
            }
            return new string(stringChars);
        }

        private string GenerateUniqueMahd(Model1 context, string prefix = "HD")
        {
            string newMahd;
            bool isDuplicate;
            const int randomLength = 3;

            do
            {
                string randomPart = GenerateRandomString(randomLength);
                newMahd = $"{prefix}{randomPart}";
                isDuplicate = context.Hoadons.Any(h => h.Mahd == newMahd);
            } while (isDuplicate);

            return newMahd;
        }
        // --- HIỂN THỊ NÚT MÓN ĂN ĐỘNG ---
        private void LoadMonButtons(int? maloaiFilter)
        {
            flowLayoutPanel1.Controls.Clear();
            using (var context = new Model1())
            {
                var query = context.Mons.AsQueryable();
                if (maloaiFilter.HasValue)
                    query = query.Where(m => m.Maloai == maloaiFilter.Value);

                var mons = query.ToList();

                foreach (var mon in mons)
                {
                    // Kiểm tra null cho giá món
                    var giaMonText = mon.Giamon.HasValue ? mon.Giamon.Value.ToString("N0") : "0";

                    var monButton = new Button
                    {
                        Width = 120,
                        Height = 80,
                        Margin = new Padding(8),
                        Text = $"{mon.Tenmon}\n{giaMonText} VND",
                        TextAlign = ContentAlignment.MiddleCenter,
                        Tag = mon, // Lưu object Mon vào Tag
                        BackColor = Color.WhiteSmoke
                    };
                    monButton.Click += MonButton_Click;
                    flowLayoutPanel1.Controls.Add(monButton);
                }
            }
        }
        // Sự kiện khi người dùng chọn item trong ComboBox
        private void CboLoaimon_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selectedCategory = cboLoaimon.Text;

            // Nếu chọn vị trí đầu tiên hoặc để trống thì hiển thị tất cả (tùy thiết lập của bạn)
            if (string.IsNullOrEmpty(selectedCategory))
            {
                LoadMonButtonsByTenLoai(null);
            }
            else
            {
                LoadMonButtonsByTenLoai(selectedCategory);
            }
        }

        // Hàm Load Button dựa trên Tên Loại Món
        private void LoadMonButtonsByTenLoai(string tenLoaiFilter)
        {
            flowLayoutPanel1.Controls.Clear();
            using (var context = new Model1())
            {
                // Liên kết bảng Mon với bảng Loaimon để lọc theo tên
                var query = context.Mons.Include(m => m.MaloaiNavigation).AsQueryable();

                if (!string.IsNullOrEmpty(tenLoaiFilter))
                {
                    // Lọc những món có tên loại khớp với text trong ComboBox
                    query = query.Where(m => m.MaloaiNavigation.Tenloai == tenLoaiFilter);
                }

                var mons = query.ToList();

                foreach (var mon in mons)
                {
                    var giaMonText = mon.Giamon.HasValue ? mon.Giamon.Value.ToString("N0") : "0";

                    var monButton = new Button
                    {
                        Width = 120,
                        Height = 80,
                        Margin = new Padding(8),
                        Text = $"{mon.Tenmon}\n{giaMonText} VND",
                        TextAlign = ContentAlignment.MiddleCenter,
                        Tag = mon,
                        BackColor = Color.WhiteSmoke
                    };
                    monButton.Click += MonButton_Click;
                    flowLayoutPanel1.Controls.Add(monButton);
                }
            }
        }

        private void MonButton_Click(object sender, EventArgs e)
        {
            if (!(sender is Button clickedButton)) return;

            // Reset màu nút cũ
            var prevButton = flowLayoutPanel1.Controls.OfType<Button>()
                .FirstOrDefault(b => b.BackColor == Color.DodgerBlue);

            if (prevButton != null && prevButton != clickedButton)
            {
                prevButton.BackColor = Color.WhiteSmoke;
            }

            // Xử lý nút mới click
            if (clickedButton.BackColor == Color.DodgerBlue)
            {
                // Bỏ chọn
                _selectedMon = null;
                clickedButton.BackColor = Color.WhiteSmoke;
                txtSL.Clear();
            }
            else
            {
                // Chọn
                _selectedMon = clickedButton.Tag as Mon;
                clickedButton.BackColor = Color.DodgerBlue;
                txtSL.Text = "1";
                txtSL.Focus();
            }
        }

        private void lbSL_Click(object sender, EventArgs e)
        {
            if (_selectedMon == null)
            {
                MessageBox.Show("Vui lòng chọn món trước.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtSL.Text.Trim(), out var qtyToAdd) || qtyToAdd == 0)
            {
                MessageBox.Show("Số lượng phải là số nguyên khác 0.", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSL.Focus();
                return;
            }

            var unitPrice = _selectedMon.Giamon ?? 0m;
            DataGridViewRow existingRow = null;

            // 1. Kiểm tra món đã có trong Grid chưa
            foreach (DataGridViewRow row in dgvMon.Rows)
            {
                if (row.IsNewRow) continue;
                if (row.Tag is Mon mon && mon.Mamon == _selectedMon.Mamon)
                {
                    existingRow = row;
                    break;
                }
            }

            // 2. Cập nhật hoặc Thêm mới
            if (existingRow != null)
            {
                int currentQty = int.Parse(existingRow.Cells["ColSl"].Value.ToString());
                var newQty = currentQty + qtyToAdd;

                if (newQty <= 0)
                {
                    dgvMon.Rows.Remove(existingRow);
                }
                else
                {
                    existingRow.Cells["ColSl"].Value = newQty;
                    existingRow.Cells["ColGia"].Value = unitPrice * newQty;
                }
            }
            else if (qtyToAdd > 0)
            {
                var linePrice = unitPrice * qtyToAdd;
                // Đảm bảo tên cột trong DGV của bạn là "ColTen", "ColSl", "ColGia" hoặc sửa index tương ứng
                var rowIndex = dgvMon.Rows.Add(_selectedMon.Tenmon, qtyToAdd, linePrice);
                dgvMon.Rows[rowIndex].Tag = _selectedMon;
            }

            // 3. Reset giao diện
            txtSL.Clear();
            var selectedBtn = flowLayoutPanel1.Controls.OfType<Button>().FirstOrDefault(b => b.BackColor == Color.DodgerBlue);
            if (selectedBtn != null) selectedBtn.BackColor = Color.WhiteSmoke;
            _selectedMon = null;
        }

        // --- LƯU DỮ LIỆU VÀO DATABASE (EF6) ---

        private void BtnXacnhan_Click(object sender, EventArgs e)
        {
            bool hasData = dgvMon.Rows.Cast<DataGridViewRow>().Any(r => !r.IsNewRow);
            if (!hasData)
            {
                MessageBox.Show("Chưa chọn món nào!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (var db = new Model1()) // Sử dụng Context EF6
            {
                using (var transaction = db.Database.BeginTransaction()) // Đảm bảo toàn vẹn dữ liệu
                {
                    try
                    {
                        // 1. Tạo Hóa Đơn
                        string mahd = GenerateUniqueMahd(db, "HD");
                        var hoadon = new Hoadon
                        {
                            Mahd = mahd,
                            Ngaylap = DateTime.Now,
                            Status = 0, // 0: Chưa thanh toán
                            Maban = _table.Maban, // FK
                            Tongtien = CalculateTotal()
                        };

                        db.Hoadons.Add(hoadon);

                        // 2. Tạo Chi Tiết Hóa Đơn (CTHD)
                        int idx = 1;
                        foreach (DataGridViewRow row in dgvMon.Rows)
                        {
                            if (row.IsNewRow) continue;

                            var mon = row.Tag as Mon;
                            int qty = int.Parse(row.Cells["ColSl"].Value.ToString());

                            if (mon == null || qty <= 0) continue;

                            // Tạo ID cho CTHD: CT + phần số của HD + số thứ tự
                            string mahdSuffix = mahd.Length > 2 ? mahd.Substring(2) : mahd;
                            string maCTHD = $"CT{mahdSuffix}{idx:00}";

                            // Kiểm tra độ dài chuỗi nếu DB giới hạn varchar(10)
                            if (maCTHD.Length > 10) maCTHD = maCTHD.Substring(0, 10);

                            var cthd = new Cthd
                            {
                                Macthd = maCTHD,
                                Mahd = mahd,
                                Mamon = mon.Mamon,
                                Sl = qty,
                                Khuyenmai = 0
                            };

                            db.Cthds.Add(cthd);
                            idx++;
                        }

                        // 3. Cập nhật trạng thái Bàn
                        // Trong EF6, ta phải find lại object trong context này hoặc attach
                        var banToUpdate = db.Bans.Find(_table.Maban);
                        if (banToUpdate != null)
                        {
                            // Đảm bảo string này KHÁC "Trống" để FormBan hiển thị màu đỏ
                            banToUpdate.Status = "Có khách";
                        }

                        // 4. Lưu tất cả thay đổi
                        db.SaveChanges();
                        transaction.Commit();

                        MessageBox.Show($"Gọi món thành công!\nMã HĐ: {hoadon.Mahd}", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        this.DialogResult = DialogResult.OK; // Báo cho Form cha biết để reload
                        this.Close();
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        MessageBox.Show($"Lỗi lưu dữ liệu: {ex.Message}\n{ex.InnerException?.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private decimal CalculateTotal()
        {
            decimal total = 0;
            foreach (DataGridViewRow row in dgvMon.Rows)
            {
                if (!row.IsNewRow && row.Cells["ColGia"].Value != null)
                {
                    if (decimal.TryParse(row.Cells["ColGia"].Value.ToString(), out decimal val))
                    {
                        total += val;
                    }
                }
            }
            return total;
        }
    }
}