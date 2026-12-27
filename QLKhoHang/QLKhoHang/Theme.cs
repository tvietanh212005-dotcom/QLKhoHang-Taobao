using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Text;
using System.Windows.Forms;

namespace QLKhoHang
{
    // Bảng màu và kiểu dáng dùng chung cho mọi form
    public static class Theme
    {
        public static float HeSoPhongTo = 1.3f;

        public static readonly Color MauChinh = Color.FromArgb(0, 102, 153);
        public static readonly Color MauDam = Color.FromArgb(0, 70, 105);
        public static readonly Color MauNen = Color.FromArgb(240, 247, 250);
        public static readonly Color MauPanel = Color.FromArgb(222, 237, 244);
        public static readonly Color MauDongXen = Color.FromArgb(234, 244, 249);
        public static readonly Color MauChu = Color.FromArgb(30, 40, 50);
        public static readonly Color MauXoa = Color.FromArgb(192, 57, 43);
        public static readonly Color MauLuu = Color.FromArgb(39, 142, 80);
        public static readonly Color MauChiDoc = Color.FromArgb(232, 234, 236);

        // Gọi cho mỗi form trước khi hiện
        public static void Ap(Control goc, bool phongTo = false)
        {
            Form f = goc as Form;
            if (f != null)
            {
                f.BackColor = MauNen;
                f.ForeColor = MauChu;
                f.Font = new Font("Segoe UI", 9f * (phongTo ? HeSoPhongTo : 1f));
            }
            Duyet(goc);
        }

        // Đi qua mọi control con và tô kiểu theo loại
        public static void Duyet(Control cha)
        {
            foreach (Control c in cha.Controls)
            {
                Button b = c as Button;
                DataGridView g = c as DataGridView;
                TextBox t = c as TextBox;
                ComboBox cb = c as ComboBox;
                DateTimePicker d = c as DateTimePicker;
                MenuStrip ms = c as MenuStrip;
                CheckBox ck = c as CheckBox;
                Label lb = c as Label;

                if (b != null) ToNut(b);
                else if (g != null) ToLuoi(g);
                else if (t != null) ToO(t);
                else if (cb != null) ToCombo(cb);
                else if (d != null) ToNgay(d);
                else if (ms != null) ms.Font = new Font("Segoe UI", 12f);
                else if (ck != null) { ck.BackColor = Color.Transparent; ck.ForeColor = MauChu; }
                else if (lb != null) { lb.BackColor = Color.Transparent; lb.ForeColor = MauChu; }
                else if (c is Panel) c.BackColor = MauPanel;

                if (g == null && c.HasChildren && (c is Panel || c is GroupBox || c is TabControl || c is TabPage))
                    Duyet(c);
            }
        }

        // ---------- Nút ----------
        public static void ToNut(Button b)
        {
            Color nen = MauChinh;
            if (b.Name == "btnXoa" || b.Name == "btnXoaDong") nen = MauXoa;
            else if (b.Name == "btnLuu") nen = MauLuu;

            b.UseVisualStyleBackColor = false;
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 0;
            b.FlatAppearance.MouseOverBackColor = TanDam(nen, 25);
            b.FlatAppearance.MouseDownBackColor = TanDam(nen, 50);
            b.BackColor = nen;
            b.ForeColor = Color.White;
            b.Font = new Font(b.Font, FontStyle.Bold);
            b.Cursor = Cursors.Hand;
            b.AutoSize = false;
            int w = TextRenderer.MeasureText(b.Text, b.Font).Width + 28;
            if (b.Width < w) b.Width = w;
        }

        private static Color TanDam(Color c, int bot)
        {
            return Color.FromArgb(Math.Max(0, c.R - bot), Math.Max(0, c.G - bot), Math.Max(0, c.B - bot));
        }

        // ---------- Ô nhập ----------
        public static void ToO(TextBox t)
        {
            t.BorderStyle = BorderStyle.FixedSingle;
            t.ForeColor = MauChu;
            t.BackColor = t.ReadOnly ? MauChiDoc : Color.White;
            t.ReadOnlyChanged -= DoiNenChiDoc;
            t.ReadOnlyChanged += DoiNenChiDoc;
        }

        private static void DoiNenChiDoc(object sender, EventArgs e)
        {
            TextBox t = (TextBox)sender;
            t.BackColor = t.ReadOnly ? MauChiDoc : Color.White;
        }

        public static void ToCombo(ComboBox cb)
        {
            cb.BackColor = Color.White;
            cb.ForeColor = MauChu;
            cb.DataSourceChanged -= DoiDropDown;
            cb.DataSourceChanged += DoiDropDown;
            ChinhDropDown(cb);
        }

        private static void DoiDropDown(object sender, EventArgs e)
        {
            ChinhDropDown((ComboBox)sender);
        }

        // Danh sách xổ xuống rộng đủ để đọc hết tên dài, KHÔNG đổi độ rộng của ô
        public static void ChinhDropDown(ComboBox cb)
        {
            int w = cb.Width;
            foreach (object it in cb.Items)
            {
                int x = TextRenderer.MeasureText(cb.GetItemText(it), cb.Font).Width
                        + SystemInformation.VerticalScrollBarWidth + 12;
                if (x > w) w = x;
            }
            cb.DropDownWidth = Math.Min(w, 700);
        }

        public static void ToNgay(DateTimePicker d)
        {
            d.Format = DateTimePickerFormat.Custom;
            d.CustomFormat = "dd/MM/yyyy";
        }

        // ---------- Lưới ----------
        public static void ToLuoi(DataGridView g)
        {
            g.EnableHeadersVisualStyles = false;
            g.BackgroundColor = MauNen;
            g.BorderStyle = BorderStyle.None;
            g.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            g.GridColor = Color.FromArgb(205, 222, 230);
            g.RowHeadersVisible = false;
            g.AllowUserToAddRows = false;
            g.AllowUserToResizeRows = false;
            g.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            g.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            g.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;

            g.ColumnHeadersDefaultCellStyle.BackColor = MauChinh;
            g.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            g.ColumnHeadersDefaultCellStyle.SelectionBackColor = MauChinh;
            g.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.White;
            g.ColumnHeadersDefaultCellStyle.Font = new Font(g.Font, FontStyle.Bold);
            g.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False;
            g.ColumnHeadersDefaultCellStyle.Padding = new Padding(6, 0, 6, 0);

            g.DefaultCellStyle.BackColor = Color.White;
            g.DefaultCellStyle.ForeColor = MauChu;
            g.DefaultCellStyle.SelectionBackColor = Color.FromArgb(0, 120, 170);
            g.DefaultCellStyle.SelectionForeColor = Color.White;
            g.DefaultCellStyle.WrapMode = DataGridViewTriState.False;
            g.DefaultCellStyle.Padding = new Padding(6, 0, 6, 0);
            g.AlternatingRowsDefaultCellStyle.BackColor = MauDongXen;

            g.DataBindingComplete -= LuoiDaNap;
            g.DataBindingComplete += LuoiDaNap;
            DinhDangLuoi(g);
        }

        private static void LuoiDaNap(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            DataGridView g = (DataGridView)sender;
            DinhDangLuoi(g);
            // Vừa nạp dữ liệu xong thì chưa dòng nào được chọn: tránh dòng đầu tô xanh trong khi các ô nhập còn trống
            g.ClearSelection();
        }

        // Căn lề, định dạng số/ngày, độ rộng cột theo nội dung, mọi dòng cao bằng nhau
        public static void DinhDangLuoi(DataGridView g)
        {
            if (g == null || g.Columns.Count == 0) return;

            int h = TextRenderer.MeasureText("Ag", g.Font).Height + 14;
            g.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
            g.RowTemplate.Height = h;
            g.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            g.ColumnHeadersHeight = h + 8;
            g.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            Font fDam = new Font(g.Font, FontStyle.Bold);
            int n = Math.Min(g.Rows.Count, 200);

            foreach (DataGridViewColumn c in g.Columns)
            {
                string ten = string.IsNullOrEmpty(c.DataPropertyName) ? c.Name : c.DataPropertyName;
                Type t = c.ValueType ?? typeof(string);
                DataGridViewContentAlignment canh = DataGridViewContentAlignment.MiddleLeft;
                bool laMa = false;

                // Cột mốc thời gian (Năm, Tháng, Quý): số nguyên nhưng KHÔNG có dấu phân cách hàng nghìn
                // (2026 chứ không phải 2,026), căn giữa, vừa khít nội dung
                string kc = KhoaCot(c);
                bool laMoc = kc == "nam" || kc == "thang" || kc == "quy";

                if (laMoc)
                {
                    c.DefaultCellStyle.Format = "0";
                    canh = DataGridViewContentAlignment.MiddleCenter;
                    laMa = true;
                }
                else if (t == typeof(decimal) || t == typeof(double) || t == typeof(float))
                {
                    bool coLe = ten.IndexOf("CNY", StringComparison.OrdinalIgnoreCase) >= 0
                                || ten.IndexOf("TyGia", StringComparison.OrdinalIgnoreCase) >= 0;
                    c.DefaultCellStyle.Format = coLe ? "N2" : "N0";
                    canh = DataGridViewContentAlignment.MiddleRight;
                }
                else if (t == typeof(int) || t == typeof(long) || t == typeof(short) || t == typeof(byte))
                {
                    if (ten.StartsWith("Ma", StringComparison.OrdinalIgnoreCase)
                        || ten.StartsWith("STT", StringComparison.OrdinalIgnoreCase))
                    {
                        canh = DataGridViewContentAlignment.MiddleCenter;
                        laMa = true;
                    }
                    else
                    {
                        c.DefaultCellStyle.Format = "N0";
                        canh = DataGridViewContentAlignment.MiddleRight;
                    }
                }
                else if (t == typeof(DateTime))
                {
                    c.DefaultCellStyle.Format = "dd/MM/yyyy";
                    canh = DataGridViewContentAlignment.MiddleCenter;
                }
                else if (t == typeof(bool))
                {
                    canh = DataGridViewContentAlignment.MiddleCenter;
                }

                c.DefaultCellStyle.Alignment = canh;
                c.HeaderCell.Style.Alignment = canh;
                // cột mã: vừa khít nội dung; các cột còn lại chia đều phần thừa
                c.AutoSizeMode = laMa ? DataGridViewAutoSizeColumnMode.AllCells
                                      : DataGridViewAutoSizeColumnMode.NotSet;

                // Độ rộng cần thiết = chữ dài nhất (tiêu đề hoặc nội dung)
                int can = TextRenderer.MeasureText(c.HeaderText, fDam).Width;
                for (int i = 0; i < n; i++)
                {
                    object fv = g.Rows[i].Cells[c.Index].FormattedValue;
                    string s = fv == null ? "" : fv.ToString();
                    int w = TextRenderer.MeasureText(s, g.Font).Width;
                    if (w > can) can = w;
                }
                can += 24;
                c.MinimumWidth = Math.Min(can, 90);
                c.FillWeight = Math.Max(20, Math.Min(can, 460));
            }

            // Năm, Quý, Tháng luôn đứng đầu bảng theo thứ tự đó (câu truy vấn có thể trả về lộn xộn).
            // Gán DisplayIndex lần lượt từ 0 trở lên để kết quả đúng thứ tự mong muốn.
            List<DataGridViewColumn> uuTien = new List<DataGridViewColumn>();
            foreach (string k in new string[] { "nam", "quy", "thang" })
                foreach (DataGridViewColumn c in g.Columns)
                    if (KhoaCot(c) == k) { uuTien.Add(c); break; }
            if (uuTien.Count > 0)
            {
                List<DataGridViewColumn> conLai = new List<DataGridViewColumn>();
                foreach (DataGridViewColumn c in g.Columns)
                    if (!uuTien.Contains(c)) conLai.Add(c);
                conLai.Sort(delegate (DataGridViewColumn a, DataGridViewColumn b)
                { return a.DisplayIndex.CompareTo(b.DisplayIndex); });
                uuTien.AddRange(conLai);
                for (int i = 0; i < uuTien.Count; i++)
                    if (uuTien[i].DisplayIndex != i) uuTien[i].DisplayIndex = i;
            }

            foreach (DataGridViewRow r in g.Rows) r.Height = h;
        }

        // Tên cột quy về dạng không dấu, chữ thường: "Năm", "Nam" -> "nam"; ưu tiên tiêu đề, rồi tên dữ liệu
        private static string KhoaCot(DataGridViewColumn c)
        {
            string a = BoDau(c.HeaderText);
            if (a == "nam" || a == "quy" || a == "thang") return a;
            string b = BoDau(c.DataPropertyName);
            if (b == "nam" || b == "quy" || b == "thang") return b;
            string n = BoDau(c.Name);
            if (n == "nam" || n == "quy" || n == "thang") return n;
            return "";
        }

        private static string BoDau(string s)
        {
            if (string.IsNullOrEmpty(s)) return "";
            s = s.Trim().ToLowerInvariant().Replace('đ', 'd');
            string d = s.Normalize(NormalizationForm.FormD);
            StringBuilder sb = new StringBuilder();
            foreach (char ch in d)
                if (CharUnicodeInfo.GetUnicodeCategory(ch) != UnicodeCategory.NonSpacingMark) sb.Append(ch);
            return sb.ToString();
        }
    }
}