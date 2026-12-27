using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;

namespace QLKhoHang
{
    public static class DataProvider
    {
        private static readonly string connStr =
                        @"Server=.\SQLEXPRESS;Database=QLKhoHangTaobao;Trusted_Connection=True;";

        public static DataTable GetTable(string sql, params SqlParameter[] ps)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                if (ps.Length > 0) cmd.Parameters.AddRange(ps);
                DataTable dt = new DataTable();
                new SqlDataAdapter(cmd).Fill(dt);
                return dt;
            }
        }

        public static int Execute(string sql, params SqlParameter[] ps)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                if (ps.Length > 0) cmd.Parameters.AddRange(ps);
                conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        public static object Scalar(string sql, params SqlParameter[] ps)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                if (ps.Length > 0) cmd.Parameters.AddRange(ps);
                conn.Open();
                return cmd.ExecuteScalar();
            }
        }

        public static bool TestConnection(out string loi)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();
                    loi = "";
                    return true;
                }
            }
            catch (Exception ex)   // không chỉ SqlException: chuỗi kết nối sai cũng ném lỗi loại khác
            {
                loi = ex.Message;
                return false;
            }
        }

        // Mô tả CSDL đang nối tới cho màn hình "Kiểm tra kết nối":
        // máy chủ, tên CSDL, phiên bản SQL Server, số dòng của 8 bảng và số trigger tồn kho.
        // Chỉ gọi sau khi TestConnection đã thành công.
        // dayDu = false nếu có bảng đọc không được hoặc thiếu trigger (nối nhầm CSDL, chưa chạy kịch bản .sql).
        public static string MoTaKetNoi(out bool dayDu)
        {
            dayDu = true;
            StringBuilder sb = new StringBuilder();
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                sb.AppendLine("Máy chủ: " + conn.DataSource);
                sb.AppendLine("CSDL: " + conn.Database);

                string banSQL = "";
                try
                {
                    using (SqlCommand cmd = new SqlCommand(
                        "SELECT CAST(SERVERPROPERTY('Edition') AS NVARCHAR(100))", conn))
                    {
                        object o = cmd.ExecuteScalar();
                        if (o != null && o != DBNull.Value) banSQL = " - " + o;
                    }
                }
                catch (SqlException) { }   // chỉ là thông tin phụ, không có cũng không sao
                sb.AppendLine("SQL Server: " + conn.ServerVersion + banSQL);
                sb.AppendLine();
                sb.AppendLine("Số dòng trong từng bảng:");

                string[] bang = { "LoaiHang", "NhaCungCap", "MatHang", "KhachHang",
                                  "PhieuNhap", "ChiTietPhieuNhap", "PhieuXuat", "ChiTietPhieuXuat" };
                foreach (string ten in bang)   // tên bảng lấy từ mảng cố định ở trên, không nhận từ người dùng
                {
                    try
                    {
                        using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM " + ten, conn))
                            sb.AppendLine("   " + ten + ": " + Convert.ToInt32(cmd.ExecuteScalar()));
                    }
                    catch (SqlException)
                    {
                        sb.AppendLine("   " + ten + ": KHÔNG ĐỌC ĐƯỢC (thiếu bảng?)");
                        dayDu = false;
                    }
                }

                int soTrigger = 0;
                try
                {
                    using (SqlCommand cmd = new SqlCommand(
                        "SELECT COUNT(*) FROM sys.triggers WHERE name IN (N'trg_CTPN_TonKho', N'trg_CTPX_TonKho')", conn))
                        soTrigger = Convert.ToInt32(cmd.ExecuteScalar());
                }
                catch (SqlException) { }
                sb.AppendLine();
                sb.AppendLine("Trigger tồn kho: " + soTrigger + "/2");
                if (soTrigger != 2) dayDu = false;
            }
            return sb.ToString().TrimEnd();
        }

        // Hủy giao dịch mà không che mất lỗi gốc: nếu kết nối đã đứt thì Rollback cũng ném lỗi,
        // khi đó SQL Server đã tự hủy giao dịch rồi, nên chỉ cần bỏ qua lỗi phụ này.
        private static void HuyGiaoDich(SqlTransaction tran)
        {
            try { tran.Rollback(); }
            catch { }
        }

        // Lưu một phiếu nhập cùng các dòng chi tiết trong MỘT giao dịch.
        // chiTiet phải có các cột: MaMH (int), SoLuong (int), DonGiaCNY (decimal).
        public static int LuuPhieuNhap(DateTime ngay, int maNCC, decimal tyGia, decimal phiVC,
                                       object maVanDon, object ghiChu, DataTable chiTiet)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                using (SqlTransaction tran = conn.BeginTransaction())
                {
                    try
                    {
                        string sqlPN = @"INSERT INTO PhieuNhap(NgayNhap, MaNCC, TyGia, PhiVanChuyen, MaVanDon, GhiChu)
                                         VALUES (@ngay, @ncc, @tygia, @phi, @vd, @gc);
                                         SELECT CAST(SCOPE_IDENTITY() AS INT);";
                        int maPN;
                        using (SqlCommand cmd = new SqlCommand(sqlPN, conn, tran))
                        {
                            cmd.Parameters.AddWithValue("@ngay", ngay.Date);
                            cmd.Parameters.AddWithValue("@ncc", maNCC);
                            cmd.Parameters.AddWithValue("@tygia", tyGia);
                            cmd.Parameters.AddWithValue("@phi", phiVC);
                            cmd.Parameters.AddWithValue("@vd", maVanDon);
                            cmd.Parameters.AddWithValue("@gc", ghiChu);
                            maPN = (int)cmd.ExecuteScalar();
                        }

                        foreach (DataRow r in chiTiet.Rows)
                        {
                            string sqlCT = @"INSERT INTO ChiTietPhieuNhap(MaPN, MaMH, SoLuong, DonGiaCNY)
                                             VALUES (@pn, @mh, @sl, @dg)";
                            using (SqlCommand cmd = new SqlCommand(sqlCT, conn, tran))
                            {
                                cmd.Parameters.AddWithValue("@pn", maPN);
                                cmd.Parameters.AddWithValue("@mh", Convert.ToInt32(r["MaMH"]));
                                cmd.Parameters.AddWithValue("@sl", Convert.ToInt32(r["SoLuong"]));
                                cmd.Parameters.AddWithValue("@dg", Convert.ToDecimal(r["DonGiaCNY"]));
                                cmd.ExecuteNonQuery();
                            }
                        }

                        tran.Commit();
                        return maPN;
                    }
                    catch
                    {
                        HuyGiaoDich(tran);
                        throw;
                    }
                }
            }
        }

        // Lưu một phiếu xuất cùng các dòng chi tiết trong MỘT giao dịch.
        // chiTiet phải có các cột: MaMH (int), SoLuong (int), DonGiaBan (decimal).
        // Nếu xuất quá số tồn, CSDL báo lỗi và toàn bộ phiếu bị hủy.
        public static int LuuPhieuXuat(DateTime ngay, int maKH, object ghiChu, DataTable chiTiet)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                using (SqlTransaction tran = conn.BeginTransaction())
                {
                    try
                    {
                        string sqlPX = @"INSERT INTO PhieuXuat(NgayXuat, MaKH, GhiChu)
                                         VALUES (@ngay, @kh, @gc);
                                         SELECT CAST(SCOPE_IDENTITY() AS INT);";
                        int maPX;
                        using (SqlCommand cmd = new SqlCommand(sqlPX, conn, tran))
                        {
                            cmd.Parameters.AddWithValue("@ngay", ngay.Date);
                            cmd.Parameters.AddWithValue("@kh", maKH);
                            cmd.Parameters.AddWithValue("@gc", ghiChu);
                            maPX = (int)cmd.ExecuteScalar();
                        }

                        foreach (DataRow r in chiTiet.Rows)
                        {
                            string sqlCT = @"INSERT INTO ChiTietPhieuXuat(MaPX, MaMH, SoLuong, DonGiaBan)
                                             VALUES (@px, @mh, @sl, @dg)";
                            using (SqlCommand cmd = new SqlCommand(sqlCT, conn, tran))
                            {
                                cmd.Parameters.AddWithValue("@px", maPX);
                                cmd.Parameters.AddWithValue("@mh", Convert.ToInt32(r["MaMH"]));
                                cmd.Parameters.AddWithValue("@sl", Convert.ToInt32(r["SoLuong"]));
                                cmd.Parameters.AddWithValue("@dg", Convert.ToDecimal(r["DonGiaBan"]));
                                cmd.ExecuteNonQuery();
                            }
                        }

                        tran.Commit();
                        return maPX;
                    }
                    catch
                    {
                        HuyGiaoDich(tran);
                        throw;
                    }
                }
            }
        }

        // Xóa một phiếu nhập cùng các dòng chi tiết trong MỘT giao dịch.
        // Xóa chi tiết trước, xóa phiếu sau (vì khóa ngoại). Trigger trg_CTPN_TonKho trừ lại tồn kho.
        // Nếu hàng đã bán bớt khiến tồn kho thành số âm, CSDL báo lỗi và việc xóa bị hủy toàn bộ.
        // Trả về số phiếu đã xóa (0 nghĩa là phiếu không còn tồn tại).
        public static int XoaPhieuNhap(int maPN)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                using (SqlTransaction tran = conn.BeginTransaction())
                {
                    try
                    {
                        using (SqlCommand cmd = new SqlCommand(
                            "DELETE FROM ChiTietPhieuNhap WHERE MaPN = @pn", conn, tran))
                        {
                            cmd.Parameters.AddWithValue("@pn", maPN);
                            cmd.ExecuteNonQuery();
                        }

                        int soPhieu;
                        using (SqlCommand cmd = new SqlCommand(
                            "DELETE FROM PhieuNhap WHERE MaPN = @pn", conn, tran))
                        {
                            cmd.Parameters.AddWithValue("@pn", maPN);
                            soPhieu = cmd.ExecuteNonQuery();
                        }

                        tran.Commit();
                        return soPhieu;
                    }
                    catch
                    {
                        HuyGiaoDich(tran);
                        throw;
                    }
                }
            }
        }

        // Xóa một phiếu xuất cùng các dòng chi tiết trong MỘT giao dịch.
        // Trigger trg_CTPX_TonKho cộng lại tồn kho cho các mặt hàng đã xuất.
        // Trả về số phiếu đã xóa (0 nghĩa là phiếu không còn tồn tại).
        public static int XoaPhieuXuat(int maPX)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                using (SqlTransaction tran = conn.BeginTransaction())
                {
                    try
                    {
                        using (SqlCommand cmd = new SqlCommand(
                            "DELETE FROM ChiTietPhieuXuat WHERE MaPX = @px", conn, tran))
                        {
                            cmd.Parameters.AddWithValue("@px", maPX);
                            cmd.ExecuteNonQuery();
                        }

                        int soPhieu;
                        using (SqlCommand cmd = new SqlCommand(
                            "DELETE FROM PhieuXuat WHERE MaPX = @px", conn, tran))
                        {
                            cmd.Parameters.AddWithValue("@px", maPX);
                            soPhieu = cmd.ExecuteNonQuery();
                        }

                        tran.Commit();
                        return soPhieu;
                    }
                    catch
                    {
                        HuyGiaoDich(tran);
                        throw;
                    }
                }
            }
        }
    }
}