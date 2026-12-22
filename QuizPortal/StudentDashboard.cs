using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using QuizPortal.Data;

namespace QuizPortal
{
    public partial class StudentDashboard : Form
    {
        Label _vTaken, _vBest, _vLast;
        DataGridView _recent;

        public StudentDashboard()
        {
            InitializeComponent();
            Theme.Apply(this);
            BuildUI();
            RefreshStats();
        }

        void BuildUI()
        {
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.ClientSize = new Size(1000, 620);
            this.Text = "Student Dashboard";

            Theme.HideAllOld(this);

            // ---- Sidebar ----
            var side = new GradientPanel { Dock = DockStyle.Left, Width = 230, Color1 = Color.FromArgb(30, 41, 59), Color2 = Color.FromArgb(49, 46, 129), Angle = 90f };
            Controls.Add(side);
            Theme.AddLabel(side, "Quiz Portal", new Font("Segoe UI", 18f, FontStyle.Bold), Color.White, 24, 28);
            Theme.AddLabel(side, "Student Panel", new Font("Segoe UI", 9.5f), Color.FromArgb(148, 163, 184), 26, 64);

            Ui.NavButton(side, "Dashboard", 120, true, null, false, "home");
            Ui.NavButton(side, "Start Quiz", 172, false, btnStartQuiz_Click, false, "play");
            Ui.NavButton(side, "My Results", 224, false, btnHistory_Click, false, "chart");
            Ui.NavButton(side, "Leaderboard", 276, false, btnLeaderboard_Click, false, "trophy");
            Ui.NavButton(side, "Change Password", 328, false, btnPassword_Click, false, "key");
            Ui.NavButton(side, "Logout", ClientSize.Height - 70, false, btnLogout_Click, true, "logout");

            // ---- Content ----
            Theme.AddLabel(this, "My Dashboard", new Font("Segoe UI", 22f, FontStyle.Bold), Theme.Dark, 260, 24);
            Theme.AddLabel(this, "Welcome, " + Session.FullName, new Font("Segoe UI", 11f), Theme.TextDim, 263, 66);

            _vTaken = Ui.StatCard(this, 260, 110, "Quizzes Taken", Theme.Primary, "list");
            _vBest = Ui.StatCard(this, 505, 110, "Best Score", Color.FromArgb(13, 148, 136), "trophy");
            _vLast = Ui.StatCard(this, 750, 110, "Last Result", Color.FromArgb(124, 58, 237), "check");

            Theme.AddCaption(this, "My recent results", 262, 262);
            _recent = new DataGridView
            {
                Location = new Point(260, 288),
                Size = new Size(710, 300),
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false
            };
            Controls.Add(_recent);
            Theme.StyleGrid(_recent);
            Ui.ColorStatus(_recent);
            Ui.EmptyState(_recent, "No results yet. Click \"Start Quiz\" to take your first quiz!");
        }

        void RefreshStats()
        {
            DataTable all = Ui.ResultsTable(Session.UserId, 0);
            Ui.CountUp(_vTaken, all.Rows.Count);

            double best = -1;
            foreach (DataRow row in all.Rows)
            {
                if (row["Percentage"] == DBNull.Value) continue;
                double p = Convert.ToDouble(row["Percentage"]);
                if (p > best) best = p;
            }
            if (best < 0) { _vBest.Text = "-"; }
            else Ui.CountUp(_vBest, (int)Math.Round(best), "%");

            if (all.Rows.Count == 0)
            {
                _vLast.Text = "-";
                _vLast.ForeColor = Theme.TextDim;
            }
            else
            {
                string st = Convert.ToString(all.Rows[0]["Status"]);
                _vLast.Text = st;
                _vLast.ForeColor = st == "Pass" ? Color.FromArgb(22, 163, 74) : Theme.Danger;
            }

            _recent.DataSource = Ui.ResultsTable(Session.UserId, 6);
            Ui.FormatResultsGrid(_recent);
            if (_recent.Columns["Student"] != null) _recent.Columns["Student"].Visible = false;
        }

        void OpenDialog(Form f)
        {
            using (f) { f.ShowDialog(this); }
            RefreshStats();
        }

        private void btnStartQuiz_Click(object sender, EventArgs e) { OpenDialog(new QuizForm()); }
        private void btnHistory_Click(object sender, EventArgs e) { OpenDialog(new ResultsForm()); }
        private void btnLeaderboard_Click(object sender, EventArgs e) { OpenDialog(new LeaderboardForm()); }
        private void btnPassword_Click(object sender, EventArgs e) { OpenDialog(new ChangePasswordForm()); }
        private void btnLogout_Click(object sender, EventArgs e) { this.Close(); }
    }
}