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
    public partial class FrmTimKiem : Form
    {
        private const string TieuDe = "Tìm kiếm mặt hàng";

        public FrmTimKiem()
        {
            InitializeComponent();

            // Nhãn ngưỡng tồn kho phải khớp với điều kiện "tồn kho <= ngưỡng"
            DoiChuNhan(this, "Tồn kho tối đa", "Tồn kho tối đa");

            NapComboBox();
            txtNguong.Text = "30";
            txtNguong.Enabled = false;

            // Nối sự kiện trực tiếp trong code, KHÔNG bấm đúp trong giao diện
            btnTimKiem.Click += btnTimKiem_Click;
            btnXoaLoc.Click += btnXoaLoc_Click;
            chkTonThap.CheckedChanged += chkTonThap_CheckedChanged;

            TimKiem();
        }

        // Đổi chữ của nhãn/ô tích đặt trong giao diện thiết kế (tìm theo nội dung chữ, không phân biệt hoa thường)
        private static void DoiChuNhan(Control goc, string cu, string moi)
        {
            foreach (Control c in goc.Controls)
            {
                string chu = c.Text.Normalize(NormalizationForm.FormC);
                int vt = chu.IndexOf(cu, StringComparison.OrdinalIgnoreCase);
                if (vt >= 0 && (c is Label || c is CheckBox || c is GroupBox))
                    c.Text = chu.Substring(0, vt) + moi + chu.Substring(vt + cu.Length);
                DoiChuNhan(c, cu, moi);
            }
        }

        private void NapComboBox()
        {
            cboLoai.DropDownStyle = ComboBoxStyle.DropDownList;
            cboNCC.DropDownStyle = ComboBoxStyle.DropDownList;

            DataTable dtLoai = DataProvider.GetTable(
                "SELECT MaLoai, TenLoai FROM LoaiHang ORDER BY TenLoai");
            DataRow r1 = dtLoai.NewRow();
            r1["MaLoai"] = 0;
            r1["TenLoai"] = "(Tất cả)";
            dtLoai.Rows.InsertAt(r1, 0);
            cboLoai.DataSource = dtLoai;
            cboLoai.DisplayMember = "TenLoai";
            cboLoai.ValueMember = "MaLoai";

            DataTable dtNCC = DataProvider.GetTable(
                "SELECT MaNCC, TenShop FROM NhaCungCap ORDER BY TenShop");
            DataRow r2 = dtNCC.NewRow();
            r2["MaNCC"] = 0;
            r2["TenShop"] = "(Tất cả)";
            dtNCC.Rows.InsertAt(r2, 0);
            cboNCC.DataSource = dtNCC;
            cboNCC.DisplayMember = "TenShop";
            cboNCC.ValueMember = "MaNCC";

            cboLoai.SelectedIndex = 0;
            cboNCC.SelectedIndex = 0;
        }

        private void chkTonThap_CheckedChanged(object sender, EventArgs e)
        {
            txtNguong.Enabled = chkTonThap.Checked;
        }

        private void btnXoaLoc_Click(object sender, EventArgs e)
        {
            txtTen.Clear();
            txtGiaTu.Clear();
            txtGiaDen.Clear();
            chkTonThap.Checked = false;
            txtNguong.Text = "30";
            cboLoai.SelectedIndex = 0;
            cboNCC.SelectedIndex = 0;
            TimKiem();
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            TimKiem();
        }

        private void TimKiem()
        {
            string sql = @"SELECT mh.MaMH, mh.TenMH, lh.TenLoai, ncc.TenShop,
                                  mh.DonViTinh, mh.GiaNhapCNY, mh.GiaBan, mh.SoLuongTon
                           FROM MatHang mh
                           JOIN LoaiHang lh ON mh.MaLoai = lh.MaLoai
                           JOIN NhaCungCap ncc ON mh.MaNCC = ncc.MaNCC
                           WHERE 1 = 1";
            List<SqlParameter> ps = new List<SqlParameter>();

            // Tên mặt hàng (chứa từ khóa)
            string ten = txtTen.Text.Trim();
            if (ten != "")
            {
                sql += " AND mh.TenMH LIKE @ten";
                ps.Add(new SqlParameter("@ten", "%" + Nhap.LikeEscape(ten) + "%"));   // % _ [ gõ vào được tìm như chữ thường
            }

            // Loại hàng
            DataRowView vLoai = cboLoai.SelectedItem as DataRowView;
            if (vLoai != null && Convert.ToInt32(vLoai["MaLoai"]) > 0)
            {
                sql += " AND mh.MaLoai = @loai";
                ps.Add(new SqlParameter("@loai", Convert.ToInt32(vLoai["MaLoai"])));
            }

            // Nhà cung cấp
            DataRowView vNCC = cboNCC.SelectedItem as DataRowView;
            if (vNCC != null && Convert.ToInt32(vNCC["MaNCC"]) > 0)
            {
                sql += " AND mh.MaNCC = @ncc";
                ps.Add(new SqlParameter("@ncc", Convert.ToInt32(vNCC["MaNCC"])));
            }

            // Khoảng giá bán
            decimal giaTu = 0, giaDen = 0;
            bool coTu = txtGiaTu.Text.Trim() != "";
            bool coDen = txtGiaDen.Text.Trim() != "";
            if (coTu && !Nhap.TryTienVND(txtGiaTu.Text, out giaTu))
            {
                ThongBao.CanhBao("Giá bán từ phải là số nguyên không âm, ví dụ 950000 hoặc 950.000.", TieuDe);
                txtGiaTu.Focus();
                return;
            }
            if (coDen && !Nhap.TryTienVND(txtGiaDen.Text, out giaDen))
            {
                ThongBao.CanhBao("Giá bán đến phải là số nguyên không âm, ví dụ 950000 hoặc 950.000.", TieuDe);
                txtGiaDen.Focus();
                return;
            }
            if (coTu && coDen && giaTu > giaDen)
            {
                ThongBao.CanhBao("Giá bán từ không được lớn hơn giá bán đến.", TieuDe);
                txtGiaTu.Focus();
                return;
            }
            if (coTu)
            {
                sql += " AND mh.GiaBan >= @gtu";
                ps.Add(new SqlParameter("@gtu", giaTu));
            }
            if (coDen)
            {
                sql += " AND mh.GiaBan <= @gden";
                ps.Add(new SqlParameter("@gden", giaDen));
            }

            // Tồn kho thấp
            if (chkTonThap.Checked)
            {
                int nguong;
                if (!int.TryParse(txtNguong.Text, out nguong) || nguong < 0)
                {
                    ThongBao.CanhBao("Ngưỡng tồn kho phải là số nguyên không âm.", TieuDe);
                    txtNguong.Focus();
                    return;
                }
                sql += " AND mh.SoLuongTon <= @ton";
                ps.Add(new SqlParameter("@ton", nguong));
            }

            sql += " ORDER BY mh.MaMH";

            try
            {
                DataTable dt = DataProvider.GetTable(sql, ps.ToArray());
                dgvKetQua.DataSource = dt;

                dgvKetQua.Columns["MaMH"].HeaderText = "Mã MH";
                dgvKetQua.Columns["TenMH"].HeaderText = "Tên mặt hàng";
                dgvKetQua.Columns["TenLoai"].HeaderText = "Loại hàng";
                dgvKetQua.Columns["TenShop"].HeaderText = "Nhà cung cấp";
                dgvKetQua.Columns["DonViTinh"].HeaderText = "ĐVT";
                dgvKetQua.Columns["GiaNhapCNY"].HeaderText = "Giá nhập (CNY)";
                dgvKetQua.Columns["GiaBan"].HeaderText = "Giá bán (VND)";
                dgvKetQua.Columns["SoLuongTon"].HeaderText = "Tồn kho";
                dgvKetQua.Columns["GiaBan"].DefaultCellStyle.Format = "N0";

                lblKetQua.Text = "Tìm thấy: " + dt.Rows.Count + " mặt hàng";
            }
            catch (Exception ex)
            {
                ThongBao.Loi("Lỗi khi tìm kiếm:\n" + ex.Message, TieuDe);
            }
        }
    }
}