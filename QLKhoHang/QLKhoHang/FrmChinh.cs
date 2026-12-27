using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QLKhoHang
{
    public partial class FrmChinh : Form
    {
        public FrmChinh()
        {
            InitializeComponent();
            Text = "Quản lý kho hàng nhập từ Taobao / Tmall";
            WindowState = FormWindowState.Maximized;
            TaoMenu();
            Theme.Ap(this);
            TaoTieuDe();

            // Lưới an toàn: lỗi bất ngờ trong một sự kiện giao diện thì báo bằng hộp thoại, chương trình không bị sập
            Application.ThreadException += (s, e) =>
                ThongBao.Loi("Đã xảy ra lỗi không mong muốn:\n" + e.Exception.Message, "Lỗi chương trình");
        }

        private void TaoMenu()
        {
            MenuStrip menu = new MenuStrip();

            ToolStripMenuItem mnuDanhMuc = new ToolStripMenuItem("Danh mục");
            mnuDanhMuc.DropDownItems.Add("Loại hàng", null, (s, e) => Mo(() => new FrmLoaiHang(), "Loại hàng"));
            mnuDanhMuc.DropDownItems.Add("Nhà cung cấp", null, (s, e) => Mo(() => new FrmNhaCungCap(), "Nhà cung cấp"));
            mnuDanhMuc.DropDownItems.Add("Mặt hàng", null, (s, e) => Mo(() => new FrmMatHang(), "Mặt hàng"));
            mnuDanhMuc.DropDownItems.Add("Khách hàng", null, (s, e) => Mo(() => new FrmKhachHang(), "Khách hàng"));

            ToolStripMenuItem mnuNghiepVu = new ToolStripMenuItem("Nghiệp vụ");
            mnuNghiepVu.DropDownItems.Add("Lập phiếu nhập", null, (s, e) => Mo(() => new FrmPhieuNhap(), "Lập phiếu nhập"));
            mnuNghiepVu.DropDownItems.Add("Lập phiếu xuất", null, (s, e) => Mo(() => new FrmPhieuXuat(), "Lập phiếu xuất"));
            mnuNghiepVu.DropDownItems.Add("Xem / xóa phiếu đã lưu", null, (s, e) => Mo(() => new FrmXemPhieu(), "Xem / xóa phiếu đã lưu"));

            ToolStripMenuItem mnuBaoCao = new ToolStripMenuItem("Tìm kiếm và thống kê");
            mnuBaoCao.DropDownItems.Add("Tìm kiếm mặt hàng", null, (s, e) => Mo(() => new FrmTimKiem(), "Tìm kiếm mặt hàng"));
            mnuBaoCao.DropDownItems.Add("Thống kê doanh thu", null, (s, e) => Mo(() => new FrmThongKe(), "Thống kê doanh thu"));

            ToolStripMenuItem mnuHeThong = new ToolStripMenuItem("Hệ thống");
            mnuHeThong.DropDownItems.Add("Kiểm tra kết nối CSDL", null, KiemTraKetNoi);
            mnuHeThong.DropDownItems.Add("Thoát", null, (s, e) => Close());

            menu.Items.Add(mnuDanhMuc);
            menu.Items.Add(mnuNghiepVu);
            menu.Items.Add(mnuBaoCao);
            menu.Items.Add(mnuHeThong);

            menu.Dock = DockStyle.Top;
            MainMenuStrip = menu;
            Controls.Add(menu);
        }

        private void TaoTieuDe()
        {
            Label lbl = new Label();
            lbl.Text = "PHẦN MỀM QUẢN LÝ KHO HÀNG" + Environment.NewLine + "NHẬP TỪ TAOBAO / TMALL";
            lbl.Dock = DockStyle.Fill;
            lbl.TextAlign = ContentAlignment.MiddleCenter;
            lbl.Font = new Font("Segoe UI", 28F, FontStyle.Bold);
            lbl.ForeColor = Theme.MauChinh;
            Controls.Add(lbl);
        }

        // Nhận "cách tạo form" thay vì form đã tạo sẵn: hầu hết form nạp dữ liệu từ CSDL ngay trong hàm khởi tạo,
        // nên nếu SQL Server đang tắt thì lỗi xảy ra lúc tạo form. Bắt ở đây để báo lỗi dễ hiểu thay vì sập chương trình.
        private void Mo(Func<Form> tao, string tenChucNang)
        {
            Form f;
            try
            {
                f = tao();
            }
            catch (Exception ex)
            {
                ThongBao.Loi("Không mở được \"" + tenChucNang + "\".\n"
                    + "Hãy kiểm tra SQL Server đã chạy chưa (menu Hệ thống → Kiểm tra kết nối CSDL).\n\n"
                    + "Chi tiết: " + ex.Message, "Lỗi");
                return;
            }

            using (f)
            {
                Theme.Ap(f, true);
                f.WindowState = FormWindowState.Maximized;
                f.Opacity = 0;                       // ẩn đến khi căn xong, tránh nhấp nháy
                f.Shown += delegate
                {
                    try { BoCuc.Xep(f); }
                    finally { f.Opacity = 1; }
                };
                f.ShowDialog();
            }
        }

        private void KiemTraKetNoi(object sender, EventArgs e)
        {
            const string tieuDe = "Kiểm tra kết nối CSDL";

            string loi;
            if (!DataProvider.TestConnection(out loi))
            {
                ThongBao.Loi("Không kết nối được CSDL:\n" + loi + "\n\n"
                    + "Hãy kiểm tra: dịch vụ SQL Server (SQLEXPRESS) đang chạy; "
                    + "đã tạo CSDL QLKhoHangTaobao bằng kịch bản QLKhoHangTaoBao.sql.", tieuDe);
                return;
            }

            try
            {
                bool dayDu;
                string mota = DataProvider.MoTaKetNoi(out dayDu);
                if (dayDu)
                    ThongBao.ThongTin("Kết nối CSDL thành công.\n\n" + mota, tieuDe);
                else
                    ThongBao.CanhBao("Kết nối được SQL Server nhưng CSDL chưa đủ bảng hoặc trigger.\n"
                        + "Nên chạy lại kịch bản QLKhoHangTaoBao.sql (lưu ý: kịch bản này xóa và tạo lại CSDL).\n\n" + mota, tieuDe);
            }
            catch (Exception ex)
            {
                ThongBao.Loi("Kết nối được nhưng không đọc được thông tin CSDL:\n" + ex.Message, tieuDe);
            }
        }
    }
}
