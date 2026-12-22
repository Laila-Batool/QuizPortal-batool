using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using QuizPortal.Data;

namespace QuizPortal
{
    public class ReviewItem
    {
        public string Question;
        public string[] Opts;
        public int Chosen;      // -1 = skip kiya
        public string Correct;  // "A" / "B" / "C" / "D"
    }

    // Quiz ke baad: har sawal ka aapka jawab aur sahi jawab
    public class ReviewForm : Form
    {
        public ReviewForm(List<ReviewItem> items)
        {
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.ClientSize = new Size(1000, 640);
            this.Text = "Review Answers";
            Theme.Apply(this);
            Theme.AddHeader(this, "Review Answers");

            int ok = 0, wrong = 0, skipped = 0;
            foreach (var it in items)
            {
                if (it.Chosen < 0) skipped++;
                else if ("ABCD"[it.Chosen].ToString() == it.Correct) ok++;
                else wrong++;
            }
            Theme.AddLabel(this,
                "Correct: " + ok + "     |     Wrong: " + wrong + "     |     Skipped: " + skipped,
                new Font("Segoe UI", 11f, FontStyle.Bold), Theme.Dark, 30, 86);

            var host = new Panel
            {
                Location = new Point(30, 118),
                Size = new Size(940, 462),
                AutoScroll = true,
                BackColor = Color.FromArgb(236, 240, 250)
            };
            Controls.Add(host);

            Font qf = new Font("Segoe UI", 12.5f, FontStyle.Bold);
            Font of = new Font("Segoe UI", 11f);
            int y = 4;

            for (int i = 0; i < items.Count; i++)
            {
                var it = items[i];
                int correctIdx = "ABCD".IndexOf(it.Correct ?? "");
                bool skip = it.Chosen < 0;
                bool right = !skip && it.Chosen == correctIdx;

                int qh = TextRenderer.MeasureText(it.Question ?? "", qf, new Size(850, 0), TextFormatFlags.WordBreak).Height + 6;
                var card = new Panel { Location = new Point(4, y), Width = 900, BackColor = Color.White };

                Theme.AddCaption(card, "Question " + (i + 1), 20, 18);

                var pill = new Label
                {
                    Text = skip ? "SKIPPED" : (right ? "CORRECT" : "WRONG"),
                    AutoSize = false,
                    Size = new Size(96, 26),
                    Location = new Point(900 - 20 - 96, 12),
                    TextAlign = ContentAlignment.MiddleCenter,
                    Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
                    ForeColor = Color.White,
                    BackColor = skip ? Color.FromArgb(245, 158, 11) : (right ? Color.FromArgb(22, 163, 74) : Theme.Danger)
                };
                card.Controls.Add(pill);
                Theme.Round(pill, 13);

                var ql = new Label
                {
                    Text = it.Question,
                    Font = qf,
                    ForeColor = Theme.Dark,
                    AutoSize = false,
                    Location = new Point(20, 44),
                    Size = new Size(860, qh),
                    BackColor = Color.Transparent
                };
                card.Controls.Add(ql);

                int oy = 44 + qh + 12;
                for (int j = 0; j < 4; j++)
                {
                    string tag = "";
                    Color bg = Color.FromArgb(241, 245, 249), fg = Theme.Dark;

                    if (j == correctIdx)
                    {
                        bg = Color.FromArgb(220, 252, 231);
                        fg = Color.FromArgb(22, 101, 52);
                        tag = "     (Correct answer)";
                    }
                    if (j == it.Chosen)
                    {
                        if (j == correctIdx) tag = "     (Your answer - Correct)";
                        else
                        {
                            bg = Color.FromArgb(254, 226, 226);
                            fg = Color.FromArgb(153, 27, 27);
                            tag = "     (Your answer)";
                        }
                    }

                    string txt = "  " + "ABCD"[j] + ".   " + it.Opts[j] + tag;
                    int oh = Math.Max(38, TextRenderer.MeasureText(txt, of, new Size(840, 0), TextFormatFlags.WordBreak).Height + 14);
                    var ol = new Label
                    {
                        Text = txt,
                        Font = of,
                        ForeColor = fg,
                        BackColor = bg,
                        AutoSize = false,
                        Location = new Point(20, oy),
                        Size = new Size(860, oh),
                        TextAlign = ContentAlignment.MiddleLeft
                    };
                    card.Controls.Add(ol);
                    Theme.Round(ol, 8);
                    oy += oh + 6;
                }

                card.Height = oy + 12;
                Theme.Round(card, 12);
                host.Controls.Add(card);
                y += card.Height + 14;
            }

            var close = new Button { Text = "Close", Size = new Size(140, 44), Location = new Point(30, 592) };
            Theme.StyleButton(close, Theme.Dark);
            Theme.Round(close, 10);
            close.Click += (s, e) => this.Close();
            Controls.Add(close);
        }
    }
}