using System;
using System.Drawing;
using System.Windows.Forms;
using QuizPortal.Data;

namespace QuizPortal
{
    // App khulte hi logo + loading bar
    public class SplashForm : Form
    {
        readonly Panel _fill;
        readonly System.Windows.Forms.Timer _timer;
        int _pct = 0;

        public SplashForm()
        {
            this.FormBorderStyle = FormBorderStyle.None;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.ShowInTaskbar = false;
            this.ClientSize = new Size(520, 320);
            this.BackColor = Theme.Primary;
            try { this.Icon = Theme.AppIcon; } catch { }

            var bg = new GradientPanel { Dock = DockStyle.Fill };
            Controls.Add(bg);

            var logo = new Label
            {
                Text = "Q",
                AutoSize = false,
                Size = new Size(84, 84),
                Location = new Point((520 - 84) / 2, 52),
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 40f, FontStyle.Bold),
                ForeColor = Theme.Primary,
                BackColor = Color.White
            };
            bg.Controls.Add(logo);
            Theme.Round(logo, 42);

            bg.Controls.Add(new Label
            {
                Text = "Quiz Portal",
                AutoSize = false,
                Size = new Size(520, 50),
                Location = new Point(0, 152),
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 28f, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.Transparent
            });
            bg.Controls.Add(new Label
            {
                Text = "Test your knowledge. Track your progress.",
                AutoSize = false,
                Size = new Size(520, 26),
                Location = new Point(0, 204),
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 10.5f),
                ForeColor = Color.FromArgb(224, 231, 255),
                BackColor = Color.Transparent
            });

            var track = new Panel { Location = new Point(120, 264), Size = new Size(280, 6), BackColor = Color.FromArgb(99, 102, 241) };
            _fill = new Panel { Location = new Point(0, 0), Size = new Size(0, 6), BackColor = Color.White };
            track.Controls.Add(_fill);
            bg.Controls.Add(track);
            Theme.Round(track, 3);

            bg.Controls.Add(new Label
            {
                Text = "Loading...",
                AutoSize = false,
                Size = new Size(520, 20),
                Location = new Point(0, 280),
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 9f),
                ForeColor = Color.FromArgb(199, 210, 254),
                BackColor = Color.Transparent
            });

            Theme.Round(this, 16);

            _timer = new System.Windows.Forms.Timer { Interval = 18 };
            _timer.Tick += (s, e) =>
            {
                _pct += 1;
                _fill.Width = 280 * _pct / 100;
                if (_pct >= 100) { _timer.Stop(); this.Close(); }
            };
            this.Shown += (s, e) => _timer.Start();
            this.FormClosed += (s, e) => _timer.Dispose();
        }
    }
}