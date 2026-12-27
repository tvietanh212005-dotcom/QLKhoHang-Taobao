namespace QLKhoHang
{
    partial class FrmPhieuNhap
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
            this.pnlNhapLieu = new System.Windows.Forms.Panel();
            this.txtDonGiaCNY = new System.Windows.Forms.TextBox();
            this.txtSoLuong = new System.Windows.Forms.TextBox();
            this.cboMatHang = new System.Windows.Forms.ComboBox();
            this.btnXoaDong = new System.Windows.Forms.Button();
            this.btnThemDong = new System.Windows.Forms.Button();
            this.label9 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.txtGhiChu = new System.Windows.Forms.TextBox();
            this.txtMaVanDon = new System.Windows.Forms.TextBox();
            this.txtPhiVanChuyen = new System.Windows.Forms.TextBox();
            this.txtTyGia = new System.Windows.Forms.TextBox();
            this.cboNhaCungCap = new System.Windows.Forms.ComboBox();
            this.dtpNgayNhap = new System.Windows.Forms.DateTimePicker();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.pnlDuoi = new System.Windows.Forms.Panel();
            this.btnPhieuMoi = new System.Windows.Forms.Button();
            this.btnLuu = new System.Windows.Forms.Button();
            this.lblTongVND = new System.Windows.Forms.Label();
            this.lblTongCNY = new System.Windows.Forms.Label();
            this.dgvChiTiet = new System.Windows.Forms.DataGridView();
            this.pnlNhapLieu.SuspendLayout();
            this.pnlDuoi.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvChiTiet)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlNhapLieu
            // 
            this.pnlNhapLieu.Controls.Add(this.txtDonGiaCNY);
            this.pnlNhapLieu.Controls.Add(this.txtSoLuong);
            this.pnlNhapLieu.Controls.Add(this.cboMatHang);
            this.pnlNhapLieu.Controls.Add(this.btnXoaDong);
            this.pnlNhapLieu.Controls.Add(this.btnThemDong);
            this.pnlNhapLieu.Controls.Add(this.label9);
            this.pnlNhapLieu.Controls.Add(this.label8);
            this.pnlNhapLieu.Controls.Add(this.label7);
            this.pnlNhapLieu.Controls.Add(this.txtGhiChu);
            this.pnlNhapLieu.Controls.Add(this.txtMaVanDon);
            this.pnlNhapLieu.Controls.Add(this.txtPhiVanChuyen);
            this.pnlNhapLieu.Controls.Add(this.txtTyGia);
            this.pnlNhapLieu.Controls.Add(this.cboNhaCungCap);
            this.pnlNhapLieu.Controls.Add(this.dtpNgayNhap);
            this.pnlNhapLieu.Controls.Add(this.label6);
            this.pnlNhapLieu.Controls.Add(this.label5);
            this.pnlNhapLieu.Controls.Add(this.label4);
            this.pnlNhapLieu.Controls.Add(this.label3);
            this.pnlNhapLieu.Controls.Add(this.label2);
            this.pnlNhapLieu.Controls.Add(this.label1);
            this.pnlNhapLieu.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlNhapLieu.Location = new System.Drawing.Point(0, 0);
            this.pnlNhapLieu.Name = "pnlNhapLieu";
            this.pnlNhapLieu.Size = new System.Drawing.Size(1773, 390);
            this.pnlNhapLieu.TabIndex = 0;
            // 
            // txtDonGiaCNY
            // 
            this.txtDonGiaCNY.Location = new System.Drawing.Point(1332, 133);
            this.txtDonGiaCNY.Name = "txtDonGiaCNY";
            this.txtDonGiaCNY.Size = new System.Drawing.Size(221, 44);
            this.txtDonGiaCNY.TabIndex = 19;
            // 
            // txtSoLuong
            // 
            this.txtSoLuong.Location = new System.Drawing.Point(1332, 74);
            this.txtSoLuong.Name = "txtSoLuong";
            this.txtSoLuong.Size = new System.Drawing.Size(221, 44);
            this.txtSoLuong.TabIndex = 18;
            // 
            // cboMatHang
            // 
            this.cboMatHang.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboMatHang.FormattingEnabled = true;
            this.cboMatHang.Location = new System.Drawing.Point(1332, 13);
            this.cboMatHang.Name = "cboMatHang";
            this.cboMatHang.Size = new System.Drawing.Size(221, 45);
            this.cboMatHang.TabIndex = 17;
            this.cboMatHang.SelectedIndexChanged += new System.EventHandler(this.cboMatHang_SelectedIndexChanged);
            // 
            // btnXoaDong
            // 
            this.btnXoaDong.Location = new System.Drawing.Point(1413, 197);
            this.btnXoaDong.Name = "btnXoaDong";
            this.btnXoaDong.Size = new System.Drawing.Size(211, 127);
            this.btnXoaDong.TabIndex = 16;
            this.btnXoaDong.Text = "Xóa dòng đã chọn";
            this.btnXoaDong.UseVisualStyleBackColor = true;
            this.btnXoaDong.Click += new System.EventHandler(this.btnXoaDong_Click);
            // 
            // btnThemDong
            // 
            this.btnThemDong.Location = new System.Drawing.Point(1072, 197);
            this.btnThemDong.Name = "btnThemDong";
            this.btnThemDong.Size = new System.Drawing.Size(211, 127);
            this.btnThemDong.TabIndex = 15;
            this.btnThemDong.Text = "Thêm dòng";
            this.btnThemDong.UseVisualStyleBackColor = true;
            this.btnThemDong.Click += new System.EventHandler(this.btnThemDong_Click);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(1055, 133);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(228, 37);
            this.label9.TabIndex = 14;
            this.label9.Text = "Đơn giá (CNY)";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(1055, 74);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(144, 37);
            this.label8.TabIndex = 13;
            this.label8.Text = "Số lượng";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(1055, 19);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(151, 37);
            this.label7.TabIndex = 12;
            this.label7.Text = "Mặt hàng";
            // 
            // txtGhiChu
            // 
            this.txtGhiChu.Location = new System.Drawing.Point(438, 280);
            this.txtGhiChu.Name = "txtGhiChu";
            this.txtGhiChu.Size = new System.Drawing.Size(537, 44);
            this.txtGhiChu.TabIndex = 11;
            // 
            // txtMaVanDon
            // 
            this.txtMaVanDon.Location = new System.Drawing.Point(438, 226);
            this.txtMaVanDon.Name = "txtMaVanDon";
            this.txtMaVanDon.Size = new System.Drawing.Size(537, 44);
            this.txtMaVanDon.TabIndex = 10;
            // 
            // txtPhiVanChuyen
            // 
            this.txtPhiVanChuyen.Location = new System.Drawing.Point(438, 176);
            this.txtPhiVanChuyen.Name = "txtPhiVanChuyen";
            this.txtPhiVanChuyen.Size = new System.Drawing.Size(537, 44);
            this.txtPhiVanChuyen.TabIndex = 9;
            this.txtPhiVanChuyen.Click += new System.EventHandler(this.txtPhiVanChuyen_TextChanged);
            this.txtPhiVanChuyen.TextChanged += new System.EventHandler(this.txtPhiVanChuyen_TextChanged);
            // 
            // txtTyGia
            // 
            this.txtTyGia.Location = new System.Drawing.Point(438, 126);
            this.txtTyGia.Name = "txtTyGia";
            this.txtTyGia.Size = new System.Drawing.Size(537, 44);
            this.txtTyGia.TabIndex = 8;
            this.txtTyGia.Click += new System.EventHandler(this.txtTyGia_TextChanged);
            this.txtTyGia.TextChanged += new System.EventHandler(this.txtTyGia_TextChanged);
            // 
            // cboNhaCungCap
            // 
            this.cboNhaCungCap.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboNhaCungCap.FormattingEnabled = true;
            this.cboNhaCungCap.Location = new System.Drawing.Point(438, 74);
            this.cboNhaCungCap.Name = "cboNhaCungCap";
            this.cboNhaCungCap.Size = new System.Drawing.Size(537, 45);
            this.cboNhaCungCap.TabIndex = 7;
            // 
            // dtpNgayNhap
            // 
            this.dtpNgayNhap.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpNgayNhap.Location = new System.Drawing.Point(438, 19);
            this.dtpNgayNhap.Name = "dtpNgayNhap";
            this.dtpNgayNhap.Size = new System.Drawing.Size(537, 44);
            this.dtpNgayNhap.TabIndex = 6;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(37, 280);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(128, 37);
            this.label6.TabIndex = 5;
            this.label6.Text = "Ghi chú";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(37, 225);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(185, 37);
            this.label5.TabIndex = 4;
            this.label5.Text = "Mã vận đơn";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(35, 175);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(334, 37);
            this.label4.TabIndex = 3;
            this.label4.Text = "Phí vận chuyển (VND)";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(37, 126);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(282, 37);
            this.label3.TabIndex = 2;
            this.label3.Text = "Tỷ giá (VND/CNY)";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(37, 74);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(217, 37);
            this.label2.TabIndex = 1;
            this.label2.Text = "Nhà cung cấp";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(37, 19);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(173, 37);
            this.label1.TabIndex = 0;
            this.label1.Text = "Ngày nhập";
            // 
            // pnlDuoi
            // 
            this.pnlDuoi.Controls.Add(this.btnPhieuMoi);
            this.pnlDuoi.Controls.Add(this.btnLuu);
            this.pnlDuoi.Controls.Add(this.lblTongVND);
            this.pnlDuoi.Controls.Add(this.lblTongCNY);
            this.pnlDuoi.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlDuoi.Location = new System.Drawing.Point(0, 663);
            this.pnlDuoi.Name = "pnlDuoi";
            this.pnlDuoi.Size = new System.Drawing.Size(1773, 140);
            this.pnlDuoi.TabIndex = 1;
            // 
            // btnPhieuMoi
            // 
            this.btnPhieuMoi.Location = new System.Drawing.Point(947, 35);
            this.btnPhieuMoi.Name = "btnPhieuMoi";
            this.btnPhieuMoi.Size = new System.Drawing.Size(213, 86);
            this.btnPhieuMoi.TabIndex = 3;
            this.btnPhieuMoi.Text = "Phiếu mới";
            this.btnPhieuMoi.UseVisualStyleBackColor = true;
            this.btnPhieuMoi.Click += new System.EventHandler(this.btnPhieuMoi_Click);
            // 
            // btnLuu
            // 
            this.btnLuu.Location = new System.Drawing.Point(584, 35);
            this.btnLuu.Name = "btnLuu";
            this.btnLuu.Size = new System.Drawing.Size(220, 93);
            this.btnLuu.TabIndex = 2;
            this.btnLuu.Text = "Lưu phiếu nhập";
            this.btnLuu.UseVisualStyleBackColor = true;
            this.btnLuu.Click += new System.EventHandler(this.btnLuu_Click);
            // 
            // lblTongVND
            // 
            this.lblTongVND.AutoSize = true;
            this.lblTongVND.Location = new System.Drawing.Point(28, 84);
            this.lblTongVND.Name = "lblTongVND";
            this.lblTongVND.Size = new System.Drawing.Size(329, 37);
            this.lblTongVND.TabIndex = 1;
            this.lblTongVND.Text = "Tổng chi phí (VND): 0";
            // 
            // lblTongCNY
            // 
            this.lblTongCNY.AutoSize = true;
            this.lblTongCNY.Location = new System.Drawing.Point(28, 18);
            this.lblTongCNY.Name = "lblTongCNY";
            this.lblTongCNY.Size = new System.Drawing.Size(368, 37);
            this.lblTongCNY.TabIndex = 0;
            this.lblTongCNY.Text = "Tổng tiền hàng (CNY): 0";
            // 
            // dgvChiTiet
            // 
            this.dgvChiTiet.AllowUserToAddRows = false;
            this.dgvChiTiet.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvChiTiet.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvChiTiet.Location = new System.Drawing.Point(0, 390);
            this.dgvChiTiet.Name = "dgvChiTiet";
            this.dgvChiTiet.ReadOnly = true;
            this.dgvChiTiet.RowHeadersWidth = 123;
            this.dgvChiTiet.RowTemplate.Height = 46;
            this.dgvChiTiet.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvChiTiet.Size = new System.Drawing.Size(1773, 273);
            this.dgvChiTiet.TabIndex = 3;
            // 
            // FrmPhieuNhap
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(19F, 37F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(1773, 803);
            this.Controls.Add(this.dgvChiTiet);
            this.Controls.Add(this.pnlDuoi);
            this.Controls.Add(this.pnlNhapLieu);
            this.Name = "FrmPhieuNhap";
            this.Text = "Lập phiếu nhập";
            this.Load += new System.EventHandler(this.FrmPhieuNhap_Load);
            this.pnlNhapLieu.ResumeLayout(false);
            this.pnlNhapLieu.PerformLayout();
            this.pnlDuoi.ResumeLayout(false);
            this.pnlDuoi.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvChiTiet)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlNhapLieu;
        private System.Windows.Forms.Panel pnlDuoi;
        private System.Windows.Forms.DataGridView dgvChiTiet;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cboNhaCungCap;
        private System.Windows.Forms.DateTimePicker dtpNgayNhap;
        private System.Windows.Forms.TextBox txtGhiChu;
        private System.Windows.Forms.TextBox txtMaVanDon;
        private System.Windows.Forms.TextBox txtPhiVanChuyen;
        private System.Windows.Forms.TextBox txtTyGia;
        private System.Windows.Forms.Button btnThemDong;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.ComboBox cboMatHang;
        private System.Windows.Forms.Button btnXoaDong;
        private System.Windows.Forms.TextBox txtDonGiaCNY;
        private System.Windows.Forms.TextBox txtSoLuong;
        private System.Windows.Forms.Label lblTongCNY;
        private System.Windows.Forms.Label lblTongVND;
        private System.Windows.Forms.Button btnLuu;
        private System.Windows.Forms.Button btnPhieuMoi;
    }
}