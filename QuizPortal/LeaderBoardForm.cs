using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Drawing;
using System.Windows.Forms;
using QuizPortal.Data;

namespace QuizPortal
{
    // Top 10 students (best score ke hisaab se)
    public class LeaderboardForm : Form
    {
        class Row
        {
            public int UserId;
            public string Name;
            public double Best;
            public int Attempts;
        }

        public LeaderboardForm()
        {
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.ClientSize = new Size(700, 720);
            this.Text = "Leaderboard";
            Theme.Apply(this);
            Theme.AddHeader(this, "Leaderboard");

            Theme.AddLabel(this, "Top 10 students by best score", new Font("Segoe UI", 11f), Theme.TextDim, 30, 86);

            var rows = LoadRows();
            var card = Theme.AddCard(this, 640, 500, 118);

            if (rows.Count == 0)
            {
                var empty = new Label
                {
                    Text = "No results yet. Be the first to take the quiz!",
                    AutoSize = false,
                    Size = new Size(640, 40),
                    Location = new Point(0, 230),
                    TextAlign = ContentAlignment.MiddleCenter,
                    Font = new Font("Segoe UI", 12f),
                    ForeColor = Theme.TextDim,
                    BackColor = Color.Transparent
                };
                card.Controls.Add(empty);
            }

            for (int i = 0; i < rows.Count; i++)
            {
                var r = rows[i];
                bool me = r.UserId == Session.UserId;

                var row = new Panel
                {
                    Location = new Point(20, 20 + i * 46),
                    Size = new Size(600, 40),
                    BackColor = me ? Color.FromArgb(238, 242, 255) : Color.White
                };

                Color badge = i == 0 ? Color.FromArgb(234, 179, 8)
                            : i == 1 ? Color.FromArgb(148, 163, 184)
                            : i == 2 ? Color.FromArgb(180, 83, 9)
                            : Color.FromArgb(226, 232, 240);
                var rank = new Label
                {
                    Text = (i + 1).ToString(),
                    AutoSize = false,
                    Size = new Size(30, 30),
                    Location = new Point(8, 5),
                    TextAlign = ContentAlignment.MiddleCenter,
                    BackColor = badge,
                    ForeColor = i < 3 ? Color.White : Theme.Dark,
                    Font = new Font("Segoe UI", 10.5f, FontStyle.Bold)
                };
                row.Controls.Add(rank);
                Theme.Round(rank, 15);

                row.Controls.Add(new Label
                {
                    Text = r.Name + (me ? "  (You)" : ""),
                    AutoSize = false,
                    Size = new Size(230, 24),
                    Location = new Point(52, 8),
                    Font = new Font("Segoe UI", 11f, FontStyle.Bold),
                    ForeColor = Theme.Dark,
                    BackColor = Color.Transparent
                });

                row.Controls.Add(new Label
                {
                    Text = r.Attempts + (r.Attempts == 1 ? " attempt" : " attempts"),
                    AutoSize = false,
                    Size = new Size(100, 20),
                    Location = new Point(290, 11),
                    Font = new Font("Segoe UI", 9.5f),
                    ForeColor = Theme.TextDim,
                    BackColor = Color.Transparent
                });

                var track = new Panel { Location = new Point(400, 16), Size = new Size(120, 8), BackColor = Color.FromArgb(226, 232, 240) };
                var fill = new Panel
                {
                    Location = new Point(0, 0),
                    Size = new Size((int)(120 * Math.Max(0, Math.Min(100, r.Best)) / 100.0), 8),
                    BackColor = r.Best >= Ui.PassPercent ? Color.FromArgb(22, 163, 74) : Theme.Danger
                };
                track.Controls.Add(fill);
                row.Controls.Add(track);
                Theme.Round(track, 4);

                row.Controls.Add(new Label
                {
                    Text = r.Best.ToString("0.0") + "%",
                    AutoSize = false,
                    Size = new Size(70, 24),
                    Location = new Point(526, 8),
                    TextAlign = ContentAlignment.MiddleRight,
                    Font = new Font("Segoe UI", 11f, FontStyle.Bold),
                    ForeColor = Theme.Dark,
                    BackColor = Color.Transparent
                });

                card.Controls.Add(row);
                Theme.Round(row, 10);
            }

            var close = new Button { Text = "Close", Size = new Size(140, 44), Location = new Point((700 - 140) / 2, 645) };
            Theme.StyleButton(close, Theme.Dark);
            Theme.Round(close, 10);
            close.Click += (s, e) => this.Close();
            Controls.Add(close);
        }

        List<Row> LoadRows()
        {
            var list = new List<Row>();
            try
            {
                using (var con = Db.Get())
                {
                    con.Open();
                    string sql =
                        "SELECT r.UserId, COALESCE(u.FullName, r.Username) AS Name, " +
                        "ROUND(MAX(r.Score * 100.0 / NULLIF(r.Total, 0)), 1) AS Best, COUNT(*) AS Attempts " +
                        "FROM Results r LEFT JOIN Users u ON u.Id = r.UserId " +
                        "GROUP BY r.UserId ORDER BY Best DESC, Attempts ASC LIMIT 10";
                    using (var cmd = new SQLiteCommand(sql, con))
                    using (var rd = cmd.ExecuteReader())
                    {
                        while (rd.Read())
                        {
                            list.Add(new Row
                            {
                                UserId = rd.IsDBNull(0) ? 0 : Convert.ToInt32(rd[0]),
                                Name = Convert.ToString(rd[1]),
                                Best = rd.IsDBNull(2) ? 0 : Convert.ToDouble(rd[2]),
                                Attempts = Convert.ToInt32(rd[3])
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Msg.Show("Could not load the leaderboard: " + ex.Message, "Leaderboard",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return list;
        }
    }
}