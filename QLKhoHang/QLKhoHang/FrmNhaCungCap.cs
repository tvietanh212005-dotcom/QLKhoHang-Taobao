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
    public partial class FrmNhaCungCap : Form
    {
        private const string TieuDe = "Nhà cung cấp";

        public FrmNhaCungCap()
        {
            InitializeComponent();
            cboNenTang.Items.Add("Taobao");
            cboNenTang.Items.Add("Tmall");
            cboNenTang.SelectedIndex = 0;
            LoadDuLieu();
        }

        private void LoadDuLieu()
        {
            dgvNhaCungCap.DataSource = DataProvider.GetTable(
                "SELECT MaNCC, TenShop, NenTang, LienKet, GhiChu FROM NhaCungCap ORDER BY MaNCC");
            dgvNhaCungCap.Columns["MaNCC"].HeaderText = "Mã NCC";
            dgvNhaCungCap.Columns["TenShop"].HeaderText = "Tên shop";
            dgvNhaCungCap.Columns["NenTang"].HeaderText = "Nền tảng";
            dgvNhaCungCap.Columns["LienKet"].HeaderText = "Liên kết";
            dgvNhaCungCap.Columns["GhiChu"].HeaderText = "Ghi chú";
        }

        private void LamMoi()
        {
            txtMaNCC.Clear();
            txtTenShop.Clear();
            txtLienKet.Clear();
            txtGhiChu.Clear();
            cboNenTang.SelectedIndex = 0;
            LoadDuLieu();
            txtTenShop.Focus();
        }

        private bool KiemTraNhap()
        {
            if (txtTenShop.Text.Trim() == "")
            {
                ThongBao.CanhBao("Vui lòng nhập tên shop.", TieuDe);
                txtTenShop.Focus();
                return false;
            }
            if (cboNenTang.SelectedItem == null)
            {
                ThongBao.CanhBao("Vui lòng chọn nền tảng (Taobao hoặc Tmall).", TieuDe);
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

        private void dgvNhaCungCap_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow r = dgvNhaCungCap.Rows[e.RowIndex];
            txtMaNCC.Text = r.Cells["MaNCC"].Value.ToString();
            txtTenShop.Text = r.Cells["TenShop"].Value.ToString();
            cboNenTang.SelectedItem = r.Cells["NenTang"].Value.ToString();
            txtLienKet.Text = r.Cells["LienKet"].Value.ToString();
            txtGhiChu.Text = r.Cells["GhiChu"].Value.ToString();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (!KiemTraNhap()) return;

            string sql = @"INSERT INTO NhaCungCap(TenShop, NenTang, LienKet, GhiChu)
                           VALUES (@ten, @nen, @lk, @gc)";
            try
            {
                DataProvider.Execute(sql,
                    new SqlParameter("@ten", txtTenShop.Text.Trim()),
                    new SqlParameter("@nen", cboNenTang.SelectedItem.ToString()),
                    new SqlParameter("@lk", GiaTriHoacNull(txtLienKet.Text)),
                    new SqlParameter("@gc", GiaTriHoacNull(txtGhiChu.Text)));
            }
            catch (Exception ex)
            {
                ThongBao.Loi("Lỗi: " + ex.Message, TieuDe);
                return;
            }
            ThongBao.ThongTin("Thêm nhà cung cấp thành công.", TieuDe);
            LamMoi();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            int ma;
            if (!int.TryParse(txtMaNCC.Text, out ma))
            {
                ThongBao.CanhBao("Vui lòng chọn một nhà cung cấp trong danh sách để sửa.", TieuDe);
                return;
            }
            if (!KiemTraNhap()) return;

            string sql = @"UPDATE NhaCungCap
                           SET TenShop = @ten, NenTang = @nen, LienKet = @lk, GhiChu = @gc
                           WHERE MaNCC = @ma";
            try
            {
                DataProvider.Execute(sql,
                    new SqlParameter("@ten", txtTenShop.Text.Trim()),
                    new SqlParameter("@nen", cboNenTang.SelectedItem.ToString()),
                    new SqlParameter("@lk", GiaTriHoacNull(txtLienKet.Text)),
                    new SqlParameter("@gc", GiaTriHoacNull(txtGhiChu.Text)),
                    new SqlParameter("@ma", ma));
            }
            catch (Exception ex)
            {
                ThongBao.Loi("Lỗi: " + ex.Message, TieuDe);
                return;
            }
            ThongBao.ThongTin("Cập nhật nhà cung cấp thành công.", TieuDe);
            LamMoi();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            int ma;
            if (!int.TryParse(txtMaNCC.Text, out ma))
            {
                ThongBao.CanhBao("Vui lòng chọn một nhà cung cấp trong danh sách để xóa.", TieuDe);
                return;
            }

            if (!ThongBao.Hoi("Bạn có chắc muốn xóa nhà cung cấp \"" + txtTenShop.Text + "\"?",
                    "Xác nhận xóa", MessageBoxIcon.Warning))
                return;

            try
            {
                DataProvider.Execute("DELETE FROM NhaCungCap WHERE MaNCC = @ma",
                    new SqlParameter("@ma", ma));
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                ThongBao.CanhBao("Không thể xóa vì nhà cung cấp này đã có mặt hàng hoặc phiếu nhập.", TieuDe);
                return;
            }
            catch (Exception ex)
            {
                ThongBao.Loi("Lỗi: " + ex.Message, TieuDe);
                return;
            }
            ThongBao.ThongTin("Đã xóa nhà cung cấp.", TieuDe);
            LamMoi();
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            LamMoi();
        }
    }
}
