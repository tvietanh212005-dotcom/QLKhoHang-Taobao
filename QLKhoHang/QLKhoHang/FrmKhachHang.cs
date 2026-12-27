using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QLKhoHang
{
    public partial class FrmKhachHang : Form
    {
        private const string TieuDe = "Khách hàng";

        public FrmKhachHang()
        {
            InitializeComponent();
            LoadDuLieu();
        }

        private void LoadDuLieu(string tuKhoa = "")
        {
            string sql = "SELECT MaKH, TenKH, SDT, DiaChi, Email FROM KhachHang";
            if (tuKhoa == "")
            {
                sql += " ORDER BY MaKH";
                dgvKhachHang.DataSource = DataProvider.GetTable(sql);
            }
            else
            {
                sql += " WHERE TenKH LIKE @kw OR SDT LIKE @kw OR DiaChi LIKE @kw ORDER BY MaKH";
                dgvKhachHang.DataSource = DataProvider.GetTable(sql,
                    new SqlParameter("@kw", "%" + Nhap.LikeEscape(tuKhoa) + "%"));
            }
            dgvKhachHang.Columns["MaKH"].HeaderText = "Mã KH";
            dgvKhachHang.Columns["TenKH"].HeaderText = "Tên khách hàng";
            dgvKhachHang.Columns["SDT"].HeaderText = "Số điện thoại";
            dgvKhachHang.Columns["DiaChi"].HeaderText = "Địa chỉ";
            dgvKhachHang.Columns["Email"].HeaderText = "Email";
        }

        private void LamMoi()
        {
            txtMaKH.Clear();
            txtTenKH.Clear();
            txtSDT.Clear();
            txtDiaChi.Clear();
            txtEmail.Clear();
            txtTimKiem.Clear();
            LoadDuLieu();
            txtTenKH.Focus();
        }

        private bool KiemTraNhap()
        {
            if (txtTenKH.Text.Trim() == "")
            {
                ThongBao.CanhBao("Vui lòng nhập tên khách hàng.", TieuDe);
                txtTenKH.Focus();
                return false;
            }

            string sdt = txtSDT.Text.Trim();
            if (sdt != "")
            {
                // Chỉ nhận chữ số 0-9 (char.IsDigit còn nhận cả chữ số của chữ viết khác)
                if (!Regex.IsMatch(sdt, @"^[0-9]{9,11}$"))
                {
                    ThongBao.CanhBao("Số điện thoại chỉ gồm chữ số và có từ 9 đến 11 số.", TieuDe);
                    txtSDT.Focus();
                    return false;
                }
            }

            string email = txtEmail.Text.Trim();
            // Dạng tối thiểu: có phần trước @, có phần sau @ chứa dấu chấm, không có khoảng trắng
            if (email != "" && !Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                ThongBao.CanhBao("Email không hợp lệ (cần dạng ten@congty.com, không có khoảng trắng).", TieuDe);
                txtEmail.Focus();
                return false;
            }
            return true;
        }

        private object GiaTriHoacNull(string s)
        {
            s = s.Trim();
            if (s == "") return DBNull.Value;
            return s;
        }

        private void dgvKhachHang_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow r = dgvKhachHang.Rows[e.RowIndex];
            txtMaKH.Text = r.Cells["MaKH"].Value.ToString();
            txtTenKH.Text = r.Cells["TenKH"].Value.ToString();
            txtSDT.Text = r.Cells["SDT"].Value.ToString();
            txtDiaChi.Text = r.Cells["DiaChi"].Value.ToString();
            txtEmail.Text = r.Cells["Email"].Value.ToString();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (!KiemTraNhap()) return;

            string sql = @"INSERT INTO KhachHang(TenKH, SDT, DiaChi, Email)
                           VALUES (@ten, @sdt, @dc, @email)";
            try
            {
                DataProvider.Execute(sql,
                    new SqlParameter("@ten", txtTenKH.Text.Trim()),
                    new SqlParameter("@sdt", GiaTriHoacNull(txtSDT.Text)),
                    new SqlParameter("@dc", GiaTriHoacNull(txtDiaChi.Text)),
                    new SqlParameter("@email", GiaTriHoacNull(txtEmail.Text)));
            }
            catch (Exception ex)
            {
                ThongBao.Loi("Lỗi: " + ex.Message, TieuDe);
                return;
            }
            ThongBao.ThongTin("Thêm khách hàng thành công.", TieuDe);
            LamMoi();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            int ma;
            if (!int.TryParse(txtMaKH.Text, out ma))
            {
                ThongBao.CanhBao("Vui lòng chọn một khách hàng trong danh sách để sửa.", TieuDe);
                return;
            }
            if (!KiemTraNhap()) return;

            string sql = @"UPDATE KhachHang
                           SET TenKH = @ten, SDT = @sdt, DiaChi = @dc, Email = @email
                           WHERE MaKH = @ma";
            try
            {
                DataProvider.Execute(sql,
                    new SqlParameter("@ten", txtTenKH.Text.Trim()),
                    new SqlParameter("@sdt", GiaTriHoacNull(txtSDT.Text)),
                    new SqlParameter("@dc", GiaTriHoacNull(txtDiaChi.Text)),
                    new SqlParameter("@email", GiaTriHoacNull(txtEmail.Text)),
                    new SqlParameter("@ma", ma));
            }
            catch (Exception ex)
            {
                ThongBao.Loi("Lỗi: " + ex.Message, TieuDe);
                return;
            }
            ThongBao.ThongTin("Cập nhật khách hàng thành công.", TieuDe);
            LamMoi();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            int ma;
            if (!int.TryParse(txtMaKH.Text, out ma))
            {
                ThongBao.CanhBao("Vui lòng chọn một khách hàng trong danh sách để xóa.", TieuDe);
                return;
            }

            if (!ThongBao.Hoi("Bạn có chắc muốn xóa khách hàng \"" + txtTenKH.Text + "\"?",
                    "Xác nhận xóa", MessageBoxIcon.Warning))
                return;

            try
            {
                DataProvider.Execute("DELETE FROM KhachHang WHERE MaKH = @ma",
                    new SqlParameter("@ma", ma));
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                ThongBao.CanhBao("Không thể xóa vì khách hàng này đã có phiếu xuất.", TieuDe);
                return;
            }
            catch (Exception ex)
            {
                ThongBao.Loi("Lỗi: " + ex.Message, TieuDe);
                return;
            }
            ThongBao.ThongTin("Đã xóa khách hàng.", TieuDe);
            LamMoi();
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            LamMoi();
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            LoadDuLieu(txtTimKiem.Text.Trim());
        }
    }
}
