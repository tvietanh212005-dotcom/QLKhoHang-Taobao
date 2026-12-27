using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace QLKhoHang
{
    // Căn lại bố cục cả form bằng code: ô nhập bằng nhau, nút cùng cỡ, nhãn thẳng hàng.
    // Không đụng tới tên control hay sự kiện nên code các form giữ nguyên.
    public static class BoCuc
    {
        // ===================== MÔ TẢ BỐ CỤC TỪNG FORM =====================
        // Truong: mỗi phần tử là một hàng. Các ô trong hàng ngăn bằng ';', mỗi ô là "Nhãn|tênControl".
        //   "#Tiêu đề"      : dòng tiêu đề nhóm
        //   "@btnA,btnB"    : ô chứa nút
        //   "~Chú thích|ten": ô nhãn giá trị; chú thích chỉ hiện khi chữ của nhãn chưa có dấu ':'
        private class MoTa
        {
            public string TieuDe;      // chữ dải tiêu đề (dùng khi form chưa đặt Text)
            public string[] Truong;
            public string[] NutTren;   // nút xếp dưới khung nhập (null = tự gom mọi nút còn lại)
            public bool TimKiem;       // có dòng tìm kiếm (txtTimKiem + btnTimKiem) nếu form có
            public string[] Info;      // nhãn kết quả đặt phía trên lưới: "~Chú thích|tên"
            public string Luoi;
            public string[] DayNhan;   // nhãn giá trị ở thanh dưới: "~Chú thích|tên"
            public string[] DayNut;    // nút ở thanh dưới (bên phải)
        }

        private static MoTa LayMoTa(string tenForm)
        {
            MoTa m = new MoTa();
            switch (tenForm)
            {
                case "FrmMatHang":
                    m.TieuDe = "Quản lý mặt hàng";
                    m.Truong = new string[] {
                        "Mã mặt hàng|txtMaMH;Đơn vị tính|txtDonViTinh",
                        "Tên mặt hàng|txtTenMH;Giá nhập (CNY)|txtGiaNhapCNY",
                        "Loại hàng|cboLoaiHang;Giá bán (VND)|txtGiaBan",
                        "Nhà cung cấp|cboNhaCungCap;Số lượng tồn|txtSoLuongTon" };
                    m.TimKiem = true; m.Luoi = "dgvMatHang";
                    return m;
                case "FrmLoaiHang":
                    m.TieuDe = "Quản lý loại hàng";
                    m.Truong = new string[] { "Mã loại|txtMaLoai", "Tên loại hàng|txtTenLoai" };
                    m.TimKiem = true; m.Luoi = "dgvLoaiHang";
                    return m;
                case "FrmNhaCungCap":
                    m.TieuDe = "Quản lý nhà cung cấp";
                    m.Truong = new string[] {
                        "Mã nhà cung cấp|txtMaNCC;Nền tảng|cboNenTang",
                        "Tên shop|txtTenShop;Liên kết|txtLienKet",
                        "Ghi chú|txtGhiChu" };
                    m.TimKiem = true; m.Luoi = "dgvNhaCungCap";
                    return m;
                case "FrmKhachHang":
                    m.TieuDe = "Quản lý khách hàng";
                    m.Truong = new string[] {
                        "Mã khách hàng|txtMaKH;Số điện thoại|txtSDT",
                        "Tên khách hàng|txtTenKH;Email|txtEmail",
                        "Địa chỉ|txtDiaChi" };
                    m.TimKiem = true; m.Luoi = "dgvKhachHang";
                    return m;
                case "FrmPhieuNhap":
                    m.TieuDe = "Lập phiếu nhập hàng";
                    m.Truong = new string[] {
                        "#Thông tin phiếu nhập",
                        "Ngày nhập|dtpNgayNhap;Nhà cung cấp|cboNhaCungCap",
                        "Tỷ giá (VND/CNY)|txtTyGia;Phí vận chuyển (VND)|txtPhiVanChuyen",
                        "Mã vận đơn|txtMaVanDon;Ghi chú|txtGhiChu",
                        "#Chi tiết hàng nhập",
                        "Mặt hàng|cboMatHang;Số lượng|txtSoLuong",
                        "Đơn giá (CNY)|txtDonGiaCNY;@btnThemDong,btnXoaDong" };
                    m.NutTren = new string[0];
                    m.Luoi = "dgvChiTiet";
                    m.DayNhan = new string[] { "~Tổng tiền hàng (CNY)|lblTongCNY", "~Tổng cộng (VND)|lblTongVND" };
                    m.DayNut = new string[] { "btnPhieuMoi", "btnLuu" };
                    return m;
                case "FrmPhieuXuat":
                    m.TieuDe = "Lập phiếu xuất hàng";
                    m.Truong = new string[] {
                        "#Thông tin phiếu xuất",
                        "Ngày xuất|dtpNgayXuat;Khách hàng|cboKhachHang",
                        "Ghi chú|txtGhiChu",
                        "#Chi tiết hàng xuất",
                        "Mặt hàng|cboMatHang;~Tồn kho hiện có|lblTonKho",
                        "Số lượng|txtSoLuong;Đơn giá bán (VND)|txtDonGiaBan" };
                    m.NutTren = new string[] { "btnThemDong", "btnXoaDong" };
                    m.Luoi = "dgvChiTiet";
                    m.DayNhan = new string[] { "~Tổng tiền (VND)|lblTongTien" };
                    m.DayNut = new string[] { "btnPhieuMoi", "btnLuu" };
                    return m;
                case "FrmTimKiem":
                    m.TieuDe = "Tìm kiếm mặt hàng";
                    m.Truong = new string[] {
                        "Tên mặt hàng|txtTen;Loại hàng|cboLoai",
                        "Giá từ (VND)|txtGiaTu;Nhà cung cấp|cboNCC",
                        "Giá đến (VND)|txtGiaDen;Tồn kho tối đa|txtNguong",
                        "|chkTonThap" };
                    m.Info = new string[] { "|lblKetQua" };
                    m.Luoi = "dgvKetQua";
                    return m;
                case "FrmThongKe":
                    m.TieuDe = "Thống kê doanh thu";
                    m.Truong = new string[] {
                        "Từ ngày|dtpTuNgay;Đến ngày|dtpDenNgay",
                        "Kiểu thống kê|cboKieu" };
                    m.Info = new string[] { "~Tổng doanh thu|lblTongDoanhThu" };
                    m.Luoi = "dgvKetQua";
                    return m;
            }
            return null;
        }

        // ===================== CÁC LỚP PHỤ =====================
        private class O            // một ô trong khung nhập
        {
            public string Nhan = "";
            public bool TheoText;      // nhãn chú thích chỉ hiện khi chữ của nhãn giá trị chưa có dấu ':'
            public Control Ctl;
            public List<Button> Nut = new List<Button>();
            public bool CoNoiDung { get { return Ctl != null || Nut.Count > 0; } }
        }

        private class Hang         // một hàng trong khung nhập
        {
            public string TieuDe;  // != null: dòng tiêu đề nhóm
            public O[] Cot = new O[0];
        }

        private static readonly string[] ThuTuNut = new string[] {
            "btnThem", "btnSua", "btnXoa", "btnLamMoi", "btnTimKiem", "btnXoaLoc", "btnThongKe" };

        // ===================== ĐIỂM VÀO =====================
        public static void Xep(Form f)
        {
            MoTa m = LayMoTa(f.GetType().Name);
            if (m == null) return;
            try
            {
                Dung(f, m);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không căn được bố cục form " + f.GetType().Name + ":\n" + ex.Message,
                    "Lỗi bố cục", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // ===================== DỰNG BỐ CỤC =====================
        private static void Dung(Form f, MoTa m)
        {
            f.SuspendLayout();

            Font font = f.Font;
            Font dam = new Font(font, FontStyle.Bold);
            int fh = TextRenderer.MeasureText("Ag", font).Height;
            int hText, hCombo, hNgay;    // chiều cao tự nhiên của từng loại ô nhập
            using (TextBox pt = new TextBox()) { pt.BorderStyle = BorderStyle.FixedSingle; pt.Font = font; hText = pt.PreferredSize.Height; }
            using (ComboBox pc = new ComboBox()) { pc.Font = font; hCombo = pc.PreferredSize.Height; }
            using (DateTimePicker pd = new DateTimePicker()) { pd.Font = font; hNgay = pd.PreferredSize.Height; }
            int ih = Math.Max(hText, Math.Max(hCombo, hNgay));
            int pad = 7;                 // khoảng trên/dưới mỗi ô nhập
            int rowH = ih + 2 * pad;     // chiều cao một hàng nhập
            int bh = fh + 16;            // chiều cao nút
            int le = 16;                 // lề trái/phải

            // ---- 1. Thu thập control hiện có ----
            List<Control> tatCa = new List<Control>();
            ThuThap(f, tatCa);

            // Chiều cao ô nhập lấy theo ô THẬT đang có trên form (đã tạo handle, đã đúng cỡ chữ),
            // không chỉ theo ô đo thử: nếu ô thật cao hơn thì khung bọc phải cao bằng, kẻo bị cắt/lệch.
            foreach (Control c in tatCa)
            {
                TextBox t1 = c as TextBox;
                if ((t1 != null && !t1.Multiline) || c is ComboBox || c is DateTimePicker)
                    if (c.Height > ih && c.Height < 3 * ih) ih = c.Height;
            }
            rowH = ih + 2 * pad;

            Dictionary<string, Control> ten = new Dictionary<string, Control>();
            Dictionary<Control, Point> viTri = new Dictionary<Control, Point>();
            foreach (Control c in tatCa)
            {
                if (!string.IsNullOrEmpty(c.Name) && !ten.ContainsKey(c.Name)) ten[c.Name] = c;
                viTri[c] = Vi(c, f);
            }
            HashSet<Control> da = new HashSet<Control>();   // control đã được xếp

            // ---- 2. Đọc mô tả các hàng nhập ----
            List<Hang> hangs = new List<Hang>();
            foreach (string dong in m.Truong)
            {
                Hang h = new Hang();
                if (dong.StartsWith("#"))
                {
                    h.TieuDe = dong.Substring(1);
                    hangs.Add(h);
                    continue;
                }
                string[] cac = dong.Split(';');
                List<O> os = new List<O>();
                foreach (string cell in cac) os.Add(TaoO(cell, ten, da, tatCa, f));
                h.Cot = os.ToArray();
                bool co = false;
                foreach (O o in h.Cot) if (o.CoNoiDung) co = true;
                if (co) hangs.Add(h);
            }

            // ---- 3. Ô nhập lạ chưa có trong mô tả: thêm vào cuối, không để mất ----
            List<Control> la = new List<Control>();
            foreach (Control c in tatCa)
            {
                if (da.Contains(c)) continue;
                if (c.Name == "txtTimKiem") continue;
                if (!c.Visible) continue;
                if (c is TextBox || c is ComboBox || c is DateTimePicker || c is CheckBox
                    || c is NumericUpDown || c is MaskedTextBox)
                    la.Add(c);
            }
            la.Sort(delegate (Control a, Control b)
            {
                Point pa = viTri[a], pb = viTri[b];
                int k = pa.Y.CompareTo(pb.Y);
                return k != 0 ? k : pa.X.CompareTo(pb.X);
            });
            foreach (Control c in la)
            {
                Hang h = new Hang();
                O o = new O();
                o.Ctl = c;
                string nhan = TimNhanCu(c, tatCa, f, viTri);
                o.Nhan = nhan.Length > 0 ? nhan : c.Name;
                h.Cot = new O[] { o };
                da.Add(c);
                hangs.Add(h);
            }

            // ---- 4. Lưới ----
            DataGridView luoi = null;
            Control cl;
            if (m.Luoi != null && ten.TryGetValue(m.Luoi, out cl)) luoi = cl as DataGridView;
            if (luoi == null)
                foreach (Control c in tatCa) { luoi = c as DataGridView; if (luoi != null) break; }
            if (luoi == null) throw new Exception("Không tìm thấy lưới dữ liệu.");
            da.Add(luoi);

            // ---- 5. Dòng tìm kiếm ----
            TextBox oTim = null; Button nutTim = null;
            if (m.TimKiem && ten.ContainsKey("txtTimKiem") && ten.ContainsKey("btnTimKiem"))
            {
                oTim = ten["txtTimKiem"] as TextBox;
                nutTim = ten["btnTimKiem"] as Button;
                if (oTim != null && nutTim != null) { da.Add(oTim); da.Add(nutTim); }
                else { oTim = null; nutTim = null; }
            }

            // ---- 6. Nút ở thanh dưới (phiếu) ----
            List<Button> dayNut = new List<Button>();
            if (m.DayNut != null)
                foreach (string s in m.DayNut)
                {
                    Control c;
                    if (ten.TryGetValue(s, out c) && c is Button) { dayNut.Add((Button)c); da.Add(c); }
                }

            // ---- 7. Nút xếp dưới khung nhập ----
            List<Button> nutTren = new List<Button>();
            if (m.NutTren != null)
                foreach (string s in m.NutTren)
                {
                    Control c;
                    if (ten.TryGetValue(s, out c) && c is Button && !da.Contains(c)) { nutTren.Add((Button)c); da.Add(c); }
                }
            // các nút ở ô "@" cũng đã được đánh dấu trong TaoO
            List<Button> conLai = new List<Button>();
            foreach (Control c in tatCa)
            {
                Button b = c as Button;
                if (b != null && !da.Contains(b)) conLai.Add(b);
            }
            conLai.Sort(delegate (Button a, Button b)
            {
                int ia = Array.IndexOf(ThuTuNut, a.Name); if (ia < 0) ia = 100 + viTri[a].X;
                int ib = Array.IndexOf(ThuTuNut, b.Name); if (ib < 0) ib = 100 + viTri[b].X;
                return ia.CompareTo(ib);
            });
            foreach (Button b in conLai) { nutTren.Add(b); da.Add(b); }

            // ---- 8. Nhãn kết quả (Info) và nhãn thanh dưới ----
            List<Control> infoCtl = new List<Control>(); List<string> infoNhan = new List<string>();
            if (m.Info != null) ThuNhan(m.Info, ten, da, tatCa, f, viTri, infoCtl, infoNhan);
            List<Control> dayCtl = new List<Control>(); List<string> dayNhan = new List<string>();
            if (m.DayNhan != null) ThuNhan(m.DayNhan, ten, da, tatCa, f, viTri, dayCtl, dayNhan);
            // nhãn có tên "lbl..." còn lại (không phải nhãn chú thích) cũng giữ lại, đặt vào Info
            foreach (Control c in tatCa)
            {
                Label lb = c as Label;
                if (lb == null || da.Contains(lb)) continue;
                if (LaNhanCu(lb)) continue;
                if (lb.Name.IndexOf("TieuDe", StringComparison.OrdinalIgnoreCase) >= 0) continue;
                infoCtl.Add(lb); infoNhan.Add(""); da.Add(lb);
            }

            // ---- 9. Kích thước dùng chung ----
            int P = 1;
            foreach (Hang h in hangs) if (h.TieuDe == null && h.Cot.Length > P) P = h.Cot.Length;
            if (P > 2) P = 2;

            int[] lw = new int[P];
            for (int k = 0; k < P; k++) lw[k] = 90;
            foreach (Hang h in hangs)
            {
                if (h.TieuDe != null) continue;
                for (int k = 0; k < P && k < h.Cot.Length; k++)
                {
                    int w = TextRenderer.MeasureText(h.Cot[k].Nhan, font).Width + 18;
                    if (w > lw[k]) lw[k] = w;
                }
            }
            int iw = TextRenderer.MeasureText(new string('0', 34), font).Width;
            foreach (Hang h in hangs)
            {
                if (h.TieuDe != null) continue;
                foreach (O o in h.Cot)
                {
                    ComboBox cb = o.Ctl as ComboBox;
                    if (cb == null) continue;
                    foreach (object it in cb.Items)
                    {
                        int w = TextRenderer.MeasureText(cb.GetItemText(it), font).Width + 50;
                        if (w > iw) iw = Math.Min(w, 460);
                    }
                }
            }
            int gap = 28;

            // cỡ nút chung cho cả form
            int bw = 110;
            List<Button> moiNut = new List<Button>();
            moiNut.AddRange(nutTren); moiNut.AddRange(dayNut);
            if (nutTim != null) moiNut.Add(nutTim);
            foreach (Hang h in hangs) foreach (O o in h.Cot) moiNut.AddRange(o.Nut);
            foreach (Button b in moiNut)
            {
                int w = TextRenderer.MeasureText(b.Text, dam).Width + 40;
                if (w > bw) bw = w;
            }

            // ---- 10. Dựng các khối ----
            int tabIdx = 0;
            List<int> kieuHang = new List<int>();   // 0 = cố định, 1 = giãn
            List<int> caoHang = new List<int>();
            List<Control> khoi = new List<Control>();
            List<Panel> bocs = new List<Panel>();   // các khung bọc ô nhập

            // 10a. Dải tiêu đề
            Label tieuDe = new Label();
            tieuDe.Name = "lblTieuDeForm";
            string chuTieuDe = f.Text;
            if (string.IsNullOrEmpty(chuTieuDe) || chuTieuDe == f.GetType().Name) { chuTieuDe = m.TieuDe; f.Text = chuTieuDe; }
            tieuDe.Text = chuTieuDe;
            tieuDe.Dock = DockStyle.Fill;
            tieuDe.Margin = Padding.Empty;
            tieuDe.Padding = new Padding(le, 0, 0, 0);
            tieuDe.TextAlign = ContentAlignment.MiddleLeft;
            tieuDe.BackColor = Theme.MauDam;
            tieuDe.ForeColor = Color.White;
            tieuDe.Font = new Font(font.FontFamily, font.Size * 1.4f, FontStyle.Bold);
            khoi.Add(tieuDe); kieuHang.Add(0); caoHang.Add((int)(fh * 2.4));

            // 10b. Khung nhập
            TableLayoutPanel tb = new TableLayoutPanel();
            tb.Name = "tlpNhap";
            tb.Dock = DockStyle.Fill;
            tb.Margin = Padding.Empty;
            tb.BackColor = Theme.MauPanel;
            tb.Padding = new Padding(le, 12, le, 8);
            int soCot = P * 3 - 1;
            tb.ColumnCount = soCot;
            for (int k = 0; k < P; k++)
            {
                tb.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, lw[k]));
                tb.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, iw));
                if (k < P - 1) tb.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, gap));
            }
            // cột lấp chỗ trống bên phải
            tb.ColumnCount = soCot + 1;
            tb.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));

            int chaoTb = 12 + 8;
            tb.RowCount = hangs.Count;
            for (int r = 0; r < hangs.Count; r++)
            {
                Hang h = hangs[r];
                if (h.TieuDe != null)
                {
                    int hh = fh + 14;
                    tb.RowStyles.Add(new RowStyle(SizeType.Absolute, hh));
                    chaoTb += hh;
                    Label t = new Label();
                    t.Text = h.TieuDe;
                    t.Font = dam;
                    t.ForeColor = Theme.MauDam;
                    t.BackColor = Color.Transparent;
                    t.AutoSize = false;
                    t.Dock = DockStyle.Fill;
                    t.TextAlign = ContentAlignment.BottomLeft;
                    t.Margin = new Padding(0, 0, 0, 2);
                    tb.Controls.Add(t, 0, r);
                    tb.SetColumnSpan(t, soCot);
                    continue;
                }
                tb.RowStyles.Add(new RowStyle(SizeType.Absolute, rowH));
                chaoTb += rowH;
                for (int k = 0; k < P && k < h.Cot.Length; k++)
                {
                    O o = h.Cot[k];
                    int cNhan = k * 3, cNhap = k * 3 + 1;
                    if (o.Nut.Count > 0)
                    {
                        FlowLayoutPanel fl = new FlowLayoutPanel();
                        fl.FlowDirection = FlowDirection.LeftToRight;
                        fl.WrapContents = false;
                        fl.Dock = DockStyle.Fill;
                        fl.Margin = Padding.Empty;
                        fl.Padding = new Padding(0, (rowH - bh) / 2, 0, 0);
                        fl.BackColor = Color.Transparent;
                        foreach (Button b in o.Nut) { DatNut(b, bw, bh); fl.Controls.Add(b); b.TabIndex = tabIdx++; }
                        tb.Controls.Add(fl, cNhan, r);
                        tb.SetColumnSpan(fl, 2);
                        continue;
                    }
                    if (o.Ctl == null) continue;
                    if (o.Nhan.Length > 0)
                    {
                        Label nl = NhanMoi(o.Nhan, font);
                        tb.Controls.Add(nl, cNhan, r);
                        if (o.TheoText && o.Ctl is Label) LienKetNhan(nl, o.Ctl);
                    }
                    Control dat = o.Ctl;
                    if (o.Ctl is Label || o.Ctl is CheckBox) DatO(o.Ctl, pad);
                    else { Panel pb = BocO(o.Ctl, pad, ih, iw - 6); bocs.Add(pb); dat = pb; }
                    tb.Controls.Add(dat, cNhap, r);
                    if (dat != o.Ctl) o.Ctl.TabIndex = 0;
                    dat.TabIndex = tabIdx++;
                }
            }
            khoi.Add(tb); kieuHang.Add(0); caoHang.Add(chaoTb);

            // 10c. Hàng nút dưới khung nhập (nền cùng màu khung nhập)
            if (nutTren.Count > 0)
            {
                FlowLayoutPanel fn = new FlowLayoutPanel();
                fn.Name = "flpNut";
                fn.FlowDirection = FlowDirection.LeftToRight;
                fn.WrapContents = false;
                fn.Dock = DockStyle.Fill;
                fn.Margin = Padding.Empty;
                fn.Padding = new Padding(le, 4, le, 12);
                fn.BackColor = Theme.MauPanel;
                foreach (Button b in nutTren) { DatNut(b, bw, bh); fn.Controls.Add(b); b.TabIndex = tabIdx++; }
                khoi.Add(fn); kieuHang.Add(0); caoHang.Add(bh + 16);
            }

            // 10d. Dòng tìm kiếm
            if (oTim != null)
            {
                TableLayoutPanel ts = new TableLayoutPanel();
                ts.Name = "tlpTim";
                ts.Dock = DockStyle.Fill;
                ts.Margin = Padding.Empty;
                ts.BackColor = Color.Transparent;
                ts.Padding = new Padding(le, 6, le, 0);
                ts.ColumnCount = 4;
                ts.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, lw[0]));
                ts.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, iw));
                ts.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, bw + 16));
                ts.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
                ts.RowCount = 1;
                ts.RowStyles.Add(new RowStyle(SizeType.Absolute, rowH));
                ts.Controls.Add(NhanMoi("Tìm kiếm", font), 0, 0);
                DatO(oTim, pad);
                ts.Controls.Add(oTim, 1, 0);
                DatNut(nutTim, bw, bh);
                nutTim.Margin = new Padding(12, (rowH - bh) / 2, 0, 0);
                ts.Controls.Add(nutTim, 2, 0);
                oTim.TabIndex = tabIdx++; nutTim.TabIndex = tabIdx++;
                khoi.Add(ts); kieuHang.Add(0); caoHang.Add(rowH + 6);
            }

            // 10e. Nhãn kết quả phía trên lưới
            if (infoCtl.Count > 0)
            {
                FlowLayoutPanel fi = new FlowLayoutPanel();
                fi.Name = "flpInfo";
                fi.FlowDirection = FlowDirection.LeftToRight;
                fi.WrapContents = false;
                fi.Dock = DockStyle.Fill;
                fi.Margin = Padding.Empty;
                fi.BackColor = Color.Transparent;
                int ch = fh + 22;
                fi.Padding = new Padding(le, 2, le, 0);
                for (int i = 0; i < infoCtl.Count; i++)
                    ThemNhanGiaTri(fi, infoCtl[i], infoNhan[i], font, dam, ch - 4);
                khoi.Add(fi); kieuHang.Add(0); caoHang.Add(ch);
            }

            // 10f. Lưới
            DatLuoi(luoi, le, font);
            khoi.Add(luoi); kieuHang.Add(1); caoHang.Add(0);

            // 10g. Thanh dưới (tổng tiền + nút Lưu)
            if (dayNut.Count > 0 || dayCtl.Count > 0)
            {
                TableLayoutPanel td = new TableLayoutPanel();
                td.Name = "tlpDay";
                td.Dock = DockStyle.Fill;
                td.Margin = Padding.Empty;
                td.BackColor = Theme.MauPanel;
                td.Padding = new Padding(le, 8, le, 8);
                td.ColumnCount = 2;
                int rong = dayNut.Count * bw + Math.Max(0, dayNut.Count - 1) * 12 + 4;
                td.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
                td.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, rong));
                td.RowCount = 1;
                td.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

                FlowLayoutPanel trai = new FlowLayoutPanel();
                trai.FlowDirection = FlowDirection.LeftToRight;
                trai.WrapContents = false;
                trai.Dock = DockStyle.Fill;
                trai.Margin = Padding.Empty;
                trai.BackColor = Color.Transparent;
                for (int i = 0; i < dayCtl.Count; i++)
                    ThemNhanGiaTri(trai, dayCtl[i], dayNhan[i], font, dam, bh);
                td.Controls.Add(trai, 0, 0);

                FlowLayoutPanel phai = new FlowLayoutPanel();
                phai.FlowDirection = FlowDirection.LeftToRight;
                phai.WrapContents = false;
                phai.Dock = DockStyle.Fill;
                phai.Margin = Padding.Empty;
                phai.BackColor = Color.Transparent;
                foreach (Button b in dayNut)
                {
                    DatNut(b, bw, bh);
                    b.Margin = new Padding(0, 0, 12, 0);
                    phai.Controls.Add(b);
                    b.TabIndex = tabIdx++;
                }
                td.Controls.Add(phai, 1, 0);
                khoi.Add(td); kieuHang.Add(0); caoHang.Add(bh + 16);
            }

            // ---- 11. Khung gốc xếp các khối theo chiều dọc ----
            TableLayoutPanel goc = new TableLayoutPanel();
            goc.Name = "tlpGoc";
            goc.Dock = DockStyle.Fill;
            goc.Margin = Padding.Empty;
            goc.Padding = Padding.Empty;
            goc.BackColor = Theme.MauNen;
            goc.ColumnCount = 1;
            goc.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
            goc.RowCount = khoi.Count;
            for (int i = 0; i < khoi.Count; i++)
            {
                if (kieuHang[i] == 1) goc.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
                else goc.RowStyles.Add(new RowStyle(SizeType.Absolute, caoHang[i]));
                goc.Controls.Add(khoi[i], 0, i);
            }

            // ---- 12. Gỡ bố cục cũ, gắn bố cục mới ----
            List<Control> cu = new List<Control>();
            foreach (Control c in f.Controls)
                if (!(c is ToolStrip) && c != goc) cu.Add(c);
            foreach (Control c in cu) f.Controls.Remove(c);
            f.Controls.Add(goc);
            goc.BringToFront();

            // ---- 13. Chốt kiểu dáng lần cuối ----
            foreach (Control c in da)
            {
                ComboBox cbo = c as ComboBox;
                if (cbo != null) Theme.ChinhDropDown(cbo);
            }
            f.ResumeLayout(true);
            // Canh lại lần cuối: chiều cao ô có thể đã đổi khi form áp font; ô luôn nằm giữa khung theo chiều dọc
            foreach (Panel pb in bocs)
            {
                if (pb.Controls.Count != 1) continue;
                Control oc = pb.Controls[0];
                oc.Top = Math.Max(0, (pb.Height - oc.Height) / 2);
            }
            Theme.DinhDangLuoi(luoi);
            luoi.ClearSelection();   // mở form lên: chưa chọn dòng nào, khớp với các ô nhập đang trống
        }

        // ===================== HÀM PHỤ =====================
        private static void ThuThap(Control cha, List<Control> ds)
        {
            foreach (Control c in cha.Controls)
            {
                ds.Add(c);
                if (c is Panel || c is GroupBox || c is TabControl || c is SplitContainer)
                    ThuThap(c, ds);
            }
        }

        private static Point Vi(Control c, Control goc)
        {
            int x = c.Left, y = c.Top;
            Control p = c.Parent;
            while (p != null && p != goc) { x += p.Left; y += p.Top; p = p.Parent; }
            return new Point(x, y);
        }

        // Nhãn chú thích cũ: tên mặc định labelN hoặc chữ kết thúc bằng dấu hai chấm
        private static bool LaNhanCu(Label l)
        {
            if (Regex.IsMatch(l.Name, "^label[0-9]+$", RegexOptions.IgnoreCase)) return true;
            return l.Text != null && l.Text.TrimEnd().EndsWith(":");
        }

        // Tìm chữ chú thích cũ nằm bên trái một control (cùng hàng)
        private static string TimNhanCu(Control v, List<Control> tatCa, Form f, Dictionary<Control, Point> viTri)
        {
            Point pv = viTri[v];
            int cyV = pv.Y + v.Height / 2;
            Label tot = null; int xaTot = int.MaxValue;
            foreach (Control c in tatCa)
            {
                Label l = c as Label;
                if (l == null || l == v || !LaNhanCu(l)) continue;
                if (string.IsNullOrEmpty(l.Text)) continue;
                Point pl = viTri[l];
                int cyL = pl.Y + l.Height / 2;
                bool dungHang = Math.Abs(cyL - cyV) <= Math.Max(v.Height, l.Height) / 2 + 6;
                int xa = pv.X - (pl.X + l.Width);
                if (dungHang && xa >= -8 && xa < 350 && xa < xaTot) { tot = l; xaTot = xa; }
            }
            if (tot == null) return "";
            return tot.Text.Trim().TrimEnd(':').Trim();
        }

        private static O TaoO(string cell, Dictionary<string, Control> ten, HashSet<Control> da,
                              List<Control> tatCa, Form f)
        {
            O o = new O();
            if (string.IsNullOrEmpty(cell)) return o;
            if (cell.StartsWith("@"))
            {
                foreach (string s in cell.Substring(1).Split(','))
                {
                    Control c;
                    if (ten.TryGetValue(s.Trim(), out c) && c is Button) { o.Nut.Add((Button)c); da.Add(c); }
                }
                return o;
            }
            int k = cell.IndexOf('|');
            if (k < 0) return o;
            string nhan = cell.Substring(0, k);
            string tenCtl = cell.Substring(k + 1);
            Control ctl;
            if (!ten.TryGetValue(tenCtl, out ctl)) return o;
            o.Ctl = ctl; da.Add(ctl);
            if (nhan.StartsWith("~")) { o.Nhan = nhan.Substring(1); o.TheoText = true; }
            else o.Nhan = nhan;
            return o;
        }

        // Nhãn giá trị tự mang chú thích (ví dụ "Tổng tiền: 900,000") thì ẩn chú thích riêng đi
        private static bool CoNhanRieng(string chu)
        {
            return chu != null && chu.IndexOf(':') >= 0;
        }

        private static void LienKetNhan(Label nhan, Control giaTri)
        {
            EventHandler cap = delegate { nhan.Visible = !CoNhanRieng(giaTri.Text); };
            giaTri.TextChanged += cap;
            cap(null, EventArgs.Empty);
        }

        private static void ThuNhan(string[] mo, Dictionary<string, Control> ten, HashSet<Control> da,
                                    List<Control> tatCa, Form f, Dictionary<Control, Point> viTri,
                                    List<Control> ctl, List<string> nhan)
        {
            foreach (string s in mo)
            {
                int k = s.IndexOf('|');
                if (k < 0) continue;
                string nh = s.Substring(0, k);
                Control c;
                if (!ten.TryGetValue(s.Substring(k + 1), out c) || da.Contains(c)) continue;
                da.Add(c);
                ctl.Add(c);
                nhan.Add(nh);
            }
        }

        private static Label NhanMoi(string chu, Font font)
        {
            Label l = new Label();
            l.Text = chu;
            l.AutoSize = false;
            l.Dock = DockStyle.Fill;
            l.TextAlign = ContentAlignment.MiddleLeft;
            l.Margin = new Padding(0, 0, 8, 0);
            l.BackColor = Color.Transparent;
            l.ForeColor = Theme.MauChu;
            return l;
        }

        private static void DatO(Control c, int pad)
        {
            Label lb = c as Label;
            CheckBox ck = c as CheckBox;
            TextBox tx = c as TextBox;
            if (lb != null)
            {
                c.Margin = new Padding(3, 0, 3, 0);
                lb.AutoSize = false;
                lb.Dock = DockStyle.Fill;
                lb.TextAlign = ContentAlignment.MiddleLeft;
                lb.Font = new Font(lb.Font, FontStyle.Bold);
                lb.ForeColor = Theme.MauDam;
                lb.BackColor = Color.Transparent;
                return;
            }
            if (ck != null)
            {
                c.Margin = new Padding(3, 0, 3, 0);
                ck.AutoSize = false;
                ck.Dock = DockStyle.Fill;
                ck.CheckAlign = ContentAlignment.MiddleLeft;
                ck.TextAlign = ContentAlignment.MiddleLeft;
                return;
            }
            if (tx != null) tx.Multiline = false;
            // Neo vào mép trên + lề cố định: mọi loại ô (chữ, combo, ngày) có đỉnh cùng một độ cao,
            // không phụ thuộc vào việc combo tự đổi chiều cao sau khi xếp
            c.Margin = new Padding(3, pad, 3, 0);
            c.Dock = DockStyle.None;
            c.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        }

        // Bọc ô nhập (chữ, combo, ngày...) vào một khung cao đúng bằng 'cao', ô nằm GIỮA khung theo chiều dọc.
        // Lý do: WinForms tự xếp ô thả xuống (ComboBox) lệch so với ô chữ trong cùng một hàng bảng;
        // khung bọc là control trơn nên luôn nằm đúng chỗ, còn vị trí ô bên trong do mình đặt cố định.
        private static Panel BocO(Control c, int pad, int cao, int rong)
        {
            TextBox tx = c as TextBox;
            if (tx != null) tx.Multiline = false;

            // Font phải đi theo ô ngay từ đầu: nếu không, khung mới (chưa gắn vào form) sẽ cho ô mượn font mặc định,
            // chiều cao ô đổi theo, và vị trí đặt ở dưới bị sai khi form đổi font lại.
            Font fo = c.Font;
            Panel w = new Panel();
            w.Font = fo;
            w.Name = "pnlBoc_" + c.Name;
            w.BackColor = Color.Transparent;
            w.Margin = new Padding(3, pad, 3, 0);
            w.Dock = DockStyle.None;
            w.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            w.Size = new Size(rong, cao);
            w.TabStop = false;

            c.Dock = DockStyle.None;
            c.Margin = Padding.Empty;
            w.Controls.Add(c);
            c.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            c.Width = rong;
            c.Location = new Point(0, Math.Max(0, (cao - c.Height) / 2));
            return w;
        }

        private static void DatNut(Button b, int bw, int bh)
        {
            b.AutoSize = false;
            b.Dock = DockStyle.None;
            b.Anchor = AnchorStyles.Left | AnchorStyles.Top;
            b.Size = new Size(bw, bh);
            b.Margin = new Padding(0, 0, 12, 0);
            b.TextAlign = ContentAlignment.MiddleCenter;
        }

        private static void DatLuoi(DataGridView g, int le, Font font)
        {
            g.Font = font;
            g.DefaultCellStyle.Font = font;
            g.Dock = DockStyle.Fill;
            g.Margin = new Padding(le, 8, le, 14);
            Theme.ToLuoi(g);
        }

        // Thêm "chú thích + giá trị" vào một dòng ngang, canh giữa theo chiều dọc
        private static void ThemNhanGiaTri(FlowLayoutPanel fl, Control gt, string nhan, Font font, Font dam, int caoDong)
        {
            bool theoText = nhan.StartsWith("~");
            if (theoText) nhan = nhan.Substring(1);
            if (nhan.Length > 0)
            {
                Label n = new Label();
                n.Text = nhan;
                n.AutoSize = true;
                n.BackColor = Color.Transparent;
                n.ForeColor = Theme.MauChu;
                int top = Math.Max(0, (caoDong - n.PreferredHeight) / 2);
                n.Margin = new Padding(0, top, 8, 0);
                fl.Controls.Add(n);
                if (theoText) LienKetNhan(n, gt);
            }
            Label v = gt as Label;
            if (v != null)
            {
                v.AutoSize = true;
                v.Dock = DockStyle.None;
                v.Font = new Font(font.FontFamily, font.Size * 1.1f, FontStyle.Bold);
                v.ForeColor = Theme.MauDam;
                v.BackColor = Color.Transparent;
                int top = Math.Max(0, (caoDong - v.PreferredHeight) / 2);
                v.Margin = new Padding(0, top, 28, 0);
            }
            fl.Controls.Add(gt);
        }
    }
}