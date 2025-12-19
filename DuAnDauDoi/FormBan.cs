using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using DuAnDauDoi.Models; // Đảm bảo using đúng namespace chứa Model1

namespace DuAnDauDoi
{
    public partial class FormBan : Form
    {
        private Button _currentSelectedButton = null;
        private readonly Color SelectedColor = Color.DodgerBlue;
        private readonly Color AvailableColor = Color.White;
        private readonly Color OccupiedColor = Color.Red;

        public FormBan()
        {
            InitializeComponent();
            flowLayoutPanel1.AutoScroll = true;
            flowLayoutPanel1.WrapContents = true;
            CreateSeats();

            // Gán sự kiện
            btnGoi.Click += BtnGoi_CLick;
            btnHD.Click += BtnHD_Click;
            BtnSua.Click += BtnSua_Click;
            btnThanhToan.Click += BtnThanhToan_Click;
            btnLS.Click += BtnLS_Click;
        }

        // Hàm vẽ danh sách bàn từ Database
        private void CreateSeats()
        {
            flowLayoutPanel1.Controls.Clear();
            using (var db = new Model1()) // Sử dụng đúng Model1
            {
                var tables = db.Bans.ToList();
                foreach (var table in tables)
                {
                    Button seatButton = new Button
                    {
                        Width = 120,
                        Height = 120,
                        Text = $"Bàn {table.Soban}\n({table.Status})",
                        BackColor = table.Status == "Trống" ? AvailableColor : OccupiedColor,
                        Tag = table.Maban, // Lưu ID bàn vào Tag
                        Font = new Font("Arial", 9, FontStyle.Bold)
                    };
                    seatButton.Click += SeatButton_Click;
                    flowLayoutPanel1.Controls.Add(seatButton);
                }
            }
        }

        // Cập nhật lại trạng thái nút bấm dựa trên DB
        private void RefreshButtonAppearance(Button btn)
        {
            if (btn == null) return;
            int tableId = (int)btn.Tag;
            using (var db = new Model1())
            {
                var table = db.Bans.Find(tableId);
                if (table != null)
                {
                    btn.Text = $"Bàn {table.Soban}\n({table.Status})";
                    btn.BackColor = table.Status == "Trống" ? AvailableColor : OccupiedColor;
                }
            }
        }

        private void SeatButton_Click(object sender, EventArgs e)
        {
            Button clickedButton = (Button)sender;

            // Nếu nhấn vào nút đang chọn -> Bỏ chọn (trả về màu gốc từ DB)
            if (_currentSelectedButton == clickedButton)
            {
                RefreshButtonAppearance(clickedButton);
                _currentSelectedButton = null;
            }
            else
            {
                // Trả lại màu cho nút cũ trước khi chọn nút mới
                if (_currentSelectedButton != null)
                {
                    RefreshButtonAppearance(_currentSelectedButton);
                }

                _currentSelectedButton = clickedButton;
                clickedButton.BackColor = SelectedColor;
            }
        }

        private void BtnGoi_CLick(object sender, EventArgs e)
        {
            if (_currentSelectedButton == null)
            {
                MessageBox.Show("Vui lòng chọn bàn!", "Thông báo");
                return;
            }

            int tableId = (int)_currentSelectedButton.Tag;
            using (var db = new Model1())
            {
                var table = db.Bans.Find(tableId);
                if (table != null)
                {
                    // Giả sử FormGoiMon nhận tham số là đối tượng Ban
                    FormGoiMon f = new FormGoiMon(table);
                    f.ShowDialog();

                    RefreshButtonAppearance(_currentSelectedButton);
                    _currentSelectedButton = null;
                }
            }
        }

        private void BtnSua_Click(object sender, EventArgs e)
        {
            if (_currentSelectedButton == null) return;

            int tableId = (int)_currentSelectedButton.Tag;
            using (var db = new Model1())
            {
                var table = db.Bans.Find(tableId);
                if (table?.Status == "Trống")
                {
                    MessageBox.Show("Bàn trống không thể sửa món!");
                    return;
                }

                FormSua f = new FormSua(table);
                f.ShowDialog();
                RefreshButtonAppearance(_currentSelectedButton);
                _currentSelectedButton = null;
            }
        }

        private void BtnThanhToan_Click(object sender, EventArgs e)
        {
            if (_currentSelectedButton == null) return;

            int tableId = (int)_currentSelectedButton.Tag;
            using (var db = new Model1())
            {
                var table = db.Bans.Find(tableId);
                if (table == null || table.Status == "Trống") return;

                FormThanhToan f = new FormThanhToan(table);
                f.ShowDialog();

                // Sau khi thanh toán, DB thay đổi Status -> Cập nhật giao diện
                RefreshButtonAppearance(_currentSelectedButton);
                _currentSelectedButton = null;
            }
        }

        private void BtnHD_Click(object sender, EventArgs e)
        {
            if (_currentSelectedButton == null) return;

            int tableId = (int)_currentSelectedButton.Tag;
            using (var db = new Model1())
            {
                var table = db.Bans.Find(tableId);
                if (table == null || table.Status == "Trống") return;

                FormHoaDon f = new FormHoaDon(table);
                f.ShowDialog();

                // Sau khi thanh toán, DB thay đổi Status -> Cập nhật giao diện
                RefreshButtonAppearance(_currentSelectedButton);
                _currentSelectedButton = null;
            }
        }

        private void BtnLS_Click(object sender, EventArgs e)
        {
            FormLichsu f = new FormLichsu();
            f.ShowDialog();
        }
    }
}