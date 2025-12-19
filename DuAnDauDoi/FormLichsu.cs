using DuAnDauDoi.Models;
using System;
using System.Linq;
using System.Windows.Forms;

namespace DuAnDauDoi
{
    public partial class FormLichsu : Form
    {
        public FormLichsu()
        {
            InitializeComponent();
            // Quan trọng: Gán sự kiện Load
            this.Load += (s, e) => {
                SetupDataGridView();
                LoadLichSuHoadon();
            };
            txtFind.TextChanged += TxtFind_TextChanged;
            btnSua.Click += BtnSua_Click;
        }

        private void BtnSua_Click(object sender, EventArgs e)
        {
            try
            {
                //  Lấy mã bàn (Maban) từ dòng đang chọn
                // Lưu ý: Đảm bảo trong Select của LoadLichSuHoadon bạn đã lấy Maban (ở đây bạn đặt tên là SoBan)
                var selectedRow = dataGridView1.CurrentRow;
                int maBan = Convert.ToInt32(selectedRow.Cells["SoBan"].Value);

                using (var db = new Model1())
                {
                    // 3Tìm đối tượng Ban trong Database để khớp với Constructor của FormSua
                    var table = db.Bans.FirstOrDefault(b => b.Maban == maBan);

                    if (table != null)
                    {
                        //  Mở FormSua với tham số là đối tượng Ban (Giữ đúng yêu cầu giữ nguyên FormSua)
                        FormSua fSua = new FormSua(table);

                        if (fSua.ShowDialog() == DialogResult.OK)
                        {
                            //  Load lại dữ liệu sau khi sửa xong
                            LoadLichSuHoadon();
                        }
                    }
                    else
                    {
                        MessageBox.Show("Không tìm thấy thông tin bàn tương ứng với hóa đơn này!", "Lỗi");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Có lỗi xảy ra: " + ex.Message, "Lỗi");
            }
        }

        private void SetupDataGridView()
        {
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;
        }

        private void LoadLichSuHoadon(string searchText = "")
        {
            try
            {
                using (var db = new Model1())
                {
                    var query = db.Hoadons.Where(h => h.Status == 1);

                    if (!string.IsNullOrEmpty(searchText))
                    {
                        query = query.Where(h => h.Mahd.Contains(searchText) ||
                                               h.Maban.ToString().Contains(searchText));
                    }

                    var data = query.OrderByDescending(h => h.Ngayxuat)
                        .Select(h => new
                        {
                            MaHD = h.Mahd,
                            NgayLap = h.Ngaylap,
                            NgayThanhToan = h.Ngayxuat,
                            SoBan = h.Maban,
                            TongTien = h.Tongtien,
                            GiamGia = h.KHUYENMAI_HD ?? 0
                        }).ToList();

                    dataGridView1.DataSource = data;

                    if (dataGridView1.Columns.Count > 0)
                    {
                        dataGridView1.Columns["MaHD"].HeaderText = "Mã Hóa Đơn";
                        dataGridView1.Columns["TongTien"].DefaultCellStyle.Format = "N0";
                        // ... các cột khác giữ nguyên ...
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message);
            }
        }

        private void TxtFind_TextChanged(object sender, EventArgs e)
        {
            LoadLichSuHoadon(txtFind.Text.Trim());
        }
    }
}