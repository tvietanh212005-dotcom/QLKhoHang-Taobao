using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace QLKhoHang
{
    // Xem lại các phiếu nhập / phiếu xuất đã lưu và xóa phiếu.
    // Giao diện được dựng bằng code (giống menu của FrmChinh) vì form có HAI lưới:
    // lưới trên là danh sách phiếu, lưới dưới là chi tiết của phiếu đang chọn.
    public class FrmXemPhieu : Form
    {
        private const string TieuDe = "Xem và xóa phiếu";

        private const int LoaiNhap = 0;
        private const int LoaiXuat = 1;

        private TableLayoutPanel tlpGoc;
        private Label lblTieuDe, lblDanhSach, lblChiTiet, lblTong;
        private ComboBox cboLoaiPhieu;
        private CheckBox chkLocNgay;
        private DateTimePicker dtpTuNgay, dtpDenNgay;
        private Button btnXem, btnXoa;
        private DataGridView dgvPhieu, dgvChiTiet;

        private int loaiDangHien = LoaiNhap;   // loại phiếu mà lưới phiếu ĐANG hiển thị
        private bool dangNap;                  // true khi đang nạp lưới: bỏ qua sự kiện chọn dòng

        public FrmXemPhieu()
        {
            Text = "Xem và xóa phiếu đã lưu";
            DungGiaoDien();
            Load += FrmXemPhieu_Load;
        }

        // ===================== DỰNG GIAO DIỆN =====================
        private void DungGiaoDien()
        {
            lblTieuDe = new Label();
            lblTieuDe.Name = "lblTieuDeForm";
            lblTieuDe.Text = "Xem và xóa phiếu đã lưu";
            lblTieuDe.Dock = DockStyle.Fill;
            lblTieuDe.Margin = Padding.Empty;
            lblTieuDe.Padding = new Padding(16, 0, 0, 0);
            lblTieuDe.TextAlign = ContentAlignment.MiddleLeft;

            // ----- thanh chọn loại phiếu và lọc ngày -----
            cboLoaiPhieu = new ComboBox();
            cboLoaiPhieu.Name = "cboLoaiPhieu";
            cboLoaiPhieu.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLoaiPhieu.Items.Add("Phiếu nhập");
            cboLoaiPhieu.Items.Add("Phiếu xuất");
            cboLoaiPhieu.SelectedIndex = LoaiNhap;
            cboLoaiPhieu.Width = 170;

            chkLocNgay = new CheckBox();
            chkLocNgay.Name = "chkLocNgay";
            chkLocNgay.Text = "Lọc theo ngày";
            chkLocNgay.AutoSize = true;

            dtpTuNgay = new DateTimePicker();
            dtpTuNgay.Name = "dtpTuNgay";
            dtpTuNgay.Width = 170;
            dtpTuNgay.Value = new DateTime(DateTime.Today.Year, 1, 1);
            dtpTuNgay.Enabled = false;

            dtpDenNgay = new DateTimePicker();
            dtpDenNgay.Name = "dtpDenNgay";
            dtpDenNgay.Width = 170;
            dtpDenNgay.Value = DateTime.Today;
            dtpDenNgay.Enabled = false;

            btnXem = new Button();
            btnXem.Name = "btnXem";
            btnXem.Text = "Xem phiếu";

            FlowLayoutPanel thanhLoc = new FlowLayoutPanel();
            thanhLoc.Name = "flpLoc";
            thanhLoc.Dock = DockStyle.Fill;
            thanhLoc.AutoSize = true;
            thanhLoc.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            thanhLoc.WrapContents = false;
            thanhLoc.Margin = Padding.Empty;
            thanhLoc.Padding = new Padding(16, 10, 16, 10);
            ThemVaoLoc(thanhLoc, TaoNhan("Loại phiếu"), 8);
            ThemVaoLoc(thanhLoc, cboLoaiPhieu, 28);
            ThemVaoLoc(thanhLoc, chkLocNgay, 20);
            ThemVaoLoc(thanhLoc, TaoNhan("Từ ngày"), 8);
            ThemVaoLoc(thanhLoc, dtpTuNgay, 20);
            ThemVaoLoc(thanhLoc, TaoNhan("Đến ngày"), 8);
            ThemVaoLoc(thanhLoc, dtpDenNgay, 28);
            ThemVaoLoc(thanhLoc, btnXem, 0);

            // ----- hai lưới -----
            lblDanhSach = TaoNhanTieuDe("Danh sách phiếu");
            dgvPhieu = TaoLuoi("dgvPhieu");
            lblChiTiet = TaoNhanTieuDe("");
            dgvChiTiet = TaoLuoi("dgvChiTiet");

            // ----- thanh dưới: tổng hợp + nút xóa -----
            lblTong = new Label();
            lblTong.Name = "lblTong";
            lblTong.Dock = DockStyle.Fill;
            lblTong.AutoSize = false;
            lblTong.TextAlign = ContentAlignment.MiddleLeft;
            lblTong.Margin = Padding.Empty;

            btnXoa = new Button();
            btnXoa.Name = "btnXoa";                // tên btnXoa: Theme tô màu đỏ
            btnXoa.Text = "Xóa phiếu";
            btnXoa.Anchor = AnchorStyles.Right;

            TableLayoutPanel thanhDuoi = new TableLayoutPanel();
            thanhDuoi.Name = "tlpDay";
            thanhDuoi.Dock = DockStyle.Fill;
            thanhDuoi.Margin = Padding.Empty;
            thanhDuoi.Padding = new Padding(16, 8, 16, 8);
            thanhDuoi.ColumnCount = 2;
            thanhDuoi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            thanhDuoi.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            thanhDuoi.RowCount = 1;
            thanhDuoi.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            thanhDuoi.Controls.Add(lblTong, 0, 0);
            thanhDuoi.Controls.Add(btnXoa, 1, 0);

            // ----- khung gốc xếp theo chiều dọc -----
            tlpGoc = new TableLayoutPanel();
            tlpGoc.Name = "tlpGoc";
            tlpGoc.Dock = DockStyle.Fill;
            tlpGoc.Margin = Padding.Empty;
            tlpGoc.Padding = Padding.Empty;
            tlpGoc.ColumnCount = 1;
            tlpGoc.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpGoc.RowCount = 7;
            tlpGoc.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));    // tiêu đề (chỉnh lại khi Load)
            tlpGoc.RowStyles.Add(new RowStyle(SizeType.AutoSize));         // thanh lọc
            tlpGoc.RowStyles.Add(new RowStyle(SizeType.AutoSize));         // nhãn danh sách
            tlpGoc.RowStyles.Add(new RowStyle(SizeType.Percent, 45F));     // lưới phiếu
            tlpGoc.RowStyles.Add(new RowStyle(SizeType.AutoSize));         // nhãn chi tiết
            tlpGoc.RowStyles.Add(new RowStyle(SizeType.Percent, 55F));     // lưới chi tiết
            tlpGoc.RowStyles.Add(new RowStyle(SizeType.Absolute, 60F));    // thanh dưới (chỉnh lại khi Load)
            tlpGoc.Controls.Add(lblTieuDe, 0, 0);
            tlpGoc.Controls.Add(thanhLoc, 0, 1);
            tlpGoc.Controls.Add(lblDanhSach, 0, 2);
            tlpGoc.Controls.Add(dgvPhieu, 0, 3);
            tlpGoc.Controls.Add(lblChiTiet, 0, 4);
            tlpGoc.Controls.Add(dgvChiTiet, 0, 5);
            tlpGoc.Controls.Add(thanhDuoi, 0, 6);
            Controls.Add(tlpGoc);

            // ----- nối sự kiện (sau khi đã đặt giá trị ban đầu, để không kích hoạt nhầm) -----
            cboLoaiPhieu.SelectedIndexChanged += cboLoaiPhieu_SelectedIndexChanged;
            chkLocNgay.CheckedChanged += chkLocNgay_CheckedChanged;
            btnXem.Click += btnXem_Click;
            btnXoa.Click += btnXoa_Click;
            dgvPhieu.SelectionChanged += dgvPhieu_SelectionChanged;
        }

        private static Label TaoNhan(string chu)
        {
            Label l = new Label();
            l.Text = chu;
            l.AutoSize = true;
            return l;
        }

        private static Label TaoNhanTieuDe(string chu)
        {
            Label l = new Label();
            l.Text = chu;
            l.AutoSize = true;
            l.Dock = DockStyle.Fill;
            l.Margin = new Padding(16, 8, 16, 2);
            return l;
        }

        // Anchor chỉ Left: mọi control trong dòng tự canh giữa theo chiều dọc; leCuoi = khoảng cách tới control kế
        private static void ThemVaoLoc(FlowLayoutPanel p, Control c, int leCuoi)
        {
            c.Anchor = AnchorStyles.Left;
            c.Margin = new Padding(0, 0, leCuoi, 0);
            p.Controls.Add(c);
        }

        private static DataGridView TaoLuoi(string ten)
        {
            DataGridView g = new DataGridView();
            g.Name = ten;
            g.Dock = DockStyle.Fill;
            g.Margin = new Padding(16, 0, 16, 6);
            g.ReadOnly = true;
            g.AllowUserToAddRows = false;
            g.AllowUserToDeleteRows = false;
            g.MultiSelect = false;
            return g;
        }

        // ===================== NẠP FORM =====================
        private void FrmXemPhieu_Load(object sender, EventArgs e)
        {
            // Theme.Ap chạy TRƯỚC Load và đã đổi màu khung/nhãn, nên chốt lại màu và cỡ ở đây
            tlpGoc.BackColor = Theme.MauNen;

            lblTieuDe.BackColor = Theme.MauDam;
            lblTieuDe.ForeColor = Color.White;
            lblTieuDe.Font = new Font(Font.FontFamily, Font.Size * 1.4f, FontStyle.Bold);
            tlpGoc.RowStyles[0].Height = (int)(Font.Height * 2.4);

            Font dam = new Font(Font, FontStyle.Bold);
            lblDanhSach.Font = dam; lblDanhSach.ForeColor = Theme.MauDam;
            lblChiTiet.Font = dam; lblChiTiet.ForeColor = Theme.MauDam;
            lblTong.Font = dam;

            int cao = Font.Height + 16;
            foreach (Button b in new Button[] { btnXem, btnXoa })
            {
                b.Height = cao;
                b.Width = Math.Max(110, TextRenderer.MeasureText(b.Text, b.Font).Width + 40);
            }
            tlpGoc.RowStyles[6].Height = cao + 16;

            TaiDanhSach();
        }

        // ===================== NẠP DANH SÁCH PHIẾU =====================
        private void TaiDanhSach()
        {
            bool laNhap = cboLoaiPhieu.SelectedIndex == LoaiNhap;

            string cotNgay = laNhap ? "pn.NgayNhap" : "px.NgayXuat";
            string loc = "";
            List<SqlParameter> ps = new List<SqlParameter>();
            if (chkLocNgay.Checked)
            {
                DateTime tu = dtpTuNgay.Value.Date;
                DateTime den = dtpDenNgay.Value.Date;
                if (tu > den)
                {
                    ThongBao.CanhBao("\"Từ ngày\" phải nhỏ hơn hoặc bằng \"Đến ngày\".", TieuDe);
                    return;
                }
                loc = " WHERE " + cotNgay + " >= @tu AND " + cotNgay + " < @den";
                ps.Add(new SqlParameter("@tu", tu));
                ps.Add(new SqlParameter("@den", den.AddDays(1)));   // hết ngày "đến"
            }

            string sql;
            if (laNhap)
                sql = @"SELECT pn.MaPN, pn.NgayNhap, ncc.TenShop, pn.TyGia, pn.PhiVanChuyen,
                               ISNULL(ct.TongCNY, 0) AS TongCNY,
                               ISNULL(ct.TongCNY, 0) * pn.TyGia + pn.PhiVanChuyen AS TongChiPhiVND,
                               pn.MaVanDon, pn.GhiChu
                        FROM PhieuNhap pn
                        LEFT JOIN NhaCungCap ncc ON ncc.MaNCC = pn.MaNCC
                        LEFT JOIN (SELECT MaPN, SUM(SoLuong * DonGiaCNY) AS TongCNY
                                   FROM ChiTietPhieuNhap GROUP BY MaPN) ct ON ct.MaPN = pn.MaPN"
                    + loc + " ORDER BY pn.NgayNhap DESC, pn.MaPN DESC";
            else
                sql = @"SELECT px.MaPX, px.NgayXuat, kh.TenKH,
                               ISNULL(ct.TongTien, 0) AS TongTienVND,
                               px.GhiChu
                        FROM PhieuXuat px
                        LEFT JOIN KhachHang kh ON kh.MaKH = px.MaKH
                        LEFT JOIN (SELECT MaPX, SUM(SoLuong * DonGiaBan) AS TongTien
                                   FROM ChiTietPhieuXuat GROUP BY MaPX) ct ON ct.MaPX = px.MaPX"
                    + loc + " ORDER BY px.NgayXuat DESC, px.MaPX DESC";

            DataTable dt;
            try
            {
                dt = DataProvider.GetTable(sql, ps.ToArray());
            }
            catch (Exception ex)
            {
                ThongBao.Loi("Không tải được danh sách phiếu:\n" + ex.Message, TieuDe);
                return;
            }

            dangNap = true;
            try
            {
                dgvPhieu.DataSource = dt;
                loaiDangHien = laNhap ? LoaiNhap : LoaiXuat;
                if (laNhap)
                    DatTieuDe(dgvPhieu, "MaPN", "Mã phiếu", "NgayNhap", "Ngày nhập", "TenShop", "Nhà cung cấp",
                                                "TyGia", "Tỷ giá", "PhiVanChuyen", "Phí vận chuyển", "TongCNY", "Tiền hàng (CNY)",
                        "TongChiPhiVND", "Chi phí (VND)", "MaVanDon", "Mã vận đơn", "GhiChu", "Ghi chú");
                else
                    DatTieuDe(dgvPhieu, "MaPX", "Mã phiếu", "NgayXuat", "Ngày xuất", "TenKH", "Khách hàng",
                        "TongTienVND", "Tổng tiền (VND)", "GhiChu", "Ghi chú");
                Theme.DinhDangLuoi(dgvPhieu);
                XepCot(dgvPhieu, dt);
                dgvPhieu.Columns["GhiChu"].Visible = false;      // ghi chú hiện ở dòng tiêu đề phần chi tiết
                VuaKhitCot(dgvPhieu, laNhap ? "TenShop" : "TenKH");
                dgvPhieu.ClearSelection();
            }
            finally
            {
                dangNap = false;
            }

            // Tổng hợp ở thanh dưới
            string cotTong = laNhap ? "TongChiPhiVND" : "TongTienVND";
            decimal tong = 0;
            foreach (DataRow r in dt.Rows) tong += Convert.ToDecimal(r[cotTong]);
            lblTong.Text = "Số phiếu: " + dt.Rows.Count + "      "
                         + (laNhap ? "Tổng chi phí: " : "Tổng tiền: ") + tong.ToString("N0") + " VND";

            TaiChiTiet();
        }

        // ===================== NẠP CHI TIẾT PHIẾU ĐANG CHỌN =====================
        private void TaiChiTiet()
        {
            int ma;
            if (!LayMaPhieu(out ma))
            {
                dgvChiTiet.DataSource = null;
                lblChiTiet.Text = "Chi tiết phiếu: chọn một phiếu ở bảng trên để xem";
                return;
            }

            bool laNhap = loaiDangHien == LoaiNhap;
            string sql;
            if (laNhap)
                sql = @"SELECT ct.MaMH, mh.TenMH, ct.SoLuong, ct.DonGiaCNY,
                               ct.SoLuong * ct.DonGiaCNY AS ThanhTienCNY
                        FROM ChiTietPhieuNhap ct
                        JOIN MatHang mh ON mh.MaMH = ct.MaMH
                        WHERE ct.MaPN = @ma ORDER BY mh.TenMH";
            else
                sql = @"SELECT ct.MaMH, mh.TenMH, ct.SoLuong, ct.DonGiaBan,
                               ct.SoLuong * ct.DonGiaBan AS ThanhTienVND
                        FROM ChiTietPhieuXuat ct
                        JOIN MatHang mh ON mh.MaMH = ct.MaMH
                        WHERE ct.MaPX = @ma ORDER BY mh.TenMH";
            DataTable dt;
            try
            {
                dt = DataProvider.GetTable(sql, new SqlParameter("@ma", ma));
            }
            catch (Exception ex)
            {
                ThongBao.Loi("Không tải được chi tiết phiếu:\n" + ex.Message, TieuDe);
                return;
            }
            NapLuoi(dgvChiTiet, dt);
            DatTieuDe(dgvChiTiet, "MaMH", "Mã MH", "TenMH", "Tên mặt hàng", "SoLuong", "Số lượng",
                "DonGiaCNY", "Đơn giá (CNY)", "ThanhTienCNY", "Thành tiền (CNY)",
                "DonGiaBan", "Đơn giá bán (VND)", "ThanhTienVND", "Thành tiền (VND)");
            Theme.DinhDangLuoi(dgvChiTiet);
            XepCot(dgvChiTiet, dt);
            dgvChiTiet.ClearSelection();
            lblChiTiet.Text = "Chi tiết " + (laNhap ? "phiếu nhập" : "phiếu xuất") + " số " + ma
                            + " (" + dt.Rows.Count + " mặt hàng)";
            string ghiChu = Convert.ToString(dgvPhieu.SelectedRows[0].Cells["GhiChu"].Value);
            if (!string.IsNullOrWhiteSpace(ghiChu))
            {
                ghiChu = ghiChu.Replace('\r', ' ').Replace('\n', ' ').Trim();
                if (ghiChu.Length > 80) ghiChu = ghiChu.Substring(0, 80) + "...";
                lblChiTiet.Text += "     |     Ghi chú: " + ghiChu;
            }
        }

        // Lấy mã của phiếu đang được CHỌN trong lưới phiếu.
        // Dùng SelectedRows chứ không dùng CurrentRow: sau ClearSelection thì CurrentRow vẫn khác null.
        private bool LayMaPhieu(out int ma)
        {
            ma = 0;
            if (dgvPhieu.SelectedRows.Count != 1) return false;
            string cot = loaiDangHien == LoaiNhap ? "MaPN" : "MaPX";
            object v = dgvPhieu.SelectedRows[0].Cells[cot].Value;
            if (v == null || v == DBNull.Value) return false;
            ma = Convert.ToInt32(v);
            return true;
        }
        // Nạp bảng vào lưới từ đầu: xóa hết cột cũ để lưới không giữ lại cột trùng tên (GhiChu)
        // của lần nạp trước, làm lệch thứ tự cột khi đổi qua lại giữa phiếu nhập và phiếu xuất.
        private static void NapLuoi(DataGridView g, DataTable dt)
        {
            g.DataSource = null;
            g.Columns.Clear();
            g.DataSource = dt;
        }

        // Xếp cột đúng thứ tự trong câu SELECT (gán DisplayIndex rõ ràng, không trông chờ lưới tự xếp)
        private static void XepCot(DataGridView g, DataTable dt)
        {
            int vt = 0;
            foreach (DataColumn dc in dt.Columns)
                if (g.Columns.Contains(dc.ColumnName)) g.Columns[dc.ColumnName].DisplayIndex = vt++;
        }
        // Mỗi cột rộng vừa khít nội dung và tiêu đề (không bị cắt chữ "..."),
        // riêng cột cotLap giãn ra để lấp phần còn lại của lưới.
        private static void VuaKhitCot(DataGridView g, string cotLap)
        {
            Font dam = new Font(g.Font, FontStyle.Bold);
            foreach (DataGridViewColumn c in g.Columns)
            {
                if (c.Name == cotLap)
                {
                    c.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                    c.MinimumWidth = TextRenderer.MeasureText(c.HeaderText, dam).Width + 70;
                }
                else
                {
                    c.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
                }
            }
        }
        // Đặt tiêu đề tiếng Việt cho cột: các cặp (tên cột, tiêu đề); cột không có thì bỏ qua
        private static void DatTieuDe(DataGridView g, params string[] cap)
        {
            for (int i = 0; i + 1 < cap.Length; i += 2)
                if (g.Columns.Contains(cap[i])) g.Columns[cap[i]].HeaderText = cap[i + 1];
        }

        // ===================== SỰ KIỆN =====================
        private void cboLoaiPhieu_SelectedIndexChanged(object sender, EventArgs e)
        {
            TaiDanhSach();
        }

        private void chkLocNgay_CheckedChanged(object sender, EventArgs e)
        {
            dtpTuNgay.Enabled = chkLocNgay.Checked;
            dtpDenNgay.Enabled = chkLocNgay.Checked;
        }

        private void btnXem_Click(object sender, EventArgs e)
        {
            TaiDanhSach();
        }

        private void dgvPhieu_SelectionChanged(object sender, EventArgs e)
        {
            if (dangNap) return;
            TaiChiTiet();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            int ma;
            if (!LayMaPhieu(out ma))
            {
                ThongBao.ThongTin("Vui lòng chọn phiếu cần xóa ở bảng danh sách.", "Xóa phiếu");
                return;
            }

            bool laNhap = loaiDangHien == LoaiNhap;
            string ten = laNhap ? "phiếu nhập" : "phiếu xuất";
            object ngayVal = dgvPhieu.SelectedRows[0].Cells[laNhap ? "NgayNhap" : "NgayXuat"].Value;
            string ngay = Convert.ToDateTime(ngayVal).ToString("dd/MM/yyyy");

            string hoi = "Xóa " + ten + " số " + ma + " (ngày " + ngay + ")?\n\n"
                + (laNhap
                    ? "Số lượng các mặt hàng trong phiếu sẽ bị TRỪ khỏi tồn kho."
                    : "Số lượng các mặt hàng trong phiếu sẽ được CỘNG trả lại vào tồn kho.")
                + "\nThao tác này không thể hoàn tác.";
            if (!ThongBao.Hoi(hoi, "Xác nhận xóa", MessageBoxIcon.Warning))
                return;

            bool xong = false;
            try
            {
                int soPhieu = laNhap ? DataProvider.XoaPhieuNhap(ma) : DataProvider.XoaPhieuXuat(ma);
                if (soPhieu == 0)
                    ThongBao.ThongTin("Phiếu này không còn tồn tại (có thể đã bị xóa trước đó).", "Xóa phiếu");
                else
                    ThongBao.ThongTin("Đã xóa " + ten + " số " + ma + ". Tồn kho đã được điều chỉnh lại.", "Xóa phiếu");
                xong = true;
            }
            catch (SqlException ex) when (ex.Number == 547 && laNhap)
            {
                ThongBao.CanhBao("Không thể xóa phiếu nhập này: hàng trong phiếu đã được xuất bán nên tồn kho "
                    + "hiện tại không đủ để trừ lại. Phiếu vẫn được giữ nguyên.\n"
                    + "Hãy xóa các phiếu xuất liên quan trước.", "Không xóa được");
            }
            catch (Exception ex)
            {
                ThongBao.CanhBao("Lỗi khi xóa, phiếu vẫn được giữ nguyên:\n" + ex.Message, "Không xóa được");
            }

            if (xong) TaiDanhSach();
        }
    }
}