using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Text;
using System.Windows.Forms;
using QuizPortal.Data;

namespace QuizPortal
{
    public partial class ResultsForm : Form
    {
        DataGridView _grid;
        Label _summary;
        ResultsChart _chart;

        public ResultsForm()
        {
            InitializeComponent();
            Theme.Apply(this);
            Theme.HideAllOld(this);   // purani Designer ke controls (agar hon) chhupa do
            BuildUI();
            LoadData();
        }

        void BuildUI()
        {
            bool admin = Session.Role == "Admin";

            this.MinimumSize = new Size(850, 560);
            this.ClientSize = new Size(1000, 640);
            this.Text = admin ? "All Results" : "My Results";

            Theme.AddHeader(this, admin ? "All Student Results" : "My Results");

            _summary = Theme.AddLabel(this, "", new Font("Segoe UI", 11f, FontStyle.Bold), Theme.Dark, 30, 86);

            _chart = new ResultsChart
            {
                Location = new Point(30, 120),
                Size = new Size(940, 170),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };
            Controls.Add(_chart);
            Theme.Round(_chart, 14);

            _grid = new DataGridView
            {
                Location = new Point(30, 305),
                Size = new Size(940, 275),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                MultiSelect = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect
            };
            Controls.Add(_grid);
            Theme.StyleGrid(_grid);
            Ui.ColorStatus(_grid);
            Ui.EmptyState(_grid, admin ? "No results yet." : "No results yet. Take your first quiz!");

            var close = new Button
            {
                Text = "Close",
                Size = new Size(140, 44),
                Location = new Point(30, 592),
                Anchor = AnchorStyles.Bottom | AnchorStyles.Left
            };
            Theme.StyleButton(close, Theme.Dark);
            Theme.Round(close, 10);
            close.Click += (s, e) => this.Close();
            Controls.Add(close);

            var export = new Button
            {
                Text = "Export CSV",
                Size = new Size(160, 44),
                Location = new Point(185, 592),
                Anchor = AnchorStyles.Bottom | AnchorStyles.Left
            };
            Theme.StyleButton(export, Color.FromArgb(13, 148, 136));
            Theme.Round(export, 10);
            export.Click += (s, e) => ExportCsv();
            Controls.Add(export);
        }

        void ExportCsv()
        {
            var dt = _grid.DataSource as DataTable;
            if (dt == null || dt.Rows.Count == 0)
            {
                Msg.Show("There are no results to export yet.", "Export",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (var sfd = new SaveFileDialog { Filter = "CSV file (*.csv)|*.csv", FileName = "quiz_results.csv" })
            {
                if (sfd.ShowDialog(this) != DialogResult.OK) return;
                try
                {
                    var sb = new StringBuilder();
                    var head = new List<string>();
                    foreach (DataColumn c in dt.Columns) head.Add(Csv(c.ColumnName));
                    sb.AppendLine(string.Join(",", head));
                    foreach (DataRow r in dt.Rows)
                    {
                        var cells = new List<string>();
                        foreach (DataColumn c in dt.Columns) cells.Add(Csv(Convert.ToString(r[c])));
                        sb.AppendLine(string.Join(",", cells));
                    }
                    File.WriteAllText(sfd.FileName, sb.ToString(), new UTF8Encoding(true));
                    Toast.Show(this, "Results exported successfully");
                }
                catch (Exception ex)
                {
                    Msg.Show("Could not export: " + ex.Message, "Export Failed",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        static string Csv(string s)
        {
            if (s == null) s = "";
            if (s.Contains(",") || s.Contains("\"") || s.Contains("\n"))
                return "\"" + s.Replace("\"", "\"\"") + "\"";
            return s;
        }

        void LoadData()
        {
            bool admin = Session.Role == "Admin";
            DataTable dt = Ui.ResultsTable(admin ? (int?)null : Session.UserId, 0);

            _grid.DataSource = dt;
            Ui.FormatResultsGrid(_grid);
            if (!admin && _grid.Columns["Student"] != null) _grid.Columns["Student"].Visible = false;

            int pass = 0, fail = 0, valid = 0;
            double sum = 0, best = 0;
            var scores = new List<double>();   // newest pehle
            foreach (DataRow row in dt.Rows)
            {
                if (Convert.ToString(row["Status"]) == "Pass") pass++; else fail++;
                if (row["Percentage"] == DBNull.Value) continue;
                double p = Convert.ToDouble(row["Percentage"]);
                sum += p; valid++;
                if (p > best) best = p;
                scores.Add(p);
            }
            double avg = valid == 0 ? 0 : sum / valid;

            // Chart: aakhri 10 attempts, purane se naye
            var last = scores.Count > 10 ? scores.GetRange(0, 10) : scores;
            last = new List<double>(last);
            last.Reverse();
            _chart.Pass = pass;
            _chart.Fail = fail;
            _chart.Scores = last;
            _chart.Invalidate();

            if (dt.Rows.Count == 0)
                _summary.Text = "No results yet.";
            else if (admin)
                _summary.Text = "Total attempts: " + dt.Rows.Count + "     |     Average score: " + avg.ToString("0.0") + "%";
            else
                _summary.Text = "Attempts: " + dt.Rows.Count + "     |     Best: " + best.ToString("0.0") + "%     |     Average: " + avg.ToString("0.0") + "%";
        }

        // ---- Purani Designer file ke event names (ab kuch nahi karte) ----
        private void btnClose_Click(object sender, EventArgs e) { this.Close(); }
        private void ResultsForm_Load(object sender, EventArgs e) { }
    }

    // Pass/Fail donut + recent scores bar chart (built-in drawing, koi extra reference nahi)
    class ResultsChart : Panel
    {
        public int Pass, Fail;
        public List<double> Scores = new List<double>();
        static readonly Color Green = Color.FromArgb(22, 163, 74);

        public ResultsChart()
        {
            DoubleBuffered = true;
            ResizeRedraw = true;
            BackColor = Color.White;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            int pad = 16;
            int d = Height - 2 * pad;
            if (d < 60) return;

            // ---- Donut ----
            int pw = 20;
            var ring = new Rectangle(pad + pw / 2, pad + pw / 2, d - pw, d - pw);
            int total = Pass + Fail;
            using (var bg = new Pen(Color.FromArgb(226, 232, 240), pw)) g.DrawEllipse(bg, ring);
            if (total > 0)
            {
                float passAngle = 360f * Pass / total;
                if (Pass > 0)
                    using (var p = new Pen(Green, pw))
                        g.DrawArc(p, ring, -90, Pass == total ? 359.9f : passAngle);
                if (Fail > 0)
                    using (var p = new Pen(Theme.Danger, pw))
                        g.DrawArc(p, ring, -90 + passAngle, Fail == total ? 359.9f : 360f - passAngle);
            }
            string center = total == 0 ? "-" : (100.0 * Pass / total).ToString("0") + "%";
            using (var f = new Font("Segoe UI", 16f, FontStyle.Bold))
            using (var br = new SolidBrush(Theme.Dark))
            using (var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                g.DrawString(center, f, br, new RectangleF(pad, pad, d, d), sf);

            // ---- Legend ----
            int lx = pad + d + 20;
            DrawLegend(g, lx, pad + d / 2 - 32, Green, "Passed", Pass);
            DrawLegend(g, lx, pad + d / 2 + 4, Theme.Danger, "Failed", Fail);

            // ---- Bars ----
            int bx = lx + 140;
            int bw = Width - bx - pad;
            using (var f = new Font("Segoe UI", 10f, FontStyle.Bold))
            using (var br = new SolidBrush(Theme.TextDim))
                g.DrawString("RECENT ATTEMPTS (%)", f, br, bx, pad);

            if (Scores.Count == 0 || bw < 80)
            {
                using (var f = new Font("Segoe UI", 10.5f))
                using (var br = new SolidBrush(Theme.TextDim))
                    g.DrawString("No attempts yet", f, br, bx, pad + 40);
                return;
            }

            int top = pad + 34;
            int baseY = Height - pad - 18;
            int ah = baseY - top;
            int n = Scores.Count;
            float slot = bw / (float)n;
            float barW = Math.Min(40f, slot * 0.6f);

            using (var line = new Pen(Color.FromArgb(226, 232, 240), 1))
                g.DrawLine(line, bx, baseY, bx + bw, baseY);

            using (var f = new Font("Segoe UI", 8.5f))
            using (var tb = new SolidBrush(Theme.Dark))
            using (var lb = new SolidBrush(Theme.TextDim))
            using (var sf = new StringFormat { Alignment = StringAlignment.Center })
            {
                for (int i = 0; i < n; i++)
                {
                    double s = Math.Max(0, Math.Min(100, Scores[i]));
                    float h = (float)(ah * s / 100.0);
                    float x = bx + slot * i + (slot - barW) / 2;
                    Color c = Scores[i] >= Ui.PassPercent ? Green : Theme.Danger;
                    using (var b = new SolidBrush(c))
                        g.FillRectangle(b, x, baseY - h, barW, h);
                    g.DrawString(Scores[i].ToString("0"), f, tb, x + barW / 2, baseY - h - 16, sf);
                    g.DrawString("#" + (i + 1), f, lb, x + barW / 2, baseY + 3, sf);
                }
            }
        }

        void DrawLegend(Graphics g, int x, int y, Color c, string label, int n)
        {
            using (var b = new SolidBrush(c)) g.FillRectangle(b, x, y + 4, 14, 14);
            using (var f = new Font("Segoe UI", 10.5f))
            using (var tb = new SolidBrush(Theme.Dark))
                g.DrawString(label + ":  " + n, f, tb, x + 22, y);
        }
    }
}