using System;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace QLKhoHang
{
    // Hộp thoại thông báo dùng chung cho cả chương trình:
    // luôn có tiêu đề và biểu tượng đúng loại (thông tin / cảnh báo / lỗi / câu hỏi).
    public static class ThongBao
    {
        public static void ThongTin(string noiDung, string tieuDe)
        {
            MessageBox.Show(noiDung, tieuDe, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // Dùng cho dữ liệu nhập chưa hợp lệ, thiếu thông tin, thao tác bị từ chối
        public static void CanhBao(string noiDung, string tieuDe)
        {
            MessageBox.Show(noiDung, tieuDe, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        // Dùng cho lỗi hệ thống / lỗi CSDL
        public static void Loi(string noiDung, string tieuDe)
        {
            MessageBox.Show(noiDung, tieuDe, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        // Câu hỏi Có/Không. Nút mặc định là "Không", để lỡ bấm Enter cũng không làm mất dữ liệu.
        public static bool Hoi(string noiDung, string tieuDe, MessageBoxIcon bieuTuong)
        {
            return MessageBox.Show(noiDung, tieuDe, MessageBoxButtons.YesNo, bieuTuong,
                       MessageBoxDefaultButton.Button2) == DialogResult.Yes;
        }
    }

    // Đọc số mà người dùng gõ vào ô nhập.
    // Không phụ thuộc cài đặt ngôn ngữ của Windows: máy dùng kiểu Mỹ hay kiểu Việt
    // thì cùng một chuỗi vẫn cho cùng một kết quả.
    public static class Nhap
    {
        // Giới hạn hợp lý, để bắt lỗi gõ nhầm và không làm tràn cột trong CSDL
        public const decimal TienVNDToiDa = 1000000000000m;   // 1.000 tỷ
        public const decimal CNYToiDa = 1000000m;             // 1 triệu tệ cho một đơn vị hàng
        public const decimal TyGiaToiThieu = 1000m;           // VND cho 1 CNY
        public const decimal TyGiaToiDa = 10000m;
        public const int SoLuongToiDa = 1000000;              // 1 triệu đơn vị hàng trên một dòng phiếu

        // ---------------------------------------------------------------
        // Số lượng trên một dòng phiếu: số nguyên từ 1 đến 1.000.000.
        // Chấp nhận:  1   25   1000000
        // Từ chối:    0   -2   1.5   1,000   abc   (chuỗi rỗng)   và số lớn hơn 1.000.000
        // ---------------------------------------------------------------
        public static bool TrySoLuong(string s, out int ketQua)
        {
            ketQua = 0;
            if (s == null) return false;
            s = s.Trim();
            if (!Regex.IsMatch(s, @"^[0-9]+$")) return false;

            int v;
            if (!int.TryParse(s, NumberStyles.None, CultureInfo.InvariantCulture, out v)) return false;
            if (v < 1 || v > SoLuongToiDa) return false;

            ketQua = v;
            return true;
        }

        // ---------------------------------------------------------------
        // Chuẩn bị từ khóa cho toán tử LIKE của SQL Server.
        // Ba ký tự % _ [ có nghĩa đặc biệt trong LIKE; bọc chúng trong [ ] để được tìm như chữ thường.
        // Ví dụ: người dùng gõ "100%" thì chỉ tìm đúng chuỗi "100%", không khớp mọi tên bắt đầu bằng "100".
        // Thứ tự quan trọng: phải xử lý "[" trước.
        // ---------------------------------------------------------------
        public static string LikeEscape(string s)
        {
            if (string.IsNullOrEmpty(s)) return "";
            return s.Replace("[", "[[]").Replace("%", "[%]").Replace("_", "[_]");
        }

        // ---------------------------------------------------------------
        // Số tiền VND: luôn là số nguyên không âm.
        // Chấp nhận:  950000   950.000   1.250.000   1,250,000
        // Từ chối:    950.5    9,5    1.25    -1000    abc    (chuỗi rỗng)
        // Dấu chấm/phẩy chỉ được hiểu là dấu ngăn cách hàng nghìn khi sau nó có đúng 3 chữ số.
        // ---------------------------------------------------------------
        public static bool TryTienVND(string s, out decimal ketQua)
        {
            ketQua = 0;
            if (s == null) return false;
            s = s.Trim();

            bool soTran = Regex.IsMatch(s, @"^\d+$");
            bool coNgan = Regex.IsMatch(s, @"^\d{1,3}([.,]\d{3})+$");
            if (!soTran && !coNgan) return false;

            string sach = s.Replace(".", "").Replace(",", "");
            decimal v;
            if (!decimal.TryParse(sach, NumberStyles.None, CultureInfo.InvariantCulture, out v)) return false;

            if (v > TienVNDToiDa) return false;

            ketQua = v;
            return true;
        }

        // ---------------------------------------------------------------
        // Số tiền CNY (đơn giá, giá nhập): không âm, tối đa 2 chữ số thập phân.
        // Chấp nhận:  12   12.5   12,5   12.50   1250.5   1,250.50   1.250,50
        // Từ chối:    6.555  1,250  (ba chữ số sau dấu: không biết là thập phân hay hàng nghìn)
        //             12.345   .5   -5   abc   1.2.3   (chuỗi rỗng)   và số lớn hơn 1.000.000
        // ---------------------------------------------------------------
        public static bool TryCNY(string s, out decimal ketQua)
        {
            ketQua = 0;
            decimal v;
            if (!DocSoThapPhan(s, false, out v)) return false;
            if (v > CNYToiDa) return false;
            ketQua = v;
            return true;
        }

        // ---------------------------------------------------------------
        // Tỷ giá (VND cho 1 CNY): số dương trong khoảng 1.000 đến 10.000.
        // Chấp nhận:  3600   3.650   3,650   3650.5   3.650,50   3,650.50
        // Từ chối:    3.6   3,65   36.500   abc   (chuỗi rỗng)   và số ngoài khoảng trên
        // Ở đây "3.650" được hiểu là ba nghìn sáu trăm năm mươi (không phải 3,65),
        // vì tỷ giá thật luôn ở hàng nghìn.
        // ---------------------------------------------------------------
        public static bool TryTyGia(string s, out decimal ketQua)
        {
            ketQua = 0;
            decimal v;
            if (!DocSoThapPhan(s, true, out v)) return false;
            if (v < TyGiaToiThieu || v > TyGiaToiDa) return false;
            ketQua = v;
            return true;
        }

        // Đưa chuỗi về dạng chuẩn (chỉ chữ số và tối đa một dấu '.') rồi đọc bằng Invariant.
        // nganKhongThapPhan = true: cho phép dạng chỉ có dấu ngăn hàng nghìn, như 3.650 hoặc 1,250,000.
        // Dùng [0-9] thay cho \d để chỉ nhận chữ số thường (không nhận chữ số full-width hay Ả Rập).
        private static bool DocSoThapPhan(string s, bool nganKhongThapPhan, out decimal v)
        {
            v = 0;
            if (s == null) return false;
            s = s.Trim();

            string chuan;
            if (Regex.IsMatch(s, @"^[0-9]+$"))
                chuan = s;                                                        // 3600
            else if (Regex.IsMatch(s, @"^[0-9]+[.,][0-9]{1,2}$"))
                chuan = s.Replace(',', '.');                                      // 12.5   12,50
            else if (Regex.IsMatch(s, @"^[0-9]{1,3}(,[0-9]{3})+\.[0-9]{1,2}$"))
                chuan = s.Replace(",", "");                                       // 1,250.50
            else if (Regex.IsMatch(s, @"^[0-9]{1,3}(\.[0-9]{3})+,[0-9]{1,2}$"))
                chuan = s.Replace(".", "").Replace(',', '.');                     // 1.250,50
            else if (nganKhongThapPhan && Regex.IsMatch(s, @"^[0-9]{1,3}([.,][0-9]{3})+$"))
                chuan = s.Replace(".", "").Replace(",", "");                      // 3.650   3,650
            else
                return false;

            return decimal.TryParse(chuan, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out v);
        }
    }
}
