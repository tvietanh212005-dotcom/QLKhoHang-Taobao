namespace QLKhoHang
{
    partial class FrmPhieuXuat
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
            this.pnlDuoi = new System.Windows.Forms.Panel();
            this.lblTongTien = new System.Windows.Forms.Label();
            this.btnPhieuMoi = new System.Windows.Forms.Button();
            this.btnLuu = new System.Windows.Forms.Button();
            this.pnlNhapLieu = new System.Windows.Forms.Panel();
            this.btnXoaDong = new System.Windows.Forms.Button();
            this.btnThemDong = new System.Windows.Forms.Button();
            this.txtDonGiaBan = new System.Windows.Forms.TextBox();
            this.txtSoLuong = new System.Windows.Forms.TextBox();
            this.cboMatHang = new System.Windows.Forms.ComboBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.lblTonKho = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.txtGhiChu = new System.Windows.Forms.TextBox();
            this.cboKhachHang = new System.Windows.Forms.ComboBox();
            this.dtpNgayXuat = new System.Windows.Forms.DateTimePicker();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.dgvChiTiet = new System.Windows.Forms.DataGridView();
            this.pnlDuoi.SuspendLayout();
            this.pnlNhapLieu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvChiTiet)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlDuoi
            // 
            this.pnlDuoi.Controls.Add(this.lblTongTien);
            this.pnlDuoi.Controls.Add(this.btnPhieuMoi);
            this.pnlDuoi.Controls.Add(this.btnLuu);
            this.pnlDuoi.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlDuoi.Location = new System.Drawing.Point(0, 921);
            this.pnlDuoi.Name = "pnlDuoi";
            this.pnlDuoi.Size = new System.Drawing.Size(1932, 180);
            this.pnlDuoi.TabIndex = 0;
            this.pnlDuoi.Click += new System.EventHandler(this.FrmPhieuXuat_Load);
            // 
            // lblTongTien
            // 
            this.lblTongTien.Location = new System.Drawing.Point(104, 40);
            this.lblTongTien.Name = "lblTongTien";
            this.lblTongTien.Size = new System.Drawing.Size(314, 67);
            this.lblTongTien.TabIndex = 2;
            this.lblTongTien.Text = "Tổng tiền (VND): 0";
            // 
            // btnPhieuMoi
            // 
            this.btnPhieuMoi.Location = new System.Drawing.Point(965, 40);
            this.btnPhieuMoi.Name = "btnPhieuMoi";
            this.btnPhieuMoi.Size = new System.Drawing.Size(314, 67);
            this.btnPhieuMoi.TabIndex = 1;
            this.btnPhieuMoi.Text = "Phiếu mới";
            this.btnPhieuMoi.UseVisualStyleBackColor = true;
            this.btnPhieuMoi.Click += new System.EventHandler(this.btnPhieuMoi_Click);
            // 
            // btnLuu
            // 
            this.btnLuu.Location = new System.Drawing.Point(518, 40);
            this.btnLuu.Name = "btnLuu";
            this.btnLuu.Size = new System.Drawing.Size(314, 67);
            this.btnLuu.TabIndex = 0;
            this.btnLuu.Text = "Lưu phiếu xuất";
            this.btnLuu.UseVisualStyleBackColor = true;
            this.btnLuu.Click += new System.EventHandler(this.btnLuu_Click);
            // 
            // pnlNhapLieu
            // 
            this.pnlNhapLieu.Controls.Add(this.btnXoaDong);
            this.pnlNhapLieu.Controls.Add(this.btnThemDong);
            this.pnlNhapLieu.Controls.Add(this.txtDonGiaBan);
            this.pnlNhapLieu.Controls.Add(this.txtSoLuong);
            this.pnlNhapLieu.Controls.Add(this.cboMatHang);
            this.pnlNhapLieu.Controls.Add(this.label7);
            this.pnlNhapLieu.Controls.Add(this.label6);
            this.pnlNhapLieu.Controls.Add(this.lblTonKho);
            this.pnlNhapLieu.Controls.Add(this.label4);
            this.pnlNhapLieu.Controls.Add(this.txtGhiChu);
            this.pnlNhapLieu.Controls.Add(this.cboKhachHang);
            this.pnlNhapLieu.Controls.Add(this.dtpNgayXuat);
            this.pnlNhapLieu.Controls.Add(this.label3);
            this.pnlNhapLieu.Controls.Add(this.label2);
            this.pnlNhapLieu.Controls.Add(this.label1);
            this.pnlNhapLieu.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlNhapLieu.Location = new System.Drawing.Point(0, 0);
            this.pnlNhapLieu.Name = "pnlNhapLieu";
            this.pnlNhapLieu.Size = new System.Drawing.Size(1932, 361);
            this.pnlNhapLieu.TabIndex = 1;
            // 
            // btnXoaDong
            // 
            this.btnXoaDong.Location = new System.Drawing.Point(698, 266);
            this.btnXoaDong.Name = "btnXoaDong";
            this.btnXoaDong.Size = new System.Drawing.Size(303, 89);
            this.btnXoaDong.TabIndex = 14;
            this.btnXoaDong.Text = "Xóa dòng đã chọn";
            this.btnXoaDong.UseVisualStyleBackColor = true;
            this.btnXoaDong.Click += new System.EventHandler(this.btnXoaDong_Click);
            // 
            // btnThemDong
            // 
            this.btnThemDong.Location = new System.Drawing.Point(289, 266);
            this.btnThemDong.Name = "btnThemDong";
            this.btnThemDong.Size = new System.Drawing.Size(303, 89);
            this.btnThemDong.TabIndex = 13;
            this.btnThemDong.Text = "Thêm dòng";
            this.btnThemDong.UseVisualStyleBackColor = true;
            this.btnThemDong.Click += new System.EventHandler(this.btnThemDong_Click);
            // 
            // txtDonGiaBan
            // 
            this.txtDonGiaBan.Location = new System.Drawing.Point(1443, 256);
            this.txtDonGiaBan.Name = "txtDonGiaBan";
            this.txtDonGiaBan.Size = new System.Drawing.Size(279, 44);
            this.txtDonGiaBan.TabIndex = 12;
            // 
            // txtSoLuong
            // 
            this.txtSoLuong.Location = new System.Drawing.Point(1443, 173);
            this.txtSoLuong.Name = "txtSoLuong";
            this.txtSoLuong.Size = new System.Drawing.Size(279, 44);
            this.txtSoLuong.TabIndex = 11;
            // 
            // cboMatHang
            // 
            this.cboMatHang.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboMatHang.FormattingEnabled = true;
            this.cboMatHang.Location = new System.Drawing.Point(1443, 15);
            this.cboMatHang.Name = "cboMatHang";
            this.cboMatHang.Size = new System.Drawing.Size(279, 45);
            this.cboMatHang.TabIndex = 10;
            this.cboMatHang.SelectedIndexChanged += new System.EventHandler(this.cboMatHang_SelectedIndexChanged);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(1128, 259);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(291, 37);
            this.label7.TabIndex = 9;
            this.label7.Text = "Đơn giá bán (VND)";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(1128, 176);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(144, 37);
            this.label6.TabIndex = 8;
            this.label6.Text = "Số lượng";
            // 
            // lblTonKho
            // 
            this.lblTonKho.AutoSize = true;
            this.lblTonKho.Location = new System.Drawing.Point(1128, 90);
            this.lblTonKho.Name = "lblTonKho";
            this.lblTonKho.Size = new System.Drawing.Size(170, 37);
            this.lblTonKho.TabIndex = 7;
            this.lblTonKho.Text = "Tồn kho: 0";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(1128, 15);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(151, 37);
            this.label4.TabIndex = 6;
            this.label4.Text = "Mặt hàng";
            // 
            // txtGhiChu
            // 
            this.txtGhiChu.Location = new System.Drawing.Point(289, 190);
            this.txtGhiChu.Name = "txtGhiChu";
            this.txtGhiChu.Size = new System.Drawing.Size(386, 44);
            this.txtGhiChu.TabIndex = 5;
            // 
            // cboKhachHang
            // 
            this.cboKhachHang.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboKhachHang.FormattingEnabled = true;
            this.cboKhachHang.Location = new System.Drawing.Point(289, 104);
            this.cboKhachHang.Name = "cboKhachHang";
            this.cboKhachHang.Size = new System.Drawing.Size(386, 45);
            this.cboKhachHang.TabIndex = 4;
            // 
            // dtpNgayXuat
            // 
            this.dtpNgayXuat.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpNgayXuat.Location = new System.Drawing.Point(289, 26);
            this.dtpNgayXuat.Name = "dtpNgayXuat";
            this.dtpNgayXuat.Size = new System.Drawing.Size(386, 44);
            this.dtpNgayXuat.TabIndex = 3;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(18, 198);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(128, 37);
            this.label3.TabIndex = 2;
            this.label3.Text = "Ghi chú";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(18, 113);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(189, 37);
            this.label2.TabIndex = 1;
            this.label2.Text = "Khách hàng";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(18, 26);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(161, 37);
            this.label1.TabIndex = 0;
            this.label1.Text = "Ngày xuất";
            // 
            // dgvChiTiet
            // 
            this.dgvChiTiet.AllowUserToAddRows = false;
            this.dgvChiTiet.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvChiTiet.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvChiTiet.Location = new System.Drawing.Point(0, 361);
            this.dgvChiTiet.Name = "dgvChiTiet";
            this.dgvChiTiet.ReadOnly = true;
            this.dgvChiTiet.RowHeadersWidth = 123;
            this.dgvChiTiet.RowTemplate.Height = 46;
            this.dgvChiTiet.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvChiTiet.Size = new System.Drawing.Size(1932, 560);
            this.dgvChiTiet.TabIndex = 3;
            // 
            // FrmPhieuXuat
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(19F, 37F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1932, 1101);
            this.Controls.Add(this.dgvChiTiet);
            this.Controls.Add(this.pnlNhapLieu);
            this.Controls.Add(this.pnlDuoi);
            this.Name = "FrmPhieuXuat";
            this.Text = "Lập phiếu xuất";
            this.Load += new System.EventHandler(this.FrmPhieuXuat_Load);
            this.pnlDuoi.ResumeLayout(false);
            this.pnlNhapLieu.ResumeLayout(false);
            this.pnlNhapLieu.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvChiTiet)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlNhapLieu;
        private System.Windows.Forms.Panel pnlDuoi;
        private System.Windows.Forms.DataGridView dgvChiTiet;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DateTimePicker dtpNgayXuat;
        private System.Windows.Forms.TextBox txtGhiChu;
        private System.Windows.Forms.ComboBox cboKhachHang;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label lblTonKho;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox cboMatHang;
        private System.Windows.Forms.TextBox txtSoLuong;
        private System.Windows.Forms.TextBox txtDonGiaBan;
        private System.Windows.Forms.Button btnXoaDong;
        private System.Windows.Forms.Button btnThemDong;
        private System.Windows.Forms.Button btnPhieuMoi;
        private System.Windows.Forms.Button btnLuu;
        private System.Windows.Forms.Label lblTongTien;
    }
}