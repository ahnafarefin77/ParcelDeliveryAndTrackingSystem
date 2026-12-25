using System;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Windows.Forms;

namespace ParcelDeliveryAndTrackingSystem
{
    public enum PillKind { Dark, Lime, Light, Danger, Nav, NavActive }

    public static class UITheme
    {
        public const string BrandName = "ParcelTrack";

        public static readonly Color Lime = Color.FromArgb(210, 231, 100);
        public static readonly Color Ink = Color.Black;
        public static readonly Color Surface = Color.FromArgb(241, 241, 241);
        public static readonly Color White = Color.White;
        public static readonly Color Olive = Color.FromArgb(115, 136, 44);
        public static readonly Color Muted = Color.FromArgb(95, 95, 95);
        public static readonly Color Line = Color.FromArgb(226, 226, 226);
        public static readonly Color DangerRed = Color.FromArgb(185, 28, 28);
        public static readonly Color LimeTint = Color.FromArgb(240, 247, 201);

        public static Color BgCanvas = Surface, CardSurface = White, InputSurface = Surface,
            ShadowColor = Line, BorderNormal = Line, SkyDeep = Ink, SkyPrimary = Ink,
            SkyHover = Olive, SkySoft = LimeTint, TextPrimary = Ink, TextSecondary = Muted;

        private static readonly string Family = PickFamily();

        private static string PickFamily()
        {
            using (var fonts = new InstalledFontCollection())
                foreach (FontFamily f in fonts.Families)
                    if (f.Name == "Inter Tight") return f.Name;
            return "Segoe UI";
        }

        public static Font F(float size, FontStyle style = FontStyle.Regular)
        {
            return new Font(Family, size, style);
        }

        public static void Apply(Form form)
        {
            form.BackColor = Surface;
            form.ForeColor = Ink;
            form.Font = F(10F);
            form.StartPosition = FormStartPosition.CenterScreen;
        }

        public static GraphicsPath Rounded(Rectangle r, int radius)
        {
            int d = Math.Max(2, Math.Min(radius * 2, Math.Min(r.Width, r.Height)));
            var path = new GraphicsPath();
            path.AddArc(r.X, r.Y, d, d, 180, 90);
            path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        public static void FillRound(Graphics g, Rectangle r, int radius, Color fill, Color? border = null)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (GraphicsPath p = Rounded(r, radius))
            {
                using (var b = new SolidBrush(fill)) g.FillPath(b, p);
                if (border.HasValue)
                    using (var pen = new Pen(border.Value, 1.4f)) g.DrawPath(pen, p);
            }
        }

        public static void StyleButton(Button btn)
        {
            StyleButton(btn, PillKind.Dark);
        }

        public static void StyleButton(Button btn, PillKind kind)
        {
            bool hover = false;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.UseVisualStyleBackColor = false;
            btn.Font = F(9.5F, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;
            btn.MouseEnter += (s, e) => { hover = true; btn.Invalidate(); };
            btn.MouseLeave += (s, e) => { hover = false; btn.Invalidate(); };
            btn.Paint += (s, e) =>
            {
                PillKind k = btn.Tag is PillKind ? (PillKind)btn.Tag : kind;
                Color back, fore;
                Color? border = null;
                switch (k)
                {
                    case PillKind.Lime: back = hover ? Color.FromArgb(193, 216, 76) : Lime; fore = Ink; break;
                    case PillKind.Light: back = hover ? Line : Surface; fore = Ink; break;
                    case PillKind.Danger: back = hover ? Color.FromArgb(254, 232, 232) : White; fore = DangerRed; border = DangerRed; break;
                    case PillKind.Nav: back = hover ? Color.FromArgb(45, 45, 45) : Ink; fore = White; break;
                    case PillKind.NavActive: back = White; fore = Ink; break;
                    default: back = hover ? Color.FromArgb(55, 55, 55) : Ink; fore = White; break;
                }
                e.Graphics.Clear(btn.Parent == null ? Surface : btn.Parent.BackColor);
                var r = new Rectangle(1, 1, btn.Width - 3, btn.Height - 3);
                FillRound(e.Graphics, r, r.Height / 2, back, border);
                TextRenderer.DrawText(e.Graphics, btn.Text, btn.Font, r, btn.Enabled ? fore : Muted,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine);
                if (btn.Focused)
                    using (var pen = new Pen(Olive, 2f))
                    using (GraphicsPath p = Rounded(r, r.Height / 2))
                        e.Graphics.DrawPath(pen, p);
            };
        }

        public static void Move(Control c, Control parent, Rectangle bounds)
        {
            c.Dock = DockStyle.None;
            c.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            c.AutoSize = false;
            c.Parent = parent;
            c.Bounds = bounds;
            c.Visible = true;
        }

        public static void PlaceButton(Control parent, Button b, string text, PillKind kind, int x, int y, int w)
        {
            b.Text = text;
            Move(b, parent, new Rectangle(x, y, w, 40));
            StyleButton(b, kind);
        }

        public static Label Text(Control parent, string text, float size, FontStyle style, Color color, int x, int y)
        {
            var l = new Label { Text = text, Font = F(size, style), ForeColor = color, AutoSize = true, Location = new Point(x, y) };
            parent.Controls.Add(l);
            return l;
        }

        public static int Field(Control parent, string caption, Control input, int x, int y, int w)
        {
            Text(parent, caption, 8.8F, FontStyle.Bold, Muted, x, y);
            var box = new RoundedPanel { BackColor = Surface, Radius = 12, Bounds = new Rectangle(x, y + 20, w, 38) };
            parent.Controls.Add(box);
            input.Font = F(10.5F);
            input.BackColor = Surface;
            input.ForeColor = Ink;

            var txt = input as TextBox;
            var cmb = input as ComboBox;
            int inner = w - 24;
            if (txt != null)
            {
                txt.BorderStyle = BorderStyle.None;
                if (txt.PasswordChar != '\0' || txt.UseSystemPasswordChar) { AddReveal(box, txt); inner -= 46; }
            }
            if (cmb != null) StyleCombo(cmb);
            Move(input, box, new Rectangle(12, 9, inner, 22));
            if (cmb != null) { inner = w - 12; cmb.Bounds = new Rectangle(6, (38 - cmb.Height) / 2, inner, cmb.Height); }
            return y + 68;
        }

        private static void AddReveal(Control box, TextBox txt)
        {
            txt.UseSystemPasswordChar = false;
            txt.PasswordChar = '*';
            var eye = new Label
            {
                Text = "Show", Font = F(8.5F, FontStyle.Bold), ForeColor = Olive, Cursor = Cursors.Hand,
                TextAlign = ContentAlignment.MiddleCenter, Bounds = new Rectangle(box.Width - 54, 7, 46, 24)
            };
            CodeViewer.AttachInput(eye, "Show Password", "UITheme", "AddReveal");
            eye.MouseClick += (s, e) =>
            {
                if (e.Button != MouseButtons.Left) return;
                bool hidden = txt.PasswordChar != '\0';
                txt.PasswordChar = hidden ? '\0' : '*';
                eye.Text = hidden ? "Hide" : "Show";
            };
            box.Controls.Add(eye);
        }

        public static void StyleCombo(ComboBox cmb)
        {
            cmb.FlatStyle = FlatStyle.Flat;
            cmb.DrawMode = DrawMode.OwnerDrawFixed;
            cmb.ItemHeight = 22;
            cmb.DrawItem += (s, e) =>
            {
                bool sel = (e.State & DrawItemState.Selected) != 0 && cmb.DroppedDown;
                using (var b = new SolidBrush(sel ? Lime : Surface)) e.Graphics.FillRectangle(b, e.Bounds);
                if (e.Index >= 0)
                    TextRenderer.DrawText(e.Graphics, cmb.GetItemText(cmb.Items[e.Index]), cmb.Font, e.Bounds, Ink,
                        TextFormatFlags.VerticalCenter | TextFormatFlags.Left);
            };
        }

        public static void StyleDataGridView(DataGridView dgv)
        {
            dgv.BackgroundColor = White;
            dgv.BorderStyle = BorderStyle.None;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgv.ColumnHeadersHeight = 38;
            dgv.RowTemplate.Height = 44;
            dgv.GridColor = Line;
            dgv.EnableHeadersVisualStyles = false;
            dgv.RowHeadersVisible = false;
            dgv.ReadOnly = true;
            dgv.MultiSelect = false;
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToResizeRows = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            var head = dgv.ColumnHeadersDefaultCellStyle;
            head.BackColor = head.SelectionBackColor = Surface;
            head.ForeColor = head.SelectionForeColor = Muted;
            head.Font = F(9F, FontStyle.Bold);

            var cell = dgv.DefaultCellStyle;
            cell.BackColor = White;
            cell.ForeColor = cell.SelectionForeColor = Ink;
            cell.SelectionBackColor = LimeTint;
            cell.Font = F(9.5F);
            cell.Padding = new Padding(6, 0, 6, 0);
            dgv.CellPainting += PaintStatusPill;
            dgv.DataBindingComplete += (s, e) =>
            {
                if (dgv.Columns.Contains("Status")) dgv.Columns["Status"].MinimumWidth = 124;
            };
        }

        public static void FormatBookedColumn(DataGridView dgv)
        {
            if (!dgv.Columns.Contains("CreatedAt")) return;
            var column = dgv.Columns["CreatedAt"];
            column.HeaderText = "Booked";
            column.DefaultCellStyle.Format = "dd MMM yy, h:mm tt";
            column.DefaultCellStyle.NullValue = "Not recorded";
            column.FillWeight = 24;
            column.MinimumWidth = 130;
        }

        private static void PaintStatusPill(object sender, DataGridViewCellPaintingEventArgs e)
        {
            var dgv = (DataGridView)sender;
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
            string column = dgv.Columns[e.ColumnIndex].Name;
            if (column == "TrackingID")
            {
                e.CellStyle.Font = F(10F, FontStyle.Bold);
                return;
            }
            if (column != "Status") return;

            string status = Convert.ToString(e.Value);
            if (string.IsNullOrEmpty(status)) return;
            e.Paint(e.CellBounds, DataGridViewPaintParts.Background | DataGridViewPaintParts.SelectionBackground | DataGridViewPaintParts.Border);

            Color back = Lime, fore = Ink;
            Color? border = null;
            if (status == "Delivered") { back = Ink; fore = White; }
            else if (status == "Bidding Open") { back = White; border = Olive; }
            else if (status == "Bid Placed") { back = Surface; border = Line; }

            using (Font font = F(8.5F, FontStyle.Bold))
            {
                int w = Math.Min(TextRenderer.MeasureText(status, font).Width + 18, e.CellBounds.Width - 8);
                var r = new Rectangle(e.CellBounds.X + 4, e.CellBounds.Y + (e.CellBounds.Height - 26) / 2, w, 26);
                FillRound(e.Graphics, r, 13, back, border);
                TextRenderer.DrawText(e.Graphics, status, font, r, fore,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
            }
            e.Handled = true;
        }

        public static Panel BuildShell(Form form, string role, string user, Button logout, DataGridView dgv, out Panel nav)
        {
            foreach (Control c in form.Controls) c.Visible = false;
            form.FormBorderStyle = FormBorderStyle.Sizable;
            form.MaximizeBox = true;
            form.AutoScroll = false;
            form.ClientSize = new Size(1180, 720);
            form.MinimumSize = form.Size;

            var body = new Panel { Dock = DockStyle.Fill, Padding = new Padding(20), BackColor = Surface };
            nav = new Panel { Dock = DockStyle.Top, Height = 68, BackColor = Ink, Width = 1180 };
            form.Controls.Add(body);
            form.Controls.Add(nav);

            nav.Controls.Add(new BrandPill { Bounds = new Rectangle(20, 15, 156, 38) });
            string who = string.IsNullOrEmpty(user) || user == role ? role : role + ": " + user;
            var badge = new PillLabel
            {
                Text = who, Font = F(8.8F, FontStyle.Bold), Fill = Color.FromArgb(38, 38, 38), ForeColor = White,
                Bounds = new Rectangle(188, 19, 190, 30), AutoEllipsis = true
            };
            nav.Controls.Add(badge);

            PlaceButton(nav, logout, "Log out", PillKind.Lime, 1060, 14, 100);
            logout.Anchor = AnchorStyles.Top | AnchorStyles.Right;

            string[] names = { "All parcels", "Bidding", "Assigned", "Delivered" };
            string[] filters =
            {
                "",
                "Status = 'Bidding Open' OR Status = 'Bid Placed'",
                "Status <> 'Bidding Open' AND Status <> 'Bid Placed' AND Status <> 'Delivered'",
                "Status = 'Delivered'"
            };
            var tabs = new Button[names.Length];
            string current = "";
            Action applyFilter = () =>
            {
                var dt = dgv.DataSource as DataTable;
                if (dt != null && dt.Columns.Contains("Status")) dt.DefaultView.RowFilter = current;
            };
            for (int i = 0; i < names.Length; i++)
            {
                int index = i;
                tabs[i] = new Button { Text = names[i], Tag = i == 0 ? PillKind.NavActive : PillKind.Nav, Bounds = new Rectangle(394 + i * 112, 16, 108, 36) };
                nav.Controls.Add(tabs[i]);
                StyleButton(tabs[i], PillKind.Nav);
                CodeViewer.Attach(tabs[i], "UITheme", "BuildShell");
                tabs[i].Click += (s, e) =>
                {
                    current = filters[index];
                    for (int j = 0; j < tabs.Length; j++)
                    {
                        tabs[j].Tag = j == index ? PillKind.NavActive : PillKind.Nav;
                        tabs[j].Invalidate();
                    }
                    applyFilter();
                };
            }
            dgv.DataSourceChanged += (s, e) => applyFilter();
            return body;
        }

        public static RoundedPanel Card(Control parent, DockStyle dock, int size)
        {
            var card = new RoundedPanel { Dock = dock, BackColor = White, Padding = new Padding(16) };
            if (dock == DockStyle.Right || dock == DockStyle.Left) card.Width = size;
            else card.Height = size;
            parent.Controls.Add(card);
            return card;
        }

        public static Panel Gap(Control parent, DockStyle dock)
        {
            var gap = new Panel { Dock = dock, Width = 16, Height = 16 };
            parent.Controls.Add(gap);
            return gap;
        }

        public static RoundedPanel GridCard(Control parent, DataGridView dgv, string title)
        {
            var card = Card(parent, DockStyle.Fill, 0);
            StyleDataGridView(dgv);
            dgv.Parent = card;
            dgv.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            dgv.Dock = DockStyle.Fill;
            dgv.Visible = true;
            var heading = new Label { Text = title, Dock = DockStyle.Top, Height = 34, Font = F(13F, FontStyle.Bold), AutoEllipsis = true };
            card.Controls.Add(heading);
            dgv.CellClick += (s, e) =>
            {
                if (e.RowIndex < 0 || !dgv.Columns.Contains("TrackingID") || !dgv.Columns.Contains("Address")) return;
                var row = dgv.Rows[e.RowIndex];
                heading.Text = title + "  |  #" + row.Cells["TrackingID"].Value + "  |  To: " + row.Cells["Address"].Value;
            };
            dgv.DataSourceChanged += (s, e) => heading.Text = title;
            return card;
        }

        public static RoundedPanel BuildWorkspace(Form form, string role, string user, Button logout, DataGridView dgv, string gridTitle)
        {
            Panel nav;
            Panel body = BuildShell(form, role, user, logout, dgv, out nav);
            GridCard(body, dgv, gridTitle);
            Gap(body, DockStyle.Right);
            RoundedPanel actions = Card(body, DockStyle.Right, 300);
            actions.AutoScroll = true;
            Gap(body, DockStyle.Top);
            AddStats(body, dgv);
            return actions;
        }

        private static void AddStats(Control parent, DataGridView dgv)
        {
            var row = new TableLayoutPanel { Dock = DockStyle.Top, Height = 96, ColumnCount = 3, RowCount = 1, Margin = Padding.Empty };
            row.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            string[] titles = { "Total parcels", "In progress", "Delivered" };
            var values = new Label[3];
            for (int i = 0; i < 3; i++)
            {
                row.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
                var card = new RoundedPanel
                {
                    BackColor = i == 1 ? Lime : White, Dock = DockStyle.Fill,
                    Margin = new Padding(i == 0 ? 0 : 8, 0, i == 2 ? 0 : 8, 0)
                };
                Text(card, titles[i], 9.5F, FontStyle.Bold, i == 1 ? Ink : Muted, 20, 14);
                values[i] = Text(card, "0", 24F, FontStyle.Bold, Ink, 16, 36);
                row.Controls.Add(card, i, 0);
                CodeViewer.AttachInput(card, titles[i], "UITheme", "AddStats");
                foreach (Control child in card.Controls) CodeViewer.AttachInput(child, titles[i], "UITheme", "AddStats");
            }
            parent.Controls.Add(row);

            dgv.DataSourceChanged += (s, e) =>
            {
                var dt = dgv.DataSource as DataTable;
                if (dt == null) return;
                int delivered = 0;
                if (dt.Columns.Contains("Status"))
                    foreach (DataRow r in dt.Rows)
                        if (Convert.ToString(r["Status"]) == "Delivered") delivered++;
                values[0].Text = dt.Rows.Count.ToString();
                values[1].Text = (dt.Rows.Count - delivered).ToString();
                values[2].Text = delivered.ToString();
            };
        }
    }

    public class RoundedPanel : Panel
    {
        public int Radius = 18;

        public RoundedPanel()
        {
            DoubleBuffered = true;
            ResizeRedraw = true;
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            e.Graphics.Clear(Parent == null ? UITheme.Surface : Parent.BackColor);
            UITheme.FillRound(e.Graphics, new Rectangle(0, 0, Width - 1, Height - 1), Radius, BackColor);
        }
    }

    public class PillLabel : Label
    {
        public Color Fill = UITheme.Lime;

        public PillLabel()
        {
            AutoSize = false;
            TextAlign = ContentAlignment.MiddleCenter;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.Clear(Parent == null ? UITheme.Surface : Parent.BackColor);
            UITheme.FillRound(e.Graphics, new Rectangle(0, 0, Width - 1, Height - 1), Height / 2, Fill);
            TextRenderer.DrawText(e.Graphics, Text, Font, ClientRectangle, ForeColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
        }
    }

    public class BrandPill : Control
    {
        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(Parent == null ? UITheme.Ink : Parent.BackColor);
            UITheme.FillRound(g, new Rectangle(0, 0, Width - 1, Height - 1), 12, UITheme.Lime);
            DrawBox(g, 10, (Height - 22) / 2, 22, UITheme.Ink, UITheme.Lime);
            using (Font f = UITheme.F(11.5F, FontStyle.Bold))
                TextRenderer.DrawText(g, UITheme.BrandName, f, new Rectangle(36, 0, Width - 38, Height), UITheme.Ink,
                    TextFormatFlags.VerticalCenter | TextFormatFlags.Left);
        }

        public static void DrawBox(Graphics g, int x, int y, int s, Color box, Color seam)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            Point[] hex =
            {
                new Point(x + s / 2, y), new Point(x + s, y + s / 4), new Point(x + s, y + s * 3 / 4),
                new Point(x + s / 2, y + s), new Point(x, y + s * 3 / 4), new Point(x, y + s / 4)
            };
            using (var b = new SolidBrush(box)) g.FillPolygon(b, hex);
            using (var pen = new Pen(seam, Math.Max(1.5f, s / 14f)))
            {
                g.DrawLine(pen, x, y + s / 4, x + s / 2, y + s / 2);
                g.DrawLine(pen, x + s / 2, y + s / 2, x + s, y + s / 4);
                g.DrawLine(pen, x + s / 2, y + s / 2, x + s / 2, y + s);
                g.DrawLine(pen, x + s / 4, y + s / 8, x + s * 3 / 4, y + s * 3 / 8);
            }
        }
    }

    public class DeliveryHeroCard : RoundedPanel
    {
        private static readonly string[] Steps = { "Booked", "Bid placed", "Rider assigned", "On the way", "Delivered" };
        private string heading = "No active delivery", code = "", detail = "Book a parcel to see its progress here.", date = "";
        private int stage = -1;

        public DeliveryHeroCard()
        {
            BackColor = UITheme.Lime;
            Radius = 20;
        }

        public void ShowEmpty(string title, string message)
        {
            heading = title; detail = message; code = date = ""; stage = -1;
            Invalidate();
        }

        public void ShowParcel(string trackingId, string route, string status, DateTime? booked)
        {
            heading = status == "Delivered" ? "Delivered parcel" : "Active delivery";
            code = "#" + trackingId;
            detail = route;
            date = booked.HasValue ? "Booked " + booked.Value.ToString("dd MMM yyyy, h:mm tt") : "Booking date not recorded";
            if (status == "Bidding Open") stage = 0;
            else if (status == "Bid Placed") stage = 1;
            else if (status == "Rider Assigned") stage = 2;
            else if (status == "Delivered") stage = 4;
            else stage = 3;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            var right = TextFormatFlags.Right | TextFormatFlags.NoPadding;
            using (Font title = UITheme.F(11F, FontStyle.Bold))
            using (Font big = UITheme.F(28F, FontStyle.Bold))
            using (Font body = UITheme.F(10F))
            using (Font small = UITheme.F(9F, FontStyle.Bold))
            {
                TextRenderer.DrawText(g, heading, title, new Point(26, 18), UITheme.Ink);
                TextRenderer.DrawText(g, code, big, new Point(20, 40), UITheme.Ink);
                TextRenderer.DrawText(g, date, small, new Rectangle(Width / 2, 20, Width / 2 - 28, 22), UITheme.Ink, right);
                TextRenderer.DrawText(g, detail, body, new Rectangle(Width / 3, 58, Width * 2 / 3 - 28, 24), UITheme.Ink,
                    right | TextFormatFlags.EndEllipsis);

                int first = 70, last = Width - 70, y = 128;
                for (int i = 0; i < Steps.Length; i++)
                {
                    int x = first + i * (last - first) / (Steps.Length - 1);
                    if (i < Steps.Length - 1)
                    {
                        int next = first + (i + 1) * (last - first) / (Steps.Length - 1);
                        using (var pen = new Pen(i < stage ? UITheme.Ink : UITheme.Olive, i < stage ? 4f : 3f))
                        {
                            pen.DashStyle = DashStyle.Dot;
                            g.DrawLine(pen, x + 16, y, next - 16, y);
                        }
                    }
                    var dot = new Rectangle(x - 11, y - 11, 22, 22);
                    using (var fill = new SolidBrush(i <= stage ? UITheme.Ink : UITheme.White)) g.FillEllipse(fill, dot);
                    if (i == stage)
                        using (var ring = new Pen(UITheme.White, 4f)) g.DrawEllipse(ring, dot);
                    TextRenderer.DrawText(g, Steps[i], small, new Rectangle(x - 62, y + 18, 124, 22), UITheme.Ink,
                        TextFormatFlags.HorizontalCenter);
                }
            }
        }
    }
}
