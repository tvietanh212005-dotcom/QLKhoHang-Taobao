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
    public partial class FrmPhieuNhap : Form
    {
        private const string TieuDe = "Phiếu nhập";

        private DataTable dtChiTiet;

        public FrmPhieuNhap()
        {
            InitializeComponent();
            KhoiTao();
        }
        // Hàm rỗng, giữ lại vì file giao diện đang nối sự kiện Load vào đây
        private void FrmPhieuNhap_Load(object sender, EventArgs e)
        {
        }

        private void KhoiTao()
        {
            // Bảng chứa các dòng chi tiết đang soạn (chưa lưu vào CSDL)
            dtChiTiet = new DataTable();
            dtChiTiet.Columns.Add("MaMH", typeof(int));
            dtChiTiet.Columns.Add("TenMH", typeof(string));
            dtChiTiet.Columns.Add("SoLuong", typeof(int));
            dtChiTiet.Columns.Add("DonGiaCNY", typeof(decimal));
            dtChiTiet.Columns.Add("ThanhTienCNY", typeof(decimal));

            dgvChiTiet.DataSource = dtChiTiet;
            dgvChiTiet.Columns["MaMH"].HeaderText = "Mã MH";
            dgvChiTiet.Columns["TenMH"].HeaderText = "Tên mặt hàng";
            dgvChiTiet.Columns["SoLuong"].HeaderText = "Số lượng";
            dgvChiTiet.Columns["DonGiaCNY"].HeaderText = "Đơn giá (CNY)";
            dgvChiTiet.Columns["ThanhTienCNY"].HeaderText = "Thành tiền (CNY)";
            dgvChiTiet.Columns["DonGiaCNY"].DefaultCellStyle.Format = "N2";
            dgvChiTiet.Columns["ThanhTienCNY"].DefaultCellStyle.Format = "N2";

            cboNhaCungCap.DropDownStyle = ComboBoxStyle.DropDownList;
            cboMatHang.DropDownStyle = ComboBoxStyle.DropDownList;

            cboNhaCungCap.DataSource = DataProvider.GetTable(
                "SELECT MaNCC, TenShop FROM NhaCungCap ORDER BY TenShop");
            cboNhaCungCap.DisplayMember = "TenShop";
            cboNhaCungCap.ValueMember = "MaNCC";

            cboMatHang.DataSource = DataProvider.GetTable(
                "SELECT MaMH, TenMH FROM MatHang ORDER BY TenMH");
            cboMatHang.DisplayMember = "TenMH";
            cboMatHang.ValueMember = "MaMH";

            PhieuMoi();
        }

        private void PhieuMoi()
        {
            dtChiTiet.Clear();
            txtMaVanDon.Clear();
            txtGhiChu.Clear();
            txtSoLuong.Clear();
            txtDonGiaCNY.Clear();
            txtTyGia.Text = "3600";
            txtPhiVanChuyen.Text = "0";
            dtpNgayNhap.Value = DateTime.Today;
            if (cboNhaCungCap.Items.Count > 0) cboNhaCungCap.SelectedIndex = 0;
            if (cboMatHang.Items.Count > 0) cboMatHang.SelectedIndex = 0;
            TinhTong();
        }

        // Tổng VND = (tổng tiền hàng CNY) x tỷ giá + phí vận chuyển
        private void TinhTong()
        {
            if (dtChiTiet == null) return;

            decimal tongCNY = 0;
            foreach (DataRow r in dtChiTiet.Rows)
                tongCNY += Convert.ToDecimal(r["ThanhTienCNY"]);

            lblTongCNY.Text = "Tổng tiền hàng (CNY): " + tongCNY.ToString("N2");

            // Tỷ giá hoặc phí chưa hợp lệ (đang gõ dở, gõ sai) thì không hiện con số sai
            decimal tyGia, phi;
            if (Nhap.TryTyGia(txtTyGia.Text, out tyGia) && Nhap.TryTienVND(txtPhiVanChuyen.Text, out phi))
                lblTongVND.Text = "Tổng chi phí (VND): " + (tongCNY * tyGia + phi).ToString("N0");
            else
                lblTongVND.Text = "Tổng chi phí (VND): —";
        }

        private object GiaTriHoacNull(string s)
        {
            s = s.Trim();
            if (s == "") return DBNull.Value;
            return s;
        }

        // Người dùng đã gõ số lượng / đơn giá nhưng chưa bấm "Thêm dòng"?
        private bool CoDongDangGoDo()
        {
            return txtSoLuong.Text.Trim() != "" || txtDonGiaCNY.Text.Trim() != "";
        }

        private void txtTyGia_TextChanged(object sender, EventArgs e)
        {
            TinhTong();
        }

        private void txtPhiVanChuyen_TextChanged(object sender, EventArgs e)
        {
            TinhTong();
        }

        private void btnThemDong_Click(object sender, EventArgs e)
        {
            if (cboMatHang.SelectedValue == null)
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
            if (!Nhap.TryCNY(txtDonGiaCNY.Text, out dg))
            {
                ThongBao.CanhBao("Đơn giá (CNY) phải là số không âm, tối đa 2 chữ số thập phân (ví dụ 12.5 hoặc 12,50), không quá 1.000.000.", TieuDe);
                txtDonGiaCNY.Focus();
                return;
            }

            int maMH = Convert.ToInt32(cboMatHang.SelectedValue);

            // Quy tắc: trong một phiếu, mỗi mặt hàng chỉ có một dòng
            foreach (DataRow r in dtChiTiet.Rows)
            {
                if (Convert.ToInt32(r["MaMH"]) == maMH)
                {
                    ThongBao.CanhBao("Mặt hàng này đã có trong phiếu. Hãy xóa dòng cũ nếu muốn nhập lại.", TieuDe);
                    return;
                }
            }

            DataRow dong = dtChiTiet.NewRow();
            dong["MaMH"] = maMH;
            dong["TenMH"] = cboMatHang.Text;
            dong["SoLuong"] = sl;
            dong["DonGiaCNY"] = dg;
            dong["ThanhTienCNY"] = sl * dg;
            dtChiTiet.Rows.Add(dong);

            txtSoLuong.Clear();
            txtDonGiaCNY.Clear();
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
            if (cboNhaCungCap.SelectedValue == null)
            {
                ThongBao.CanhBao("Vui lòng chọn nhà cung cấp.", TieuDe);
                return;
            }

            // Hàng nhập về rồi mới lập phiếu, nên ngày nhập không thể ở tương lai
            if (dtpNgayNhap.Value.Date > DateTime.Today)
            {
                ThongBao.CanhBao("Ngày nhập không được sau ngày hôm nay (" + DateTime.Today.ToString("dd/MM/yyyy") + ").", TieuDe);
                dtpNgayNhap.Focus();
                return;
            }

            decimal tyGia, phi;
            if (!Nhap.TryTyGia(txtTyGia.Text, out tyGia))
            {
                ThongBao.CanhBao("Tỷ giá phải là số từ 1.000 đến 10.000 (VND cho 1 CNY), ví dụ 3600 hoặc 3.650.", TieuDe);
                txtTyGia.Focus();
                return;
            }
            if (!Nhap.TryTienVND(txtPhiVanChuyen.Text, out phi))
            {
                ThongBao.CanhBao("Phí vận chuyển phải là số nguyên không âm, ví dụ 0, 150000 hoặc 150.000.", TieuDe);
                txtPhiVanChuyen.Focus();
                return;
            }

            bool dangGoDo = CoDongDangGoDo();
            if (dtChiTiet.Rows.Count == 0)
            {
                if (dangGoDo)
                    ThongBao.CanhBao("Bạn đã gõ số lượng / đơn giá nhưng chưa bấm \"Thêm dòng\", nên phiếu vẫn chưa có dòng nào.\n"
                        + "Hãy bấm \"Thêm dòng\" trước rồi mới lưu.", TieuDe);
                else
                    ThongBao.CanhBao("Phiếu chưa có dòng mặt hàng nào.", TieuDe);
                return;
            }

            // Có dòng gõ dở chưa được thêm: hỏi lại, kẻo phiếu lưu thiếu hàng mà người dùng không biết
            if (dangGoDo && !ThongBao.Hoi(
                    "Bạn đã gõ số lượng / đơn giá cho mặt hàng \"" + cboMatHang.Text + "\" nhưng chưa bấm \"Thêm dòng\".\n"
                    + "Dòng đó sẽ KHÔNG được lưu vào phiếu.\n\n"
                    + "Vẫn lưu phiếu như hiện có (" + dtChiTiet.Rows.Count + " dòng)?",
                    TieuDe, MessageBoxIcon.Warning))
                return;

            int maPN;
            try
            {
                maPN = DataProvider.LuuPhieuNhap(
                    dtpNgayNhap.Value,
                    Convert.ToInt32(cboNhaCungCap.SelectedValue),
                    tyGia, phi,
                    GiaTriHoacNull(txtMaVanDon.Text),
                    GiaTriHoacNull(txtGhiChu.Text),
                    dtChiTiet);
            }
            catch (SqlException ex)
            {
                ThongBao.Loi("Lỗi khi lưu, toàn bộ phiếu đã bị hủy:\n" + ex.Message, TieuDe);
                return;
            }
            catch (Exception ex)
            {
                ThongBao.Loi("Không lưu được phiếu (phiếu vẫn đang soạn, chưa mất):\n" + ex.Message, TieuDe);
                return;
            }

            ThongBao.ThongTin("Đã lưu phiếu nhập số " + maPN + ". Tồn kho đã được cập nhật.", TieuDe);
            PhieuMoi();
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

        private void cboMatHang_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
