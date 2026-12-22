using System;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace QuizPortal.Data
{
    public static class Theme
    {
        // ---------- Colours ----------
        public static readonly Color Primary = Color.FromArgb(79, 70, 229);
        public static readonly Color PrimaryDk = Color.FromArgb(55, 48, 163);
        public static readonly Color Dark = Color.FromArgb(30, 41, 59);
        public static readonly Color Bg = Color.FromArgb(241, 245, 249);
        public static readonly Color Card = Color.White;
        public static readonly Color Danger = Color.FromArgb(239, 68, 68);
        public static readonly Color Success = Color.FromArgb(34, 197, 94);
        public static readonly Color TextDim = Color.FromArgb(100, 116, 139);

        // ---------- Fonts ----------
        public static readonly Font Body = new Font("Segoe UI", 10.5f);
        public static readonly Font Bold = new Font("Segoe UI", 10.5f, FontStyle.Bold);
        public static readonly Font Title = new Font("Segoe UI", 22f, FontStyle.Bold);
        public static readonly Font Heading = new Font("Segoe UI", 14f, FontStyle.Bold);

        // ---------- App icon (code se bana hua, koi .ico file nahi chahiye) ----------
        static Icon _icon;
        public static Icon AppIcon
        {
            get
            {
                if (_icon == null)
                {
                    using (var bmp = new Bitmap(64, 64))
                    using (var g = Graphics.FromImage(bmp))
                    {
                        g.SmoothingMode = SmoothingMode.AntiAlias;
                        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
                        using (var br = new LinearGradientBrush(new Rectangle(0, 0, 64, 64),
                            Color.FromArgb(79, 70, 229), Color.FromArgb(124, 58, 237), 45f))
                            g.FillEllipse(br, 2, 2, 60, 60);
                        using (var f = new Font("Segoe UI", 30f, FontStyle.Bold))
                        using (var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                            g.DrawString("Q", f, Brushes.White, new RectangleF(0, 0, 64, 64), sf);
                        _icon = Icon.FromHandle(bmp.GetHicon());
                    }
                }
                return _icon;
            }
        }

        // ---------- Har form par: Theme.Apply(this); ----------
        public static void Apply(Form f)
        {
            f.BackColor = Bg;
            f.Font = Body;
            f.StartPosition = FormStartPosition.CenterScreen;
            try { f.Icon = AppIcon; } catch { }
            Backdrop(f);
            foreach (Control c in f.Controls) StyleControl(c);
            FadeIn(f);
        }

        // Form ka khoobsurat background: halka gradient + naram gol shapes + dots
        public static void Backdrop(Form f)
        {
            try
            {
                typeof(Control).GetProperty("DoubleBuffered",
                    System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)
                    .SetValue(f, true, null);
            }
            catch { }

            f.Resize += (s, e) => f.Invalidate();
            f.Paint += (s, e) =>
            {
                var r = f.ClientRectangle;
                if (r.Width <= 0 || r.Height <= 0) return;
                var g = e.Graphics;

                using (var br = new LinearGradientBrush(r, Color.FromArgb(249, 250, 255), Color.FromArgb(221, 228, 252), 90f))
                    g.FillRectangle(br, r);

                g.SmoothingMode = SmoothingMode.AntiAlias;

                // bari gol shapes (kone mein)
                using (var b = new SolidBrush(Color.FromArgb(36, 79, 70, 229)))
                    g.FillEllipse(b, r.Right - 300, r.Bottom - 280, 460, 460);
                using (var b = new SolidBrush(Color.FromArgb(34, 124, 58, 237)))
                    g.FillEllipse(b, r.Right - 190, r.Bottom - 150, 280, 280);
                using (var b = new SolidBrush(Color.FromArgb(26, 13, 148, 136)))
                    g.FillEllipse(b, -150, r.Bottom - 330, 320, 320);
                using (var b = new SolidBrush(Color.FromArgb(22, 79, 70, 229)))
                    g.FillEllipse(b, r.Right - 140, -120, 260, 260);

                // chhote dots ka grid (neeche left)
                using (var b = new SolidBrush(Color.FromArgb(95, 148, 163, 184)))
                    for (int row = 0; row < 5; row++)
                        for (int col = 0; col < 8; col++)
                            g.FillEllipse(b, 26 + col * 20, r.Bottom - 130 + row * 20, 4, 4);
            };
        }

        // Form khulte waqt halka fade-in
        public static void FadeIn(Form f)
        {
            f.Opacity = 0;
            f.Shown += (s, e) =>
            {
                var t = new System.Windows.Forms.Timer { Interval = 15 };
                t.Tick += (a, b) =>
                {
                    if (f.IsDisposed || f.Opacity >= 1) { t.Stop(); t.Dispose(); f.Opacity = 1; }
                    else f.Opacity += 0.08;
                };
                t.Start();
            };
        }

        static void StyleControl(Control c)
        {
            if (c is Button b)
            {
                string n = b.Name.ToLower();
                if (n.Contains("delete") || n.Contains("logout"))
                    StyleButton(b, Danger);
                else if (n.Contains("close") || n.Contains("back"))
                    StyleButton(b, Dark);
                else
                    StyleButton(b, Primary);
            }
            else if (c is TextBox t)
            {
                t.BorderStyle = BorderStyle.FixedSingle;
                t.Font = Body;
            }
            else if (c is DataGridView g)
            {
                StyleGrid(g);
            }
            else if (c is LinkLabel ll)
            {
                ll.LinkColor = Primary;
                ll.ActiveLinkColor = PrimaryDk;
            }
            else if (c is Label l && l.Name != "lblWelcome")
            {
                l.ForeColor = Dark;
            }

            foreach (Control child in c.Controls) StyleControl(child);
        }

        public static void StyleButton(Button b, Color color)
        {
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 0;
            b.FlatAppearance.MouseOverBackColor = ControlPaint.Dark(color, 0.1f);
            b.BackColor = color;
            b.ForeColor = Color.White;
            b.Font = Bold;
            b.Cursor = Cursors.Hand;
        }

        public static void StyleGrid(DataGridView g)
        {
            g.BorderStyle = BorderStyle.None;
            g.BackgroundColor = Card;
            g.EnableHeadersVisualStyles = false;
            g.ColumnHeadersDefaultCellStyle.BackColor = Dark;
            g.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            g.ColumnHeadersDefaultCellStyle.Font = Bold;
            g.ColumnHeadersHeight = 38;
            g.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            g.RowHeadersVisible = false;
            g.RowTemplate.Height = 32;
            g.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
            g.DefaultCellStyle.SelectionBackColor = Color.FromArgb(224, 231, 255);
            g.DefaultCellStyle.SelectionForeColor = Dark;
            g.GridColor = Color.FromArgb(226, 232, 240);
            g.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            g.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        // Simple header patti
        public static Panel AddHeader(Form f, string text)
        {
            var p = new GradientPanel { Dock = DockStyle.Top, Height = 70, Angle = 0f };
            var l = new Label
            {
                Text = text,
                ForeColor = Color.White,
                Font = Heading,
                AutoSize = true,
                Location = new Point(24, 20),
                BackColor = Color.Transparent
            };
            p.Controls.Add(l);
            f.Controls.Add(p);
            p.SendToBack();
            return p;
        }

        // Control ke kone gol karta hai
        public static void Round(Control c, int r)
        {
            Action apply = () =>
            {
                if (c.Width <= 0 || c.Height <= 0) return;
                var p = new GraphicsPath();
                int d = r * 2;
                p.AddArc(0, 0, d, d, 180, 90);
                p.AddArc(c.Width - d, 0, d, d, 270, 90);
                p.AddArc(c.Width - d, c.Height - d, d, d, 0, 90);
                p.AddArc(0, c.Height - d, d, d, 90, 90);
                p.CloseFigure();
                c.Region = new Region(p);
            };
            apply();
            c.Resize += (s, e) => apply();
        }

        // White card + halka shadow (form ke beech mein)
        public static Panel AddCard(Form f, int width, int height, int top)
        {
            return AddCardAt(f, (f.ClientSize.Width - width) / 2, top, width, height);
        }

        // White card + shadow, kisi bhi jagah
        public static Panel AddCardAt(Form f, int x, int y, int width, int height)
        {
            var shadow = new Panel { Size = new Size(width, height), BackColor = Color.FromArgb(214, 220, 232), Location = new Point(x, y + 5) };
            var card = new Panel { Size = new Size(width, height), BackColor = Color.White, Location = new Point(x, y) };
            f.Controls.Add(shadow);
            f.Controls.Add(card);
            shadow.BringToFront();
            card.BringToFront();
            Round(shadow, 16);
            Round(card, 16);
            return card;
        }

        public static Label AddLabel(Control parent, string text, Font font, Color color, int x, int y)
        {
            var l = new Label
            {
                Text = text,
                Font = font,
                ForeColor = color,
                AutoSize = true,
                Location = new Point(x, y),
                BackColor = Color.Transparent
            };
            parent.Controls.Add(l);
            return l;
        }

        // Chhota capital label (USERNAME, PASSWORD ...)
        public static Label AddCaption(Control parent, string text, int x, int y)
        {
            return AddLabel(parent, text.ToUpper(), new Font("Segoe UI", 8.5f, FontStyle.Bold), TextDim, x, y);
        }

        // Designer ke purane labels chhupa do (LinkLabel chhor kar)
        public static void HideOldLabels(Form f)
        {
            foreach (Control c in f.Controls)
                if (c is Label && !(c is LinkLabel)) c.Visible = false;
        }

        // Designer ke SAARE purane controls chhupa do (form ko code se dobara banane ke liye)
        public static void HideAllOld(Form f)
        {
            var list = new System.Collections.Generic.List<Control>();
            foreach (Control c in f.Controls) list.Add(c);
            foreach (var c in list) c.Visible = false;
        }

        // ---------- Placeholder (textbox mein halka grey text) ----------
        const int EM_SETCUEBANNER = 0x1501;
        [System.Runtime.InteropServices.DllImport("user32.dll", CharSet = System.Runtime.InteropServices.CharSet.Unicode)]
        static extern IntPtr SendMessage(IntPtr hWnd, int msg, int wParam, string lParam);

        public static void Placeholder(TextBox t, string text)
        {
            Action set = () => { try { SendMessage(t.Handle, EM_SETCUEBANNER, 1, text); } catch { } };
            if (t.IsHandleCreated) set();
            t.HandleCreated += (s, e) => set();
        }

        // Gradient wali bari header (title + subtitle ke saath)
        public static Panel AddGradientHeader(Form f, string title, string subtitle, int height)
        {
            var p = new GradientPanel { Dock = DockStyle.Top, Height = height };

            var t = new Label
            {
                Text = title,
                ForeColor = Color.White,
                AutoSize = true,
                Font = new Font("Segoe UI", 26f, FontStyle.Bold),
                BackColor = Color.Transparent
            };
            var s = new Label
            {
                Text = subtitle,
                ForeColor = Color.FromArgb(224, 231, 255),
                AutoSize = true,
                Font = new Font("Segoe UI", 10f),
                BackColor = Color.Transparent
            };
            p.Controls.Add(t);
            p.Controls.Add(s);

            t.Location = new Point((f.ClientSize.Width - t.PreferredWidth) / 2, 38);
            s.Location = new Point((f.ClientSize.Width - s.PreferredWidth) / 2, 92);

            f.Controls.Add(p);
            p.SendToBack();
            return p;
        }
    }

    // Gradient background wala panel
    public class GradientPanel : Panel
    {
        public Color Color1 = Color.FromArgb(79, 70, 229);
        public Color Color2 = Color.FromArgb(124, 58, 237);
        public float Angle = 35f;

        public GradientPanel() { DoubleBuffered = true; }

        protected override void OnPaint(PaintEventArgs e)
        {
            if (Width <= 0 || Height <= 0) return;
            using (var b = new LinearGradientBrush(ClientRectangle, Color1, Color2, Angle))
            {
                e.Graphics.FillRectangle(b, ClientRectangle);
            }
        }
    }

    // Dashboards aur Results ke shared helpers
    public static class Ui
    {
        // Pass hone ke liye kam az kam kitne percent (poore project mein yehi use hota hai)
        public const int PassPercent = 50;

        static readonly Font StatusFont = new Font("Segoe UI", 10.5f, FontStyle.Bold);

        // SELECT COUNT(*) jaisi query ka number
        public static int Count(string sql, int? userId = null)
        {
            try
            {
                using (var con = Db.Get())
                {
                    con.Open();
                    using (var cmd = new SQLiteCommand(sql, con))
                    {
                        if (userId.HasValue) cmd.Parameters.AddWithValue("@uid", userId.Value);
                        object o = cmd.ExecuteScalar();
                        return (o == null || o == DBNull.Value) ? 0 : Convert.ToInt32(o);
                    }
                }
            }
            catch { return 0; }
        }

        // Results ka table: Student, Score ("8 / 10"), Percentage, Status, Date
        // userId null ho to saare students ke, warna sirf us student ke. limit 0 = saare.
        public static DataTable ResultsTable(int? userId, int limit)
        {
            var dt = new DataTable();
            string sql =
                "SELECT Username AS Student, (Score || ' / ' || Total) AS Score, " +
                "ROUND(Score * 100.0 / NULLIF(Total, 0), 1) AS Percentage, " +
                "CASE WHEN Score * 100.0 / NULLIF(Total, 0) >= " + PassPercent + " THEN 'Pass' ELSE 'Fail' END AS Status, " +
                "TakenOn AS Date FROM Results " +
                (userId.HasValue ? "WHERE UserId = @uid " : "") +
                "ORDER BY Id DESC" + (limit > 0 ? " LIMIT " + limit : "");
            try
            {
                using (var con = Db.Get())
                {
                    con.Open();
                    using (var cmd = new SQLiteCommand(sql, con))
                    {
                        if (userId.HasValue) cmd.Parameters.AddWithValue("@uid", userId.Value);
                        using (var da = new SQLiteDataAdapter(cmd)) da.Fill(dt);
                    }
                }
            }
            catch { }
            return dt;
        }

        // DataSource lagane ke BAAD chalao
        public static void FormatResultsGrid(DataGridView g)
        {
            foreach (string n in new[] { "Score", "Percentage", "Status", "Date" })
                if (g.Columns[n] != null)
                    g.Columns[n].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            if (g.Columns["Percentage"] != null)
                g.Columns["Percentage"].DefaultCellStyle.Format = "0.0\"%\"";
        }

        // Pass hara, Fail laal (sirf ek dafa form banate waqt lagao)
        public static void ColorStatus(DataGridView g)
        {
            g.CellFormatting += (s, e) =>
            {
                if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
                if (g.Columns[e.ColumnIndex].Name != "Status") return;
                e.CellStyle.ForeColor = Convert.ToString(e.Value) == "Pass"
                    ? Color.FromArgb(22, 163, 74) : Theme.Danger;
                e.CellStyle.Font = StatusFont;
            };
        }

        // Sidebar ka button (icon ke saath)
        public static Button NavButton(Control side, string text, int y, bool active, EventHandler onClick, bool danger = false, string icon = null)
        {
            Color fore = active ? Color.White : (danger ? Color.FromArgb(252, 165, 165) : Color.FromArgb(203, 213, 225));
            var b = new Button
            {
                Text = (icon != null ? "  " : "") + text,
                Size = new Size(230, 48),
                Location = new Point(0, y),
                FlatStyle = FlatStyle.Flat,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(icon != null ? 22 : 26, 0, 0, 0),
                Font = new Font("Segoe UI", 11f),
                Cursor = Cursors.Hand,
                BackColor = active ? Theme.Primary : Color.Transparent,
                ForeColor = fore
            };
            if (icon != null)
            {
                b.Image = Icon(icon, fore);
                b.ImageAlign = ContentAlignment.MiddleLeft;
                b.TextImageRelation = TextImageRelation.ImageBeforeText;
            }
            b.FlatAppearance.BorderSize = 0;
            b.FlatAppearance.MouseOverBackColor = active ? Theme.Primary : Color.FromArgb(51, 65, 85);
            if (onClick != null) b.Click += onClick;
            side.Controls.Add(b);
            return b;
        }

        // Stat card (bara number + caption + icon). Number wala Label wapas deta hai.
        public static Label StatCard(Control parent, int x, int y, string caption, Color accent, string icon = null)
        {
            var p = new Panel { Location = new Point(x, y), Size = new Size(220, 110), BackColor = Color.White };
            var bar = new Panel { Dock = DockStyle.Top, Height = 5, BackColor = accent };
            p.Controls.Add(bar);
            var v = new Label
            {
                Text = "0",
                AutoSize = false,
                Size = new Size(150, 46),
                Location = new Point(18, 22),
                Font = new Font("Segoe UI", 26f, FontStyle.Bold),
                ForeColor = accent,
                BackColor = Color.Transparent
            };
            var c = new Label
            {
                Text = caption.ToUpper(),
                AutoSize = true,
                Location = new Point(20, 76),
                Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
                ForeColor = Theme.TextDim,
                BackColor = Color.Transparent
            };
            p.Controls.Add(v);
            p.Controls.Add(c);
            if (icon != null)
            {
                var pb = new PictureBox
                {
                    Image = Icon(icon, accent, 30),
                    Size = new Size(30, 30),
                    Location = new Point(176, 26),
                    BackColor = Color.Transparent
                };
                p.Controls.Add(pb);
            }
            parent.Controls.Add(p);
            Theme.Round(p, 14);
            return v;
        }

        // Number ko 0 se target tak animate karta hai
        public static void CountUp(Label l, int target, string suffix = "")
        {
            var old = l.Tag as System.Windows.Forms.Timer;
            if (old != null) { old.Stop(); old.Dispose(); l.Tag = null; }
            if (target <= 0) { l.Text = "0" + suffix; return; }

            int steps = 20, i = 0;
            var t = new System.Windows.Forms.Timer { Interval = 30 };
            t.Tick += (s, e) =>
            {
                if (l.IsDisposed) { t.Stop(); t.Dispose(); return; }
                i++;
                double k = 1 - Math.Pow(1 - i / (double)steps, 3);
                l.Text = ((int)Math.Round(target * k)).ToString() + suffix;
                if (i >= steps) { t.Stop(); t.Dispose(); l.Tag = null; }
            };
            l.Tag = t;
            t.Start();
        }

        // Grid khali ho to sunder message dikhao
        public static void EmptyState(DataGridView g, string text)
        {
            var l = new Label
            {
                Text = text,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = Theme.TextDim,
                BackColor = Color.White,
                Font = new Font("Segoe UI", 11f),
                Visible = false
            };
            g.Controls.Add(l);
            Action upd = () =>
            {
                l.Visible = g.Rows.Count == 0;
                l.Bounds = new Rectangle(0, g.ColumnHeadersHeight, g.Width, Math.Max(40, g.Height - g.ColumnHeadersHeight));
            };
            g.DataBindingComplete += (s, e) => upd();
            g.DataSourceChanged += (s, e) => upd();
            g.Resize += (s, e) => upd();
            g.RowsAdded += (s, e) => upd();
            g.RowsRemoved += (s, e) => upd();
            upd();
        }

        // Chhote icons (code se bane, koi image file nahi chahiye)
        public static Bitmap Icon(string kind, Color color, int size = 22)
        {
            var bmp = new Bitmap(size, size);
            using (var g = Graphics.FromImage(bmp))
            using (var pen = new Pen(color, 2f) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round })
            using (var br = new SolidBrush(color))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.ScaleTransform(size / 22f, size / 22f);
                switch (kind)
                {
                    case "home":
                        g.DrawLines(pen, new[] { new PointF(3, 11), new PointF(11, 4), new PointF(19, 11) });
                        g.DrawLines(pen, new[] { new PointF(5, 10), new PointF(5, 18), new PointF(17, 18), new PointF(17, 10) });
                        break;
                    case "plus":
                        g.DrawLine(pen, 11, 4, 11, 18);
                        g.DrawLine(pen, 4, 11, 18, 11);
                        break;
                    case "list":
                        for (int i = 0; i < 3; i++)
                        {
                            float yy = 6 + i * 5;
                            g.FillEllipse(br, 3f, yy - 1.5f, 3f, 3f);
                            g.DrawLine(pen, 9, yy, 19, yy);
                        }
                        break;
                    case "chart":
                        g.FillRectangle(br, 4f, 11f, 3.5f, 7f);
                        g.FillRectangle(br, 9.5f, 6f, 3.5f, 12f);
                        g.FillRectangle(br, 15f, 9f, 3.5f, 9f);
                        break;
                    case "trophy":
                        g.DrawArc(pen, 6f, 2f, 10f, 12f, 0, 180);
                        g.DrawLine(pen, 6, 8, 16, 8);
                        g.DrawLine(pen, 11, 14, 11, 17);
                        g.DrawLine(pen, 7, 18, 15, 18);
                        break;
                    case "play":
                        g.FillPolygon(br, new[] { new PointF(6, 4), new PointF(18, 11), new PointF(6, 18) });
                        break;
                    case "key":
                        g.DrawEllipse(pen, 3f, 8f, 8f, 8f);
                        g.DrawLine(pen, 11, 12, 19, 12);
                        g.DrawLine(pen, 16, 12, 16, 15);
                        break;
                    case "logout":
                        g.DrawLines(pen, new[] { new PointF(9, 4), new PointF(4, 4), new PointF(4, 18), new PointF(9, 18) });
                        g.DrawLine(pen, 8, 11, 18, 11);
                        g.DrawLines(pen, new[] { new PointF(14, 7), new PointF(18, 11), new PointF(14, 15) });
                        break;
                    case "users":
                        g.DrawEllipse(pen, 7f, 3f, 8f, 8f);
                        g.DrawArc(pen, 4f, 13f, 14f, 12f, 180, 180);
                        break;
                    case "check":
                        g.DrawLines(pen, new[] { new PointF(4, 12), new PointF(9, 17), new PointF(18, 6) });
                        break;
                    default:
                        g.DrawEllipse(pen, 4f, 4f, 14f, 14f);
                        break;
                }
            }
            return bmp;
        }
    }

    // Chhota slide-in notification (pop-up ki jagah)
    public static class Toast
    {
        public static void Show(Form f, string text, bool error = false)
        {
            if (f == null || f.IsDisposed) return;
            Color col = error ? Theme.Danger : Color.FromArgb(22, 163, 74);

            var p = new Panel { Size = new Size(340, 54), BackColor = Theme.Dark };
            var l = new Label
            {
                Text = text,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10.5f, FontStyle.Bold),
                AutoSize = false,
                Location = new Point(20, 0),
                Size = new Size(312, 54),
                TextAlign = ContentAlignment.MiddleLeft,
                BackColor = Color.Transparent
            };
            var bar = new Panel { Dock = DockStyle.Left, Width = 6, BackColor = col };
            p.Controls.Add(l);
            p.Controls.Add(bar);
            f.Controls.Add(p);
            p.BringToFront();
            Theme.Round(p, 10);

            int targetY = f.ClientSize.Height - 54 - 24;
            p.Location = new Point(f.ClientSize.Width - 340 - 24, f.ClientSize.Height + 4);

            int phase = 0, hold = 0;
            var t = new System.Windows.Forms.Timer { Interval = 15 };
            t.Tick += (s, e) =>
            {
                if (f.IsDisposed) { t.Stop(); t.Dispose(); return; }
                if (phase == 0)
                {
                    p.Top -= 8;
                    if (p.Top <= targetY) { p.Top = targetY; phase = 1; }
                }
                else if (phase == 1)
                {
                    hold += 15;
                    if (hold >= 2200) phase = 2;
                }
                else
                {
                    p.Top += 8;
                    if (p.Top >= f.ClientSize.Height + 4)
                    {
                        t.Stop(); t.Dispose();
                        f.Controls.Remove(p);
                        p.Dispose();
                    }
                }
            };
            t.Start();
        }
    }
}