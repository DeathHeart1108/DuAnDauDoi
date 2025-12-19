using System.Drawing;
using System.Windows.Forms;
using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;

namespace DuAnDauDoi
{
    partial class FormSua
    {
        private System.ComponentModel.IContainer components = null;


        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code


        private void InitializeComponent()
        {
            this.lbBAN = new System.Windows.Forms.Label();
            this.dgvMon = new System.Windows.Forms.DataGridView();
            this.ColMon = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColSl = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColGia = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
            this.txtSL = new System.Windows.Forms.TextBox();
            this.lbSL = new System.Windows.Forms.Label();
            this.btnXacnhan = new System.Windows.Forms.Button();
            this.btnHuy = new System.Windows.Forms.Button();
            this.cboLoaimon = new System.Windows.Forms.ComboBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMon)).BeginInit();
            this.SuspendLayout();
            // 
            // lbBAN
            // 
            this.lbBAN.AutoSize = true;
            this.lbBAN.BackColor = System.Drawing.Color.Transparent;
            this.lbBAN.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lbBAN.ForeColor = System.Drawing.Color.FromArgb(44, 62, 80);
            this.lbBAN.Location = new System.Drawing.Point(22, 15);
            this.lbBAN.Name = "lbBAN";
            this.lbBAN.Size = new System.Drawing.Size(153, 54);
            this.lbBAN.TabIndex = 0;
            this.lbBAN.Text = "✏️ Bàn:";
            // 
            // dgvMon
            // 
            this.dgvMon.AllowUserToAddRows = false;
            this.dgvMon.BackgroundColor = System.Drawing.Color.White;
            this.dgvMon.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvMon.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(241, 196, 15);
            this.dgvMon.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            this.dgvMon.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.dgvMon.ColumnHeadersDefaultCellStyle.Padding = new System.Windows.Forms.Padding(5);
            this.dgvMon.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMon.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ColMon,
            this.ColSl,
            this.ColGia});
            this.dgvMon.EnableHeadersVisualStyles = false;
            this.dgvMon.Location = new System.Drawing.Point(595, 85);
            this.dgvMon.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dgvMon.Name = "dgvMon";
            this.dgvMon.RowHeadersWidth = 62;
            this.dgvMon.RowTemplate.Height = 35;
            this.dgvMon.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvMon.Size = new System.Drawing.Size(425, 370);
            this.dgvMon.TabIndex = 1;
            // 
            // ColMon
            // 
            this.ColMon.HeaderText = "Món ";
            this.ColMon.MinimumWidth = 8;
            this.ColMon.Name = "ColMon";
            this.ColMon.Width = 150;
            // 
            // ColSl
            // 
            this.ColSl.HeaderText = "SL";
            this.ColSl.MinimumWidth = 8;
            this.ColSl.Name = "ColSl";
            this.ColSl.Width = 150;
            // 
            // ColGia
            // 
            this.ColGia.HeaderText = "Giá";
            this.ColGia.MinimumWidth = 8;
            this.ColGia.Name = "ColGia";
            this.ColGia.Width = 150;
            // 
            // flowLayoutPanel1
            // 
            this.flowLayoutPanel1.AutoScroll = true;
            this.flowLayoutPanel1.BackColor = System.Drawing.Color.White;
            this.flowLayoutPanel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.flowLayoutPanel1.Location = new System.Drawing.Point(20, 85);
            this.flowLayoutPanel1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.flowLayoutPanel1.Name = "flowLayoutPanel1";
            this.flowLayoutPanel1.Padding = new System.Windows.Forms.Padding(10);
            this.flowLayoutPanel1.Size = new System.Drawing.Size(560, 560);
            this.flowLayoutPanel1.TabIndex = 2;
            // 
            // txtSL
            // 
            this.txtSL.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSL.Font = new System.Drawing.Font("Segoe UI", 16F);
            this.txtSL.Location = new System.Drawing.Point(765, 475);
            this.txtSL.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtSL.Name = "txtSL";
            this.txtSL.Size = new System.Drawing.Size(255, 50);
            this.txtSL.TabIndex = 3;
            this.txtSL.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lbSL
            // 
            this.lbSL.AutoSize = true;
            this.lbSL.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lbSL.ForeColor = System.Drawing.Color.FromArgb(44, 62, 80);
            this.lbSL.Location = new System.Drawing.Point(595, 482);
            this.lbSL.Name = "lbSL";
            this.lbSL.Size = new System.Drawing.Size(150, 38);
            this.lbSL.TabIndex = 4;
            this.lbSL.Text = "📊 Số lượng:";
            this.lbSL.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnXacnhan
            // 
            this.btnXacnhan.BackColor = System.Drawing.Color.FromArgb(46, 204, 113);
            this.btnXacnhan.FlatAppearance.BorderSize = 0;
            this.btnXacnhan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXacnhan.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.btnXacnhan.ForeColor = System.Drawing.Color.White;
            this.btnXacnhan.Location = new System.Drawing.Point(595, 545);
            this.btnXacnhan.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnXacnhan.Name = "btnXacnhan";
            this.btnXacnhan.Size = new System.Drawing.Size(200, 70);
            this.btnXacnhan.TabIndex = 5;
            this.btnXacnhan.Text = "✓ Xác Nhận";
            this.btnXacnhan.UseVisualStyleBackColor = false;
            this.btnXacnhan.Cursor = System.Windows.Forms.Cursors.Hand;
            // 
            // btnHuy
            // 
            this.btnHuy.BackColor = System.Drawing.Color.FromArgb(231, 76, 60);
            this.btnHuy.FlatAppearance.BorderSize = 0;
            this.btnHuy.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHuy.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.btnHuy.ForeColor = System.Drawing.Color.White;
            this.btnHuy.Location = new System.Drawing.Point(820, 545);
            this.btnHuy.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnHuy.Name = "btnHuy";
            this.btnHuy.Size = new System.Drawing.Size(200, 70);
            this.btnHuy.TabIndex = 6;
            this.btnHuy.Text = "✕ Hủy";
            this.btnHuy.UseVisualStyleBackColor = false;
            this.btnHuy.Cursor = System.Windows.Forms.Cursors.Hand;
            // 
            // cboLoaimon
            // 
            this.cboLoaimon.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLoaimon.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cboLoaimon.Font = new System.Drawing.Font("Segoe UI", 14F);
            this.cboLoaimon.FormattingEnabled = true;
            this.cboLoaimon.Items.AddRange(new object[] {
            "🥗 Món Chay",
            "🍖 Món Mặn",
            "🥤 Nước Ngọt",
            "🍺 Bia",
            "💧 Nước Lọc"});
            this.cboLoaimon.Location = new System.Drawing.Point(595, 20);
            this.cboLoaimon.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cboLoaimon.Name = "cboLoaimon";
            this.cboLoaimon.Size = new System.Drawing.Size(425, 46);
            this.cboLoaimon.TabIndex = 8;
            // 
            // FormSua
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(236, 240, 241);
            this.ClientSize = new System.Drawing.Size(1040, 665);
            this.Controls.Add(this.cboLoaimon);
            this.Controls.Add(this.btnHuy);
            this.Controls.Add(this.btnXacnhan);
            this.Controls.Add(this.lbSL);
            this.Controls.Add(this.txtSL);
            this.Controls.Add(this.flowLayoutPanel1);
            this.Controls.Add(this.dgvMon);
            this.Controls.Add(this.lbBAN);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "FormSua";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "✏️ Sửa Món";
            ((System.ComponentModel.ISupportInitialize)(this.dgvMon)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Label lbBAN;
        private DataGridView dgvMon;
        private DataGridViewTextBoxColumn ColMon;
        private DataGridViewTextBoxColumn ColSl;
        private DataGridViewTextBoxColumn ColGia;
        private FlowLayoutPanel flowLayoutPanel1;
        private TextBox txtSL;
        private Label lbSL;
        private Button btnXacnhan;
        private Button btnHuy;
        private ComboBox cboLoaimon;
    }
}