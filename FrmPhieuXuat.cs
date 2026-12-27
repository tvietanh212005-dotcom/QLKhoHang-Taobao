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
    public partial class FrmPhieuXuat : Form
    {
        private const string TieuDe = "Phiếu xuất";

        private DataTable dtChiTiet;

        public FrmPhieuXuat()
        {
            InitializeComponent();
            KhoiTao();
        }

        // Hàm rỗng, giữ lại phòng khi file giao diện có nối sự kiện Load
        private void FrmPhieuXuat_Load(object sender, EventArgs e)
        {
        }

        private void KhoiTao()
        {
            // Bảng chứa các dòng chi tiết đang soạn (chưa lưu vào CSDL)
            dtChiTiet = new DataTable();
            dtChiTiet.Columns.Add("MaMH", typeof(int));
            dtChiTiet.Columns.Add("TenMH", typeof(string));
            dtChiTiet.Columns.Add("SoLuong", typeof(int));
            dtChiTiet.Columns.Add("DonGiaBan", typeof(decimal));
            dtChiTiet.Columns.Add("ThanhTien", typeof(decimal));

            dgvChiTiet.DataSource = dtChiTiet;
            dgvChiTiet.Columns["MaMH"].HeaderText = "Mã MH";
            dgvChiTiet.Columns["TenMH"].HeaderText = "Tên mặt hàng";
            dgvChiTiet.Columns["SoLuong"].HeaderText = "Số lượng";
            dgvChiTiet.Columns["DonGiaBan"].HeaderText = "Đơn giá bán (VND)";
            dgvChiTiet.Columns["ThanhTien"].HeaderText = "Thành tiền (VND)";
            dgvChiTiet.Columns["DonGiaBan"].DefaultCellStyle.Format = "N0";
            dgvChiTiet.Columns["ThanhTien"].DefaultCellStyle.Format = "N0";

            cboKhachHang.DropDownStyle = ComboBoxStyle.DropDownList;
            cboMatHang.DropDownStyle = ComboBoxStyle.DropDownList;

            cboKhachHang.DataSource = DataProvider.GetTable(
                "SELECT MaKH, TenKH FROM KhachHang ORDER BY TenKH");
            cboKhachHang.DisplayMember = "TenKH";
            cboKhachHang.ValueMember = "MaKH";

            cboMatHang.DataSource = DataProvider.GetTable(
                "SELECT MaMH, TenMH FROM MatHang ORDER BY TenMH");
            cboMatHang.DisplayMember = "TenMH";
            cboMatHang.ValueMember = "MaMH";

            PhieuMoi();
        }

        private void PhieuMoi()
        {
            dtChiTiet.Clear();
            txtGhiChu.Clear();
            txtSoLuong.Clear();
            dtpNgayXuat.Value = DateTime.Today;
            if (cboKhachHang.Items.Count > 0) cboKhachHang.SelectedIndex = 0;
            if (cboMatHang.Items.Count > 0) cboMatHang.SelectedIndex = 0;
            CapNhatTonKho();
            TinhTong();
        }

        // Hiện tồn kho hiện tại và điền sẵn giá bán của mặt hàng đang chọn
        private void CapNhatTonKho()
        {
            DataRowView drv = cboMatHang.SelectedItem as DataRowView;
            if (drv == null) return;

            int maMH = Convert.ToInt32(drv["MaMH"]);
            DataTable dt = DataProvider.GetTable(
                "SELECT SoLuongTon, GiaBan FROM MatHang WHERE MaMH = @ma",
                new SqlParameter("@ma", maMH));
            if (dt.Rows.Count == 0) return;

            lblTonKho.Text = "Tồn kho (" + drv["TenMH"] + "): "
                             + Convert.ToInt32(dt.Rows[0]["SoLuongTon"]);
            txtDonGiaBan.Text = Convert.ToDecimal(dt.Rows[0]["GiaBan"]).ToString("0");
        }

        private void TinhTong()
        {
            if (dtChiTiet == null) return;

            decimal tong = 0;
            foreach (DataRow r in dtChiTiet.Rows)
                tong += Convert.ToDecimal(r["ThanhTien"]);

            lblTongTien.Text = "Tổng tiền (VND): " + tong.ToString("N0");
        }

        private object GiaTriHoacNull(string s)
        {
            s = s.Trim();
            if (s == "") return DBNull.Value;
            return s;
        }

        private void cboMatHang_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (dtChiTiet == null) return;   // form chưa khởi tạo xong
            CapNhatTonKho();
        }

        private void btnThemDong_Click(object sender, EventArgs e)
        {
            DataRowView drv = cboMatHang.SelectedItem as DataRowView;
            if (drv == null)
            {
                ThongBao.CanhBao("Vui lòng chọn mặt hàng.", TieuDe);
                return;
            }

            int sl;
            if (!Nhap.TrySoLuong(txtSoLuong.Text, out sl))
            {
                ThongBao.CanhBao("Số lượng phải là số nguyên từ 1 đến 1.000.000.", TieuDe);
                txtSoLuong.Focus();
                return;
            }

            decimal dg;
            if (!Nhap.TryTienVND(txtDonGiaBan.Text, out dg))
            {
                ThongBao.CanhBao("Đơn giá bán phải là số nguyên không âm, ví dụ 950000 hoặc 950.000.", TieuDe);
                txtDonGiaBan.Focus();
                return;
            }

            int maMH = Convert.ToInt32(drv["MaMH"]);
            string tenMH = drv["TenMH"].ToString();

            // Quy tắc: trong một phiếu, mỗi mặt hàng chỉ có một dòng
            foreach (DataRow r in dtChiTiet.Rows)
            {
                if (Convert.ToInt32(r["MaMH"]) == maMH)
                {
                    ThongBao.CanhBao("Mặt hàng này đã có trong phiếu. Hãy xóa dòng cũ nếu muốn nhập lại.", TieuDe);
                    return;
                }
            }

            // Quy tắc: không xuất quá số lượng đang tồn
            object ob = DataProvider.Scalar(
                "SELECT SoLuongTon FROM MatHang WHERE MaMH = @ma",
                new SqlParameter("@ma", maMH));
            int ton = ob == null ? 0 : Convert.ToInt32(ob);
            if (sl > ton)
            {
                ThongBao.CanhBao("Không đủ hàng: tồn kho chỉ còn " + ton + ", bạn yêu cầu xuất " + sl + ".", TieuDe);
                txtSoLuong.Focus();
                return;
            }

            DataRow dong = dtChiTiet.NewRow();
            dong["MaMH"] = maMH;
            dong["TenMH"] = tenMH;
            dong["SoLuong"] = sl;
            dong["DonGiaBan"] = dg;
            dong["ThanhTien"] = sl * dg;
            dtChiTiet.Rows.Add(dong);

            txtSoLuong.Clear();
            cboMatHang.Focus();
            TinhTong();
        }

        private void btnXoaDong_Click(object sender, EventArgs e)
        {
            // Chỉ xóa những dòng người dùng đã thật sự chọn (dòng được tô sáng).
            // Không dùng CurrentRow: dòng "hiện hành" vẫn tồn tại dù không dòng nào được tô sáng.
            List<DataRow> canXoa = new List<DataRow>();
            foreach (DataGridViewRow dong in dgvChiTiet.SelectedRows)
            {
                DataRowView drv = dong.DataBoundItem as DataRowView;
                if (drv != null) canXoa.Add(drv.Row);
            }

            if (canXoa.Count == 0)
            {
                ThongBao.CanhBao("Vui lòng chọn dòng cần xóa.", TieuDe);
                return;
            }

            foreach (DataRow r in canXoa) dtChiTiet.Rows.Remove(r);
            TinhTong();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (cboKhachHang.SelectedValue == null)
            {
                ThongBao.CanhBao("Vui lòng chọn khách hàng.", TieuDe);
                return;
            }

            // Ngày xuất ở tương lai sẽ làm sai thống kê doanh thu
            if (dtpNgayXuat.Value.Date > DateTime.Today)
            {
                ThongBao.CanhBao("Ngày xuất không được sau ngày hôm nay (" + DateTime.Today.ToString("dd/MM/yyyy") + ").", TieuDe);
                dtpNgayXuat.Focus();
                return;
            }

            // Ô đơn giá luôn được điền sẵn giá bán, nên chỉ ô số lượng mới cho biết có dòng gõ dở
            bool dangGoDo = txtSoLuong.Text.Trim() != "";
            if (dtChiTiet.Rows.Count == 0)
            {
                if (dangGoDo)
                    ThongBao.CanhBao("Bạn đã gõ số lượng nhưng chưa bấm \"Thêm dòng\", nên phiếu vẫn chưa có dòng nào.\n"
                        + "Hãy bấm \"Thêm dòng\" trước rồi mới lưu.", TieuDe);
                else
                    ThongBao.CanhBao("Phiếu chưa có dòng mặt hàng nào.", TieuDe);
                return;
            }

            // Có dòng gõ dở chưa được thêm: hỏi lại, kẻo phiếu lưu thiếu hàng mà người dùng không biết
            if (dangGoDo && !ThongBao.Hoi(
                    "Bạn đã gõ số lượng cho mặt hàng \"" + cboMatHang.Text + "\" nhưng chưa bấm \"Thêm dòng\".\n"
                    + "Dòng đó sẽ KHÔNG được lưu vào phiếu.\n\n"
                    + "Vẫn lưu phiếu như hiện có (" + dtChiTiet.Rows.Count + " dòng)?",
                    TieuDe, MessageBoxIcon.Warning))
                return;

            int maPX;
            try
            {
                maPX = DataProvider.LuuPhieuXuat(
                    dtpNgayXuat.Value,
                    Convert.ToInt32(cboKhachHang.SelectedValue),
                    GiaTriHoacNull(txtGhiChu.Text),
                    dtChiTiet);
            }
            catch (SqlException ex)
            {
                if (ex.Number == 547)
                    ThongBao.Loi("Không thể lưu: có mặt hàng xuất quá số tồn kho. Toàn bộ phiếu đã bị hủy.\n"
                        + "Số tồn kho đã được hiển thị lại, hãy kiểm tra số lượng rồi lưu lại.", TieuDe);
                else
                    ThongBao.Loi("Lỗi khi lưu, toàn bộ phiếu đã bị hủy:\n" + ex.Message, TieuDe);
                LamMoiTonKhoSauLoi();
                return;
            }
            catch (Exception ex)
            {
                ThongBao.Loi("Không lưu được phiếu (phiếu vẫn đang soạn, chưa mất):\n" + ex.Message, TieuDe);
                return;
            }

            ThongBao.ThongTin("Đã lưu phiếu xuất số " + maPX + ". Tồn kho đã được cập nhật.", TieuDe);
            PhieuMoi();
        }

        // Sau khi lưu thất bại, tồn kho thật có thể đã khác số đang hiện trên màn hình
        private void LamMoiTonKhoSauLoi()
        {
            try { CapNhatTonKho(); }
            catch (Exception) { }   // lỗi này đã được báo ở trên (thường là mất kết nối), không báo thêm lần nữa
        }

        private void btnPhieuMoi_Click(object sender, EventArgs e)
        {
            // Đang có dòng chưa lưu thì hỏi trước khi bỏ
            if (dtChiTiet.Rows.Count > 0 && !ThongBao.Hoi(
                    "Phiếu đang soạn có " + dtChiTiet.Rows.Count + " dòng chưa lưu.\n"
                    + "Lập phiếu mới sẽ BỎ toàn bộ các dòng này. Tiếp tục?",
                    TieuDe, MessageBoxIcon.Warning))
                return;
            PhieuMoi();
        }

    }
}
