using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace DuAnDauDoi
{
    using Ban = DuAnDauDoi.Models.Ban;
    using Cthd = DuAnDauDoi.Models.Cthd;
    using Hoadon = DuAnDauDoi.Models.Hoadon;
    using Model1 = DuAnDauDoi.Models.Model1;
    using Mon = DuAnDauDoi.Models.Mon;

    public partial class FormSua : Form
    {
        private Ban _table = null;
        private Mon _selectedMon;
        private Hoadon _currentHoadon;

        public FormSua()
        {
            InitializeComponent();
            btnHuy.Click += (s, e) => Close();
        }

        public FormSua(Ban table) : this()
        {
            _table = table ?? throw new ArgumentNullException(nameof(table));
            lbBAN.Text = $"Số Bàn: {_table.Soban}";

            btnXacnhan.Click += BtnXacnhan_Click;
            lbSL.Click += lbSL_Click;

            LoadMonButtons();
            cboLoaimon.SelectedIndexChanged += CboLoaimon_SelectedIndexChanged;
            LoadMonButtonsByTenLoai(null);
            LoadExistingUnpaidOrder();
        }

        private void LoadMonButtons()
        {
            flowLayoutPanel1.Controls.Clear();
            using (var context = new Model1())
            {
                var mons = context.Mons.ToList();
                foreach (var mon in mons)
                {
                    var giaMonText = mon.Giamon.HasValue ? mon.Giamon.Value.ToString("N0") : "0";
                    var monButton = new Button
                    {
                        Width = 120,
                        Height = 80,
                        Margin = new Padding(8),
                        Text = $"{mon.Tenmon}\n{giaMonText} VND",
                        Tag = mon,
                        TextAlign = ContentAlignment.MiddleCenter
                    };
                    monButton.Click += MonButton_Click;
                    flowLayoutPanel1.Controls.Add(monButton);
                }
            }
        }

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
            if (sender is Button clickedButton)
            {
                foreach (Control c in flowLayoutPanel1.Controls) c.BackColor = SystemColors.Control;
                _selectedMon = clickedButton.Tag as Mon;
                clickedButton.BackColor = Color.DodgerBlue;
                txtSL.Text = "1";
            }
        }

        private void lbSL_Click(object sender, EventArgs e)
        {
            if (_selectedMon == null) return;
            if (!int.TryParse(txtSL.Text.Trim(), out var qtyToAdd) || qtyToAdd == 0) return;

            // Tìm món trong Grid dựa trên Mamon kiểu int
            DataGridViewRow existingRow = dgvMon.Rows.Cast<DataGridViewRow>()
                .FirstOrDefault(r => !r.IsNewRow &&
                    ((r.Tag is Cthd c && c.Mamon == _selectedMon.Mamon) ||
                     (r.Tag is Mon m && m.Mamon == _selectedMon.Mamon)));

            if (existingRow != null)
            {
                int currentQty = Convert.ToInt32(existingRow.Cells["ColSl"].Value);
                int newQty = currentQty + qtyToAdd;
                if (newQty <= 0) dgvMon.Rows.Remove(existingRow);
                else
                {
                    existingRow.Cells["ColSl"].Value = newQty;
                    existingRow.Cells["ColGia"].Value = (_selectedMon.Giamon ?? 0) * newQty;
                }
            }
            else if (qtyToAdd > 0)
            {
                int idx = dgvMon.Rows.Add(_selectedMon.Tenmon, qtyToAdd, (_selectedMon.Giamon ?? 0) * qtyToAdd);
                dgvMon.Rows[idx].Tag = _selectedMon;
            }
        }

        private void LoadExistingUnpaidOrder()
        {
            dgvMon.Rows.Clear();
            using (var context = new Model1())
            {
                // EF6 Load lồng nhau: Hoadon -> Cthds -> Mon (Navigation Property)
                // Đảm bảo đã using System.Data.Entity; ở đầu file để dùng Include kiểu Lambda
                var hoadon = context.Hoadons
                    .Include(h => h.Cthds.Select(ct => ct.MamonNavigation))
                    .OrderByDescending(h => h.Ngaylap)
                    .FirstOrDefault();

                if (hoadon == null) return;
                _currentHoadon = hoadon;

                foreach (var cthd in hoadon.Cthds)
                {
                    // Lưu ý: Tên Navigation Property có thể là 'Mon' hoặc 'MamonNavigation' tùy EDMX
                    var mon = cthd.MamonNavigation;
                    decimal unitPrice = mon?.Giamon ?? 0;
                    int idx = dgvMon.Rows.Add(mon?.Tenmon, cthd.Sl, unitPrice * (cthd.Sl ?? 0));
                    dgvMon.Rows[idx].Tag = cthd;
                }
            }
        }

        private void BtnXacnhan_Click(object sender, EventArgs e)
        {
            if (dgvMon.Rows.Cast<DataGridViewRow>().All(r => r.IsNewRow)) return;

            try
            {
                using (var context = new Model1())
                {
                    Hoadon hoadonInDb;
                    if (_currentHoadon != null)
                    {
                        hoadonInDb = context.Hoadons.Include("Cthds").FirstOrDefault(h => h.Mahd == _currentHoadon.Mahd);
                    }
                    else
                    {
                        // Tạo mã hóa đơn mới (Chuỗi)
                        string newMahd = "HD" + DateTime.Now.ToString("yyMMddHHmmss");
                        hoadonInDb = new Hoadon
                        {
                            Mahd = newMahd,
                            Ngaylap = DateTime.Now,
                            Maban = _table.Maban,
                            Status = 0
                        };
                        context.Hoadons.Add(hoadonInDb);
                    }

                    // Xóa CTHD cũ để cập nhật lại danh sách mới
                    var oldCthds = context.Cthds.Where(c => c.Mahd == hoadonInDb.Mahd).ToList();
                    context.Cthds.RemoveRange(oldCthds);

                    int i = 1;
                    foreach (DataGridViewRow row in dgvMon.Rows)
                    {
                        if (row.IsNewRow) continue;

                        // Lấy Mamon (int) từ Tag
                        int mamonId = 0;
                        if (row.Tag is Cthd c) mamonId = c.Mamon;
                        else if (row.Tag is Mon m) mamonId = m.Mamon;

                        int sl = Convert.ToInt32(row.Cells["ColSl"].Value);

                        var newCthd = new Cthd
                        {
                            // Macthd thường là chuỗi (PK), tạo mã duy nhất
                            Macthd = hoadonInDb.Mahd + "-" + i++.ToString("D2"),
                            Mahd = hoadonInDb.Mahd,
                            Mamon = mamonId, // Gán giá trị int ở đây
                            Sl = sl
                        };
                        context.Cthds.Add(newCthd);
                    }

                    // Cập nhật trạng thái bàn trong context
                    var banInDb = context.Bans.Find(_table.Maban);
                    if (banInDb != null) banInDb.Status = "Có người";

                    context.SaveChanges();
                    MessageBox.Show("Cập nhật hóa đơn thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi lưu dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}