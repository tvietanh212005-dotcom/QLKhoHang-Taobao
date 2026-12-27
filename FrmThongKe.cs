using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QLKhoHang
{
    public partial class FrmThongKe : Form
    {
        private const string TieuDe = "Thống kê doanh thu";

        public FrmThongKe()
        {
            InitializeComponent();

            cboKieu.DropDownStyle = ComboBoxStyle.DropDownList;
            cboKieu.Items.Add("Theo ngày");
            cboKieu.Items.Add("Theo tháng");
            cboKieu.Items.Add("Theo khách hàng");
            cboKieu.Items.Add("Theo mặt hàng");
            cboKieu.SelectedIndex = 0;

            dtpTuNgay.Value = DateTime.Today.AddMonths(-2);
            dtpDenNgay.Value = DateTime.Today;

            // Nối sự kiện trực tiếp trong code, KHÔNG bấm đúp nút trong giao diện
            btnThongKe.Click += btnThongKe_Click;
        }

        private void btnThongKe_Click(object sender, EventArgs e)
        {
            DateTime tu = dtpTuNgay.Value.Date;
            DateTime den = dtpDenNgay.Value.Date;
            if (tu > den)
            {
                // Xóa kết quả cũ: kẻo bảng và tổng doanh thu của lần thống kê trước vẫn hiện sau hộp thoại lỗi
                XoaKetQua();
                ThongBao.CanhBao("Ngày bắt đầu không được sau ngày kết thúc.", TieuDe);
                return;
            }

            string sql;
            switch (cboKieu.SelectedIndex)
            {
                case 0: // theo ngày
                    sql = @"SELECT px.NgayXuat AS Ngay,
                                   COUNT(DISTINCT px.MaPX) AS SoPhieu,
                                   SUM(ct.SoLuong) AS TongSoLuong,
                                   SUM(ct.SoLuong * ct.DonGiaBan) AS DoanhThu
                            FROM PhieuXuat px
                            JOIN ChiTietPhieuXuat ct ON px.MaPX = ct.MaPX
                            WHERE px.NgayXuat >= @tu AND px.NgayXuat <= @den
                            GROUP BY px.NgayXuat
                            ORDER BY px.NgayXuat";
                    break;
                case 1: // theo tháng
                    sql = @"SELECT YEAR(px.NgayXuat) AS Nam,
                                   MONTH(px.NgayXuat) AS Thang,
                                   COUNT(DISTINCT px.MaPX) AS SoPhieu,
                                   SUM(ct.SoLuong) AS TongSoLuong,
                                   SUM(ct.SoLuong * ct.DonGiaBan) AS DoanhThu
                            FROM PhieuXuat px
                            JOIN ChiTietPhieuXuat ct ON px.MaPX = ct.MaPX
                            WHERE px.NgayXuat >= @tu AND px.NgayXuat <= @den
                            GROUP BY YEAR(px.NgayXuat), MONTH(px.NgayXuat)
                            ORDER BY Nam, Thang";
                    break;
                case 2: // theo khách hàng
                    sql = @"SELECT kh.TenKH AS KhachHang,
                                   COUNT(DISTINCT px.MaPX) AS SoPhieu,
                                   SUM(ct.SoLuong) AS TongSoLuong,
                                   SUM(ct.SoLuong * ct.DonGiaBan) AS DoanhThu
                            FROM PhieuXuat px
                            JOIN ChiTietPhieuXuat ct ON px.MaPX = ct.MaPX
                            JOIN KhachHang kh ON px.MaKH = kh.MaKH
                            WHERE px.NgayXuat >= @tu AND px.NgayXuat <= @den
                            GROUP BY kh.MaKH, kh.TenKH
                            ORDER BY DoanhThu DESC";
                    break;
                default: // theo mặt hàng
                    sql = @"SELECT mh.TenMH AS MatHang,
                                   COUNT(DISTINCT px.MaPX) AS SoPhieu,
                                   SUM(ct.SoLuong) AS TongSoLuong,
                                   SUM(ct.SoLuong * ct.DonGiaBan) AS DoanhThu
                            FROM PhieuXuat px
                            JOIN ChiTietPhieuXuat ct ON px.MaPX = ct.MaPX
                            JOIN MatHang mh ON ct.MaMH = mh.MaMH
                            WHERE px.NgayXuat >= @tu AND px.NgayXuat <= @den
                            GROUP BY mh.MaMH, mh.TenMH
                            ORDER BY DoanhThu DESC";
                    break;
            }

            try
            {
                DataTable dt = DataProvider.GetTable(sql,
                    new SqlParameter("@tu", tu),
                    new SqlParameter("@den", den));
                dgvKetQua.DataSource = dt;

                DatTieuDe("Ngay", "Ngày");
                DatTieuDe("Nam", "Năm");
                DatTieuDe("Thang", "Tháng");
                DatTieuDe("KhachHang", "Khách hàng");
                DatTieuDe("MatHang", "Mặt hàng");
                DatTieuDe("SoPhieu", "Số phiếu");
                DatTieuDe("TongSoLuong", "Tổng số lượng");
                DatTieuDe("DoanhThu", "Doanh thu (VND)");
                if (dgvKetQua.Columns.Contains("DoanhThu"))
                    dgvKetQua.Columns["DoanhThu"].DefaultCellStyle.Format = "N0";
                if (dgvKetQua.Columns.Contains("Ngay"))
                    dgvKetQua.Columns["Ngay"].DefaultCellStyle.Format = "dd/MM/yyyy";

                decimal tong = 0;
                foreach (DataRow r in dt.Rows)
                    tong += Convert.ToDecimal(r["DoanhThu"]);
                lblTongDoanhThu.Text = "Tổng doanh thu (VND): " + tong.ToString("N0");

                if (dt.Rows.Count == 0)
                    ThongBao.ThongTin("Không có phiếu xuất nào trong khoảng thời gian này.", TieuDe);
            }
            catch (Exception ex)
            {
                ThongBao.Loi("Lỗi khi thống kê:\n" + ex.Message, TieuDe);
            }
        }

        // Bỏ bảng kết quả và đưa tổng doanh thu về 0
        private void XoaKetQua()
        {
            dgvKetQua.DataSource = null;
            dgvKetQua.Columns.Clear();
            lblTongDoanhThu.Text = "Tổng doanh thu (VND): 0";
        }

        private void DatTieuDe(string cot, string tieuDe)
        {
            if (dgvKetQua.Columns.Contains(cot))
                dgvKetQua.Columns[cot].HeaderText = tieuDe;
        }
    }
}