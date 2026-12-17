using System;
using System.Collections;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace ParcelDeliveryAndTrackingSystem
{
    public static class UITheme
    {
                public static Color BgCanvas = Color.FromArgb(11, 17, 32);
        public static Color CardSurface = Color.FromArgb(23, 32, 51);
        public static Color InputSurface = Color.FromArgb(30, 41, 59);
        public static Color ShadowColor = Color.FromArgb(7, 11, 22);
        public static Color BorderNormal = Color.FromArgb(51, 65, 85);
        public static Color SkyDeep = Color.FromArgb(2, 132, 199);
        public static Color SkyPrimary = Color.FromArgb(14, 165, 233);
        public static Color SkyHover = Color.FromArgb(56, 189, 248);
        public static Color SkySoft = Color.FromArgb(24, 48, 74);
        public static Color TextPrimary = Color.FromArgb(248, 250, 252);
        public static Color TextSecondary = Color.FromArgb(148, 163, 184);

        public static void Apply(Form form)
        {
            form.BackColor = BgCanvas;
            form.ForeColor = TextPrimary;
            form.Font = new Font("Segoe UI", 10F, FontStyle.Regular);

            StyleControls(form.Controls);

            if (form.Name != "Form1" && form.Name != "SignUpForm")
            {
                AddDashboardKPICards(form);
            }
        }

        private static void AddDashboardKPICards(Form form)
        {
            DataGridView targetDgv = null;
            foreach (Control c in form.Controls)
            {
                if (c is DataGridView dgv)
                {
                    targetDgv = dgv;
                    break;
                }
            }

            if (targetDgv == null || form.Controls.ContainsKey("pnlKPIContainer")) return;

            int shift = 74;
            targetDgv.Top += shift;
            if (targetDgv.Height > shift + 80)
                targetDgv.Height -= shift;

            Panel kpiContainer = new Panel();
            kpiContainer.Name = "pnlKPIContainer";
            kpiContainer.BackColor = Color.Transparent;
            kpiContainer.Location = new Point(targetDgv.Left, targetDgv.Top - shift + 4);
            kpiContainer.Size = new Size(targetDgv.Width, 62);

            int cardWidth = (kpiContainer.Width - 24) / 3;
            Label lblTotal = CreateStatCard(kpiContainer, "TOTAL PARCELS", "0", SkyPrimary, 0, cardWidth);
            Label lblActive = CreateStatCard(kpiContainer, "IN PROGRESS", "0", Color.FromArgb(245, 158, 11), cardWidth + 12, cardWidth);
            Label lblDelivered = CreateStatCard(kpiContainer, "DELIVERED", "0", Color.FromArgb(34, 197, 94), (cardWidth + 12) * 2, cardWidth);

            targetDgv.DataSourceChanged += (s, e) =>
            {
                if (targetDgv.DataSource is DataTable dt)
                {
                    int total = dt.Rows.Count;
                    int delivered = 0;
                    foreach (DataRow row in dt.Rows)
                    {
                        if (dt.Columns.Contains("Status") && row["Status"].ToString().ToLower().Contains("deliver"))
                            delivered++;
                    }
                    lblTotal.Text = total.ToString();
                    lblDelivered.Text = delivered.ToString();
                    lblActive.Text = (total - delivered).ToString();
                }
            };

            form.Controls.Add(kpiContainer);
        }

        private static Label CreateStatCard(Panel parent, string title, string initialVal, Color accentColor, int x, int width)
        {
            Panel box = new Panel();
            box.Location = new Point(x, 0);
            box.Size = new Size(width, 58);
            box.BackColor = CardSurface;

            box.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                Rectangle rect = new Rectangle(0, 0, box.Width - 1, box.Height - 1);
                using (GraphicsPath path = GetRoundedPath(rect, 12))
                using (Pen pen = new Pen(BorderNormal, 1f))
                {
                    box.Region = new Region(path);
                    e.Graphics.DrawPath(pen, path);
                }
                using (SolidBrush bar = new SolidBrush(accentColor))
                {
                    e.Graphics.FillRectangle(bar, 0, 0, 5, box.Height);
                }
            };

            Label lblCap = new Label();
            lblCap.Text = title;
            lblCap.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            lblCap.ForeColor = TextSecondary;
            lblCap.Location = new Point(14, 8);
            lblCap.AutoSize = true;

            Label lblVal = new Label();
            lblVal.Text = initialVal;
            lblVal.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblVal.ForeColor = TextPrimary;
            lblVal.Location = new Point(13, 25);
            lblVal.AutoSize = true;

            box.Controls.Add(lblCap);
            box.Controls.Add(lblVal);
            parent.Controls.Add(box);
            return lblVal;
        }

        private static void StyleControls(Control.ControlCollection controls)
        {
            foreach (Control c in new ArrayList(controls))
            {
                if (c is Panel pnl)
                {
                    if (pnl.Dock == DockStyle.Top)
                    {
                        pnl.Paint += (s, e) =>
                        {
                            using (LinearGradientBrush brush = new LinearGradientBrush(
                                pnl.ClientRectangle, SkyDeep, SkyPrimary, LinearGradientMode.Horizontal))
                            {
                                e.Graphics.FillRectangle(brush, pnl.ClientRectangle);
                            }
                        };
                    }
                    else if (!pnl.Name.StartsWith("pnl") && !pnl.Name.StartsWith("wrap_"))
                    {
                        pnl.BackColor = CardSurface;
                    }
                }
                else if (c is Label lbl)
                {
                    if (lbl.Parent is Panel p && p.Dock == DockStyle.Top)
                        lbl.ForeColor = Color.White;
                    else
                    {
                        lbl.ForeColor = TextSecondary;
                        lbl.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
                    }
                }
                else if (c is TextBox txt)
                {
                    StyleModernTextBox(txt);
                }
                else if (c is ComboBox cmb)
                {
                    cmb.BackColor = InputSurface;
                    cmb.ForeColor = TextPrimary;
                    cmb.FlatStyle = FlatStyle.Flat;
                }
                else if (c is Button btn)
                {
                    StyleButton(btn);
                }
                else if (c is DataGridView dgv)
                {
                    StyleDataGridView(dgv);
                }

                if (c.HasChildren && !(c is TextBox))
                {
                    StyleControls(c.Controls);
                }
            }
        }

        private static void StyleModernTextBox(TextBox txt)
        {
            Control parent = txt.Parent;
            if (parent == null || parent.Name.StartsWith("wrap_")) return;

            txt.BorderStyle = BorderStyle.None;
            txt.BackColor = InputSurface;
            txt.ForeColor = TextPrimary;
            txt.Font = new Font("Segoe UI", 11F);

            Panel wrapper = new Panel();
            wrapper.Name = "wrap_" + txt.Name;
            wrapper.Location = new Point(txt.Left, txt.Top - 2);
            wrapper.Size = new Size(txt.Width, txt.Height + 10);
            wrapper.BackColor = txt.BackColor;

            wrapper.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                Rectangle rect = new Rectangle(0, 0, wrapper.Width - 1, wrapper.Height - 1);

                using (GraphicsPath path = GetRoundedPath(rect, 8))
                using (Pen pen = new Pen(BorderNormal, 1.2f))
                {
                    wrapper.Region = new Region(path);
                    e.Graphics.DrawPath(pen, path);
                }
            };

            txt.Location = new Point(10, 5);
            txt.Width = wrapper.Width - 20;
            wrapper.Controls.Add(txt);

            if (txt.PasswordChar == '*')
            {
                txt.Width -= 34;
                Label btnEye = new Label();
                btnEye.Text = "👁";
                btnEye.Font = new Font("Segoe UI", 10F);
                btnEye.ForeColor = TextSecondary;
                btnEye.BackColor = Color.Transparent;
                btnEye.Size = new Size(28, wrapper.Height - 4);
                btnEye.Location = new Point(wrapper.Width - 32, 3);
                btnEye.TextAlign = ContentAlignment.MiddleCenter;
                btnEye.Cursor = Cursors.Hand;

                bool visible = false;
                btnEye.Click += (s, e) =>
                {
                    visible = !visible;
                    txt.PasswordChar = visible ? '\0' : '*';
                    btnEye.ForeColor = visible ? TextPrimary : TextSecondary;
                };
                wrapper.Controls.Add(btnEye);
            }

            parent.Controls.Add(wrapper);
        }

        public static void StyleButton(Button btn)
        {
            string txt = btn.Text.ToUpper();
            bool isDanger = txt.Contains("DELETE") || txt.Contains("REJECT") || txt.Contains("LOGOUT") || txt.Contains("BACK");
            bool isSecondary = txt.Contains("TRACK") || (txt.Contains("SIGN UP") && txt.Contains("CREATE"));

            btn.FlatStyle = FlatStyle.Flat;
            
btn.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;
            Color mainColor = isDanger ? Color.FromArgb(220, 38, 38) : SkyPrimary;
            Color hoverColor = isDanger ? Color.FromArgb(185, 28, 28) : SkyHover;
            if (isSecondary)
            {
                btn.BackColor = CardSurface;
                btn.ForeColor = mainColor;
                btn.FlatAppearance.BorderSize = 0;
                btn.MouseEnter += (s, e) => btn.BackColor = SkySoft;
                btn.MouseLeave += (s, e) => btn.BackColor = CardSurface;
            }
            else
            {
                btn.BackColor = mainColor;
                btn.ForeColor = Color.White;
                btn.FlatAppearance.BorderSize = 0;
                btn.MouseEnter += (s, e) => btn.BackColor = hoverColor;
                btn.MouseLeave += (s, e) => btn.BackColor = mainColor;
            }
            btn.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                Rectangle rect = new Rectangle(0, 0, btn.Width, btn.Height);
                using (GraphicsPath path = GetRoundedPath(rect, 10))
                {
                    btn.Region = new Region(path);
                    if (isSecondary)
                    {
                        using (Pen pen = new Pen(mainColor, 1.5f))
                        {
                            e.Graphics.DrawPath(pen, path);
                        }
                    }
                }
            };
        }
        public static void StyleDataGridView(DataGridView dgv)
        {
            dgv.BackgroundColor = CardSurface;
            dgv.BorderStyle = BorderStyle.None;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.GridColor = BorderNormal;
            dgv.EnableHeadersVisualStyles = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.RowHeadersVisible = false;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = SkyPrimary;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgv.ColumnHeadersHeight = 42;
            dgv.DefaultCellStyle.BackColor = CardSurface;
            dgv.DefaultCellStyle.ForeColor = TextPrimary;
            dgv.DefaultCellStyle.SelectionBackColor = SkySoft;
            dgv.DefaultCellStyle.SelectionForeColor = SkyHover;
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(29, 40, 62);
            dgv.RowTemplate.Height = 36;
        }
        private static GraphicsPath GetRoundedPath(Rectangle rect, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            path.AddArc(rect.X, rect.Y, radius, radius, 180, 90);
            path.AddArc(rect.Right - radius, rect.Y, radius, radius, 270, 90);
            path.AddArc(rect.Right - radius, rect.Bottom - radius, radius, radius, 0, 90);
            path.AddArc(rect.X, rect.Bottom - radius, radius, radius, 90, 90);
            path.CloseAllFigures();
            return path;
        }
    }
}