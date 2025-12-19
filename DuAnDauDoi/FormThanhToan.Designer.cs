using System.Drawing;
using System.Windows.Forms;
using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;

namespace DuAnDauDoi
{
    partial class FormThanhToan
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lbBAN = new Label();
            lbTongTien = new Label();
            btnHuy = new Button();
            btnThanhToan = new Button();
            txtTien = new TextBox();
            label1 = new Label();
            SuspendLayout();
            // 
            // lbBAN
            // 
            lbBAN.AutoSize = true;
            lbBAN.Font = new Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            lbBAN.ForeColor = System.Drawing.Color.FromArgb(44, 62, 80);
            lbBAN.Location = new Point(30, 25);
            lbBAN.Name = "lbBAN";
            lbBAN.Size = new Size(153, 54);
            lbBAN.TabIndex = 1;
            lbBAN.Text = "🍽️ Bàn:";
            // 
            // lbTongTien
            // 
            lbTongTien.AutoSize = true;
            lbTongTien.Font = new Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            lbTongTien.ForeColor = System.Drawing.Color.FromArgb(231, 76, 60);
            lbTongTien.Location = new Point(30, 100);
            lbTongTien.Name = "lbTongTien";
            lbTongTien.Size = new Size(250, 54);
            lbTongTien.TabIndex = 9;
            lbTongTien.Text = "💵 Tổng tiền: 0đ";
            // 
            // btnHuy
            // 
            btnHuy.BackColor = System.Drawing.Color.FromArgb(231, 76, 60);
            btnHuy.FlatAppearance.BorderSize = 0;
            btnHuy.FlatStyle = FlatStyle.Flat;
            btnHuy.Font = new Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            btnHuy.ForeColor = System.Drawing.Color.White;
            btnHuy.Location = new Point(365, 360);
            btnHuy.Name = "btnHuy";
            btnHuy.Size = new Size(260, 80);
            btnHuy.TabIndex = 10;
            btnHuy.Text = "✕ Hủy";
            btnHuy.UseVisualStyleBackColor = false;
            btnHuy.Cursor = System.Windows.Forms.Cursors.Hand;
            // 
            // btnThanhToan
            // 
            btnThanhToan.BackColor = System.Drawing.Color.FromArgb(46, 204, 113);
            btnThanhToan.FlatAppearance.BorderSize = 0;
            btnThanhToan.FlatStyle = FlatStyle.Flat;
            btnThanhToan.Font = new Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            btnThanhToan.ForeColor = System.Drawing.Color.White;
            btnThanhToan.Location = new Point(30, 360);
            btnThanhToan.Name = "btnThanhToan";
            btnThanhToan.Size = new Size(300, 80);
            btnThanhToan.TabIndex = 11;
            btnThanhToan.Text = "✓ Thanh Toán";
            btnThanhToan.UseVisualStyleBackColor = false;
            btnThanhToan.Cursor = System.Windows.Forms.Cursors.Hand;
            // 
            // txtTien
            // 
            txtTien.BorderStyle = BorderStyle.FixedSingle;
            txtTien.Font = new Font("Segoe UI", 18F);
            txtTien.Location = new Point(30, 270);
            txtTien.Name = "txtTien";
            txtTien.Size = new Size(595, 55);
            txtTien.TabIndex = 12;
            txtTien.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            label1.ForeColor = System.Drawing.Color.FromArgb(44, 62, 80);
            label1.Location = new Point(30, 210);
            label1.Name = "label1";
            label1.Size = new Size(275, 45);
            label1.TabIndex = 13;
            label1.Text = "💸 Tiền khách đưa:";
            // 
            // FormThanhToan
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = System.Drawing.Color.FromArgb(236, 240, 241);
            ClientSize = new System.Drawing.Size(655, 469);
            Controls.Add(label1);
            Controls.Add(txtTien);
            Controls.Add(btnThanhToan);
            Controls.Add(btnHuy);
            Controls.Add(lbTongTien);
            Controls.Add(lbBAN);
            Name = "FormThanhToan";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "💰 Thanh Toán";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lbBAN;
        private Label lbTongTien;
        private Button btnHuy;
        private Button btnThanhToan;
        private TextBox txtTien;
        private Label label1;
    }
}