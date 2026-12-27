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
    public partial class FrmLoaiHang : Form
    {
        private const string TieuDe = "Loại hàng";

        public FrmLoaiHang()
        {
            InitializeComponent();
            LoadDuLieu();
        }

        private void LoadDuLieu()
        {
            dgvLoaiHang.DataSource = DataProvider.GetTable(
                "SELECT MaLoai, TenLoai FROM LoaiHang ORDER BY MaLoai");
            dgvLoaiHang.Columns["MaLoai"].HeaderText = "Mã loại";
            dgvLoaiHang.Columns["TenLoai"].HeaderText = "Tên loại hàng";
        }

        private void LamMoi()
        {
            txtMaLoai.Clear();
            txtTenLoai.Clear();
            LoadDuLieu();
            txtTenLoai.Focus();
        }

        private void dgvLoaiHang_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow r = dgvLoaiHang.Rows[e.RowIndex];
            txtMaLoai.Text = r.Cells["MaLoai"].Value.ToString();
            txtTenLoai.Text = r.Cells["TenLoai"].Value.ToString();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (txtTenLoai.Text.Trim() == "")
            {
                ThongBao.CanhBao("Vui lòng nhập tên loại hàng.", TieuDe);
                txtTenLoai.Focus();
                return;
            }
            try
            {
                DataProvider.Execute("INSERT INTO LoaiHang(TenLoai) VALUES (@ten)",
                    new SqlParameter("@ten", txtTenLoai.Text.Trim()));
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                ThongBao.CanhBao("Tên loại hàng này đã tồn tại.", TieuDe);
                return;
            }
            catch (Exception ex)
            {
                ThongBao.Loi("Lỗi: " + ex.Message, TieuDe);
                return;
            }
            ThongBao.ThongTin("Thêm loại hàng thành công.", TieuDe);
            LamMoi();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            int ma;
            if (!int.TryParse(txtMaLoai.Text, out ma))
            {
                ThongBao.CanhBao("Vui lòng chọn một loại hàng trong danh sách để sửa.", TieuDe);
                return;
            }
            if (txtTenLoai.Text.Trim() == "")
            {
                ThongBao.CanhBao("Vui lòng nhập tên loại hàng.", TieuDe);
                txtTenLoai.Focus();
                return;
            }
            try
            {
                DataProvider.Execute("UPDATE LoaiHang SET TenLoai = @ten WHERE MaLoai = @ma",
                    new SqlParameter("@ten", txtTenLoai.Text.Trim()),
                    new SqlParameter("@ma", ma));
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                ThongBao.CanhBao("Tên loại hàng này đã tồn tại.", TieuDe);
                return;
            }
            catch (Exception ex)
            {
                ThongBao.Loi("Lỗi: " + ex.Message, TieuDe);
                return;
            }
            ThongBao.ThongTin("Cập nhật loại hàng thành công.", TieuDe);
            LamMoi();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            int ma;
            if (!int.TryParse(txtMaLoai.Text, out ma))
            {
                ThongBao.CanhBao("Vui lòng chọn một loại hàng trong danh sách để xóa.", TieuDe);
                return;
            }

            if (!ThongBao.Hoi("Bạn có chắc muốn xóa loại hàng \"" + txtTenLoai.Text + "\"?",
                    "Xác nhận xóa", MessageBoxIcon.Warning))
                return;

            try
            {
                DataProvider.Execute("DELETE FROM LoaiHang WHERE MaLoai = @ma",
                    new SqlParameter("@ma", ma));
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                ThongBao.CanhBao("Không thể xóa vì đã có mặt hàng thuộc loại này.", TieuDe);
                return;
            }
            catch (Exception ex)
            {
                ThongBao.Loi("Lỗi: " + ex.Message, TieuDe);
                return;
            }
            ThongBao.ThongTin("Đã xóa loại hàng.", TieuDe);
            LamMoi();
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            LamMoi();
        }
    }
}
