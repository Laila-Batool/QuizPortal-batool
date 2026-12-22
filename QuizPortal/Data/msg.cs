using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace QuizPortal.Data
{
    // MessageBox ki jagah: Msg.Show(...) -- signature bilkul MessageBox jaisi hai,
    // isliye sirf "MessageBox.Show" ko "Msg.Show" se badalna kaafi hai.
    public static class Msg
    {
        public static DialogResult Show(string text)
        {
            return Show(text, "Quiz Portal", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public static DialogResult Show(string text, string caption)
        {
            return Show(text, caption, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public static DialogResult Show(string text, string caption, MessageBoxButtons buttons)
        {
            return Show(text, caption, buttons, MessageBoxIcon.None);
        }

        public static DialogResult Show(string text, string caption, MessageBoxButtons buttons, MessageBoxIcon icon)
        {
            using (var d = new MsgDialog(text, caption, buttons, icon))
            {
                var owner = Form.ActiveForm;
                return owner != null ? d.ShowDialog(owner) : d.ShowDialog();
            }
        }
    }

    class MsgDialog : Form
    {
        enum Kind { Info, Success, Warning, Error, Question }

        [DllImport("user32.dll")] static extern bool ReleaseCapture();
        [DllImport("user32.dll")] static extern IntPtr SendMessage(IntPtr hWnd, int msg, int wParam, int lParam);

        readonly Kind _kind;
        readonly Color _col;
        const int W = 440;

        public MsgDialog(string text, string caption, MessageBoxButtons buttons, MessageBoxIcon icon)
        {
            string cap = caption ?? "";
            text = text ?? "";

            bool success = icon == MessageBoxIcon.Information &&
                (cap.StartsWith("Success") || cap.StartsWith("Saved") || cap.StartsWith("Deleted"));

            if (success) { _kind = Kind.Success; _col = Color.FromArgb(22, 163, 74); }
            else if (icon == MessageBoxIcon.Error) { _kind = Kind.Error; _col = Theme.Danger; }
            else if (icon == MessageBoxIcon.Warning) { _kind = Kind.Warning; _col = Color.FromArgb(245, 158, 11); }
            else if (icon == MessageBoxIcon.Question) { _kind = Kind.Question; _col = Theme.Primary; }
            else { _kind = Kind.Info; _col = Theme.Primary; }

            this.FormBorderStyle = FormBorderStyle.None;
            this.ShowInTaskbar = false;
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.White;
            this.AutoScaleMode = AutoScaleMode.None;
            this.DoubleBuffered = true;
            try { this.Icon = Theme.AppIcon; } catch { }

            // ---- Text ka size naap kar layout ----
            Font titleFont = new Font("Segoe UI", 13f, FontStyle.Bold);
            Font msgFont = new Font("Segoe UI", 10.5f);
            Size ms = TextRenderer.MeasureText(text, msgFont, new Size(320, 0), TextFormatFlags.WordBreak);
            int msgH = Math.Max(22, ms.Height + 4);

            int contentBottom = Math.Max(32 + 56, 66 + msgH);
            int btnY = contentBottom + 28;
            int H = btnY + 40 + 24;
            this.ClientSize = new Size(W, H);

            // ---- Upar rang ki patti ----
            var accent = new Panel { Dock = DockStyle.Top, Height = 6, BackColor = _col };
            Controls.Add(accent);

            // ---- Icon ----
            var ic = new Panel { Location = new Point(28, 32), Size = new Size(56, 56), BackColor = Color.White };
            ic.Paint += DrawIcon;
            Controls.Add(ic);

            // ---- Title + message ----
            var title = new Label
            {
                Text = cap,
                Font = titleFont,
                ForeColor = Theme.Dark,
                AutoSize = false,
                Size = new Size(320, 28),
                Location = new Point(100, 32),
                BackColor = Color.White
            };
            var msg = new Label
            {
                Text = text,
                Font = msgFont,
                ForeColor = Theme.TextDim,
                AutoSize = false,
                Size = new Size(320, msgH),
                Location = new Point(100, 66),
                BackColor = Color.White
            };
            Controls.Add(title);
            Controls.Add(msg);

            // ---- Buttons ----
            var list = new System.Collections.Generic.List<Tuple<string, DialogResult, bool>>();
            switch (buttons)
            {
                case MessageBoxButtons.OKCancel:
                    list.Add(Tuple.Create("Cancel", DialogResult.Cancel, false));
                    list.Add(Tuple.Create("OK", DialogResult.OK, true));
                    break;
                case MessageBoxButtons.YesNo:
                    list.Add(Tuple.Create("No", DialogResult.No, false));
                    list.Add(Tuple.Create("Yes", DialogResult.Yes, true));
                    break;
                case MessageBoxButtons.YesNoCancel:
                    list.Add(Tuple.Create("Cancel", DialogResult.Cancel, false));
                    list.Add(Tuple.Create("No", DialogResult.No, false));
                    list.Add(Tuple.Create("Yes", DialogResult.Yes, true));
                    break;
                case MessageBoxButtons.RetryCancel:
                    list.Add(Tuple.Create("Cancel", DialogResult.Cancel, false));
                    list.Add(Tuple.Create("Retry", DialogResult.Retry, true));
                    break;
                default:
                    list.Add(Tuple.Create("OK", DialogResult.OK, true));
                    break;
            }

            int bw = 104, gap = 10;
            int x = W - 28 - bw;
            for (int i = list.Count - 1; i >= 0; i--)
            {
                var item = list[i];
                var b = new Button
                {
                    Text = item.Item1,
                    DialogResult = item.Item2,
                    Size = new Size(bw, 40),
                    Location = new Point(x, btnY),
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI", 10.5f, FontStyle.Bold),
                    Cursor = Cursors.Hand,
                    BackColor = item.Item3 ? _col : Color.FromArgb(226, 232, 240),
                    ForeColor = item.Item3 ? Color.White : Theme.Dark
                };
                b.FlatAppearance.BorderSize = 0;
                b.FlatAppearance.MouseOverBackColor = item.Item3
                    ? ControlPaint.Dark(_col, 0.1f) : Color.FromArgb(203, 213, 225);
                Theme.Round(b, 10);
                Controls.Add(b);

                if (item.Item3) this.AcceptButton = b;                       // Enter
                if (item.Item2 == DialogResult.No || item.Item2 == DialogResult.Cancel)
                    this.CancelButton = b;                                   // Esc
                x -= bw + gap;
            }
            if (this.CancelButton == null && this.AcceptButton != null)
                this.CancelButton = this.AcceptButton as IButtonControl;     // sirf OK ho to Esc bhi band kare

            // ---- Dragging (borderless hai, isliye) ----
            foreach (Control c in new Control[] { this, accent, ic, title, msg })
                c.MouseDown += Drag;

            Theme.Round(this, 14);
            Theme.FadeIn(this);
        }

        void Drag(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left) return;
            ReleaseCapture();
            SendMessage(this.Handle, 0xA1, 0x2, 0);   // WM_NCLBUTTONDOWN, HTCAPTION
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (var path = RoundPath(new Rectangle(0, 0, Width - 1, Height - 1), 14))
            using (var pen = new Pen(Color.FromArgb(203, 213, 225), 2))
                e.Graphics.DrawPath(pen, path);
        }

        static GraphicsPath RoundPath(Rectangle r, int radius)
        {
            var p = new GraphicsPath();
            int d = radius * 2;
            p.AddArc(r.X, r.Y, d, d, 180, 90);
            p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }

        // Gol icon: andar tick / cross / ! / ? / i (code se bana hua)
        void DrawIcon(object sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            using (var bg = new SolidBrush(Color.FromArgb(40, _col)))
                g.FillEllipse(bg, 0, 0, 55, 55);
            using (var fill = new SolidBrush(_col))
                g.FillEllipse(fill, 6, 6, 43, 43);

            using (var pen = new Pen(Color.White, 4f) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round })
            using (var wb = new SolidBrush(Color.White))
            {
                switch (_kind)
                {
                    case Kind.Success:
                        g.DrawLines(pen, new[] { new PointF(16, 28), new PointF(25, 37), new PointF(40, 19) });
                        break;
                    case Kind.Error:
                        g.DrawLine(pen, 19, 19, 36, 36);
                        g.DrawLine(pen, 36, 19, 19, 36);
                        break;
                    case Kind.Warning:
                        g.DrawLine(pen, 27.5f, 15, 27.5f, 30);
                        g.FillEllipse(wb, 24.5f, 34, 6, 6);
                        break;
                    case Kind.Question:
                        using (var f = new Font("Segoe UI", 22f, FontStyle.Bold))
                        using (var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                            g.DrawString("?", f, wb, new RectangleF(6, 6, 43, 43), sf);
                        break;
                    default:   // Info
                        g.FillEllipse(wb, 24.5f, 15, 6, 6);
                        g.DrawLine(pen, 27.5f, 25, 27.5f, 40);
                        break;
                }
            }
        }
    }
}