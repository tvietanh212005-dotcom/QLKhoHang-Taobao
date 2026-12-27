using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Globalization;

namespace QLKhoHang
{
    public partial class FrmMatHang : Form
    {
        private const string TieuDe = "Mặt hàng";

        public FrmMatHang()
        {
            InitializeComponent();
            NapComboBox();
            LoadDuLieu();
        }

        private void LoadDuLieu(string tuKhoa = "")
        {
            string sql = @"SELECT mh.MaMH, mh.TenMH, mh.MaLoai, lh.TenLoai, mh.MaNCC, ncc.TenShop,
                          mh.DonViTinh, mh.GiaNhapCNY, mh.GiaBan, mh.SoLuongTon
                   FROM MatHang mh
                   JOIN LoaiHang lh ON mh.MaLoai = lh.MaLoai
                   JOIN NhaCungCap ncc ON mh.MaNCC = ncc.MaNCC";

            if (tuKhoa == "")
            {
                sql += " ORDER BY mh.MaMH";
                dgvMatHang.DataSource = DataProvider.GetTable(sql);
            }
            else
            {
                sql += @" WHERE mh.TenMH LIKE @kw OR lh.TenLoai LIKE @kw OR ncc.TenShop LIKE @kw
                  ORDER BY mh.MaMH";
                dgvMatHang.DataSource = DataProvider.GetTable(sql,
                    new SqlParameter("@kw", "%" + Nhap.LikeEscape(tuKhoa) + "%"));
            }

            dgvMatHang.Columns["MaLoai"].Visible = false;
            dgvMatHang.Columns["MaNCC"].Visible = false;

            dgvMatHang.Columns["MaMH"].HeaderText = "Mã MH";
            dgvMatHang.Columns["TenMH"].HeaderText = "Tên mặt hàng";
            dgvMatHang.Columns["TenLoai"].HeaderText = "Loại hàng";
            dgvMatHang.Columns["TenShop"].HeaderText = "Nhà cung cấp";
            dgvMatHang.Columns["DonViTinh"].HeaderText = "ĐVT";
            dgvMatHang.Columns["GiaNhapCNY"].HeaderText = "Giá nhập (CNY)";
            dgvMatHang.Columns["GiaBan"].HeaderText = "Giá bán (VND)";
            dgvMatHang.Columns["SoLuongTon"].HeaderText = "Tồn kho";
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void NapComboBox()
        {
            cboLoaiHang.DropDownStyle = ComboBoxStyle.DropDownList;
            cboNhaCungCap.DropDownStyle = ComboBoxStyle.DropDownList;

            cboLoaiHang.DataSource = DataProvider.GetTable("SELECT MaLoai, TenLoai FROM LoaiHang");
            cboLoaiHang.DisplayMember = "TenLoai";
            cboLoaiHang.ValueMember = "MaLoai";

            cboNhaCungCap.DataSource = DataProvider.GetTable("SELECT MaNCC, TenShop FROM NhaCungCap");
            cboNhaCungCap.DisplayMember = "TenShop";
            cboNhaCungCap.ValueMember = "MaNCC";
        }

        private void LamMoi()
        {
            txtMaMH.Clear();
            txtTenMH.Clear();
            txtDonViTinh.Clear();
            txtGiaNhapCNY.Clear();
            txtGiaBan.Clear();
            txtSoLuongTon.Clear();
            if (cboLoaiHang.Items.Count > 0) cboLoaiHang.SelectedIndex = 0;
            if (cboNhaCungCap.Items.Count > 0) cboNhaCungCap.SelectedIndex = 0;
            txtTimKiem.Clear();
            LoadDuLieu();
            txtTenMH.Focus();
        }

        private bool KiemTraNhap(out decimal giaNhap, out decimal giaBan)
        {
            giaNhap = 0;
            giaBan = 0;

            if (txtTenMH.Text.Trim() == "")
            {
                ThongBao.CanhBao("Vui lòng nhập tên mặt hàng.", TieuDe);
                txtTenMH.Focus();
                return false;
            }
            if (cboLoaiHang.SelectedValue == null || cboNhaCungCap.SelectedValue == null)
            {
                ThongBao.CanhBao("Vui lòng chọn loại hàng và nhà cung cấp.", TieuDe);
                return false;
            }
            if (!Nhap.TryCNY(txtGiaNhapCNY.Text, out giaNhap))
            {
                ThongBao.CanhBao("Giá nhập (CNY) phải là số không âm, tối đa 2 chữ số thập phân (ví dụ 12.5 hoặc 12,50), không quá 1.000.000.", TieuDe);
                txtGiaNhapCNY.Focus();
                return false;
            }
            if (!Nhap.TryTienVND(txtGiaBan.Text, out giaBan))
            {
                ThongBao.CanhBao("Giá bán (VND) phải là số nguyên không âm, ví dụ 950000 hoặc 950.000.", TieuDe);
                txtGiaBan.Focus();
                return false;
            }
            return true;
        }

        private void dgvMatHang_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;   // bấm vào hàng tiêu đề thì bỏ qua

            DataGridViewRow r = dgvMatHang.Rows[e.RowIndex];
            txtMaMH.Text = r.Cells["MaMH"].Value.ToString();
            txtTenMH.Text = r.Cells["TenMH"].Value.ToString();
            cboLoaiHang.SelectedValue = r.Cells["MaLoai"].Value;
            cboNhaCungCap.SelectedValue = r.Cells["MaNCC"].Value;
            txtDonViTinh.Text = r.Cells["DonViTinh"].Value.ToString();
            // Đưa số vào ô nhập theo dạng cố định (dấu chấm thập phân, không dấu ngăn nghìn),
            // để máy dùng kiểu ngôn ngữ nào thì bấm dòng rồi bấm Sửa cũng không làm đổi giá.
            txtGiaNhapCNY.Text = Convert.ToDecimal(r.Cells["GiaNhapCNY"].Value).ToString(CultureInfo.InvariantCulture);
            txtGiaBan.Text = Convert.ToDecimal(r.Cells["GiaBan"].Value).ToString("0.##", CultureInfo.InvariantCulture);
            txtSoLuongTon.Text = r.Cells["SoLuongTon"].Value.ToString();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            decimal giaNhap, giaBan;
            if (!KiemTraNhap(out giaNhap, out giaBan)) return;

            // Lưu vào CSDL (tồn kho để mặc định 0, sẽ tăng khi lập phiếu nhập)
            string dvt = txtDonViTinh.Text.Trim() == "" ? "Cái" : txtDonViTinh.Text.Trim();
            string sql = @"INSERT INTO MatHang(TenMH, MaLoai, MaNCC, DonViTinh, GiaNhapCNY, GiaBan)
               VALUES (@ten, @loai, @ncc, @dvt, @gnhap, @gban)";
            try
            {
                DataProvider.Execute(sql,
                    new SqlParameter("@ten", txtTenMH.Text.Trim()),
                    new SqlParameter("@loai", cboLoaiHang.SelectedValue),
                    new SqlParameter("@ncc", cboNhaCungCap.SelectedValue),
                    new SqlParameter("@dvt", dvt),
                    new SqlParameter("@gnhap", giaNhap),
                    new SqlParameter("@gban", giaBan));
            }
            catch (Exception ex)
            {
                ThongBao.Loi("Lỗi: " + ex.Message, TieuDe);
                return;
            }
            ThongBao.ThongTin("Thêm mặt hàng thành công.", TieuDe);
            LamMoi();
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            LamMoi();
        }

        // Xử lý khi bấm nút Tìm kiếm
        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            LoadDuLieu(txtTimKiem.Text.Trim());
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            int ma;
            if (!int.TryParse(txtMaMH.Text, out ma))
            {
                ThongBao.CanhBao("Vui lòng chọn một mặt hàng trong danh sách để sửa.", TieuDe);
                return;
            }

            decimal giaNhap, giaBan;
            if (!KiemTraNhap(out giaNhap, out giaBan)) return;

            string dvt = txtDonViTinh.Text.Trim() == "" ? "Cái" : txtDonViTinh.Text.Trim();
            string sql = @"UPDATE MatHang
               SET TenMH = @ten, MaLoai = @loai, MaNCC = @ncc, DonViTinh = @dvt,
                   GiaNhapCNY = @gnhap, GiaBan = @gban, NgayCapNhat = GETDATE()
               WHERE MaMH = @ma";
            try
            {
                DataProvider.Execute(sql,
                    new SqlParameter("@ten", txtTenMH.Text.Trim()),
                    new SqlParameter("@loai", cboLoaiHang.SelectedValue),
                    new SqlParameter("@ncc", cboNhaCungCap.SelectedValue),
                    new SqlParameter("@dvt", dvt),
                    new SqlParameter("@gnhap", giaNhap),
                    new SqlParameter("@gban", giaBan),
                    new SqlParameter("@ma", ma));
            }
            catch (Exception ex)
            {
                ThongBao.Loi("Lỗi: " + ex.Message, TieuDe);
                return;
            }
            ThongBao.ThongTin("Cập nhật mặt hàng thành công.", TieuDe);
            LamMoi();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            int ma;
            if (!int.TryParse(txtMaMH.Text, out ma))
            {
                ThongBao.CanhBao("Vui lòng chọn một mặt hàng trong danh sách để xóa.", TieuDe);
                return;
            }

            if (!ThongBao.Hoi("Bạn có chắc muốn xóa mặt hàng \"" + txtTenMH.Text + "\"?",
                    "Xác nhận xóa", MessageBoxIcon.Warning))
                return;

            try
            {
                DataProvider.Execute("DELETE FROM MatHang WHERE MaMH = @ma",
                    new SqlParameter("@ma", ma));
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                ThongBao.CanhBao("Không thể xóa vì mặt hàng này đã có trong phiếu nhập hoặc phiếu xuất.", TieuDe);
                return;
            }
            catch (Exception ex)
            {
                ThongBao.Loi("Lỗi: " + ex.Message, TieuDe);
                return;
            }
            ThongBao.ThongTin("Đã xóa mặt hàng.", TieuDe);
            LamMoi();
        }
    }
}
