using System;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Windows.Forms;
using QuizPortal.Data;

namespace QuizPortal
{
    public partial class ManageQuestionsForm : Form
    {
        DataTable dt;
        DataGridView _grid;
        TextBox _search;
        Label _count;

        public ManageQuestionsForm()
        {
            InitializeComponent();
            Theme.Apply(this);
            BuildUI();
            LoadData();
            _grid.CellEndEdit += Dgv_CellEndEdit;
        }

        // Poora UI code se banta hai: purane Designer controls chhupa diye jate hain,
        // isliye Delete/Close buttons kisi bhi cheez ke peeche nahi chhup sakte.
        void BuildUI()
        {
            this.MinimumSize = new Size(900, 560);
            this.ClientSize = new Size(1000, 620);
            this.Text = "Manage Questions";

            Theme.HideAllOld(this);
            Theme.AddHeader(this, "Manage Questions");

            // Search box
            _search = new TextBox
            {
                Location = new Point(30, 88),
                Width = 320,
                Font = new Font("Segoe UI", 11f),
                BorderStyle = BorderStyle.FixedSingle
            };
            Controls.Add(_search);
            Theme.Placeholder(_search, "Search questions...");
            _search.TextChanged += (s, e) => ApplyFilter();

            _count = Theme.AddLabel(this, "", new Font("Segoe UI", 10f), Theme.TextDim, 365, 93);

            // Grid
            _grid = new DataGridView
            {
                Location = new Point(30, 132),
                Size = new Size(940, 400),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                MultiSelect = false
            };
            Controls.Add(_grid);
            Theme.StyleGrid(_grid);
            Ui.EmptyState(_grid, "No questions found.");
            _grid.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            _grid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

            // Buttons
            var del = new Button
            {
                Text = "Delete Selected",
                Size = new Size(170, 44),
                Location = new Point(30, 555),
                Anchor = AnchorStyles.Bottom | AnchorStyles.Left
            };
            Theme.StyleButton(del, Theme.Danger);
            Theme.Round(del, 10);
            del.Click += btnDelete_Click;
            Controls.Add(del);

            var close = new Button
            {
                Text = "Close",
                Size = new Size(140, 44),
                Location = new Point(215, 555),
                Anchor = AnchorStyles.Bottom | AnchorStyles.Left
            };
            Theme.StyleButton(close, Theme.Dark);
            Theme.Round(close, 10);
            close.Click += btnClose_Click;
            Controls.Add(close);

            var tip = Theme.AddLabel(this, "Tip: double-click a cell to edit it, then press Enter to save.",
                new Font("Segoe UI", 9.5f), Theme.TextDim, 375, 569);
            tip.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;

            del.BringToFront();
            close.BringToFront();
        }

        void LoadData()
        {
            try
            {
                using (var con = Db.Get())
                {
                    con.Open();
                    var da = new SQLiteDataAdapter("SELECT * FROM Questions", con);
                    dt = new DataTable();
                    da.Fill(dt);
                    _grid.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                Msg.Show("Could not load questions: " + ex.Message, "Manage Questions",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (_grid.Columns["Id"] != null)
            {
                _grid.Columns["Id"].ReadOnly = true;
                _grid.Columns["Id"].FillWeight = 30;
                _grid.Columns["Id"].HeaderText = "ID";
            }
            if (_grid.Columns["QuestionText"] != null)
            {
                _grid.Columns["QuestionText"].FillWeight = 250;
                _grid.Columns["QuestionText"].HeaderText = "Question";
            }
            if (_grid.Columns["CorrectOption"] != null)
            {
                _grid.Columns["CorrectOption"].FillWeight = 60;
                _grid.Columns["CorrectOption"].HeaderText = "Correct";
            }
            ApplyFilter();
        }

        void ApplyFilter()
        {
            if (dt == null) return;
            string s = _search.Text.Trim();
            if (s == "")
            {
                dt.DefaultView.RowFilter = "";
            }
            else
            {
                string esc = s.Replace("[", "[[]").Replace("'", "''").Replace("%", "[%]").Replace("*", "[*]");
                dt.DefaultView.RowFilter = "QuestionText LIKE '%" + esc + "%'";
            }
            _count.Text = dt.DefaultView.Count + " question(s)";
        }

        private void Dgv_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = _grid.Rows[e.RowIndex];
            string correct = Convert.ToString(row.Cells["CorrectOption"].Value).Trim().ToUpper();

            if (correct != "A" && correct != "B" && correct != "C" && correct != "D")
            {
                Msg.Show("Correct option must be A, B, C, or D.", "Invalid Option",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                LoadData();
                return;
            }

            foreach (string col in new[] { "QuestionText", "OptionA", "OptionB", "OptionC", "OptionD" })
            {
                if (Convert.ToString(row.Cells[col].Value).Trim() == "")
                {
                    Msg.Show("Question and all four options must be filled in.", "Invalid Entry",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    LoadData();
                    return;
                }
            }

            row.Cells["CorrectOption"].Value = correct;

            try
            {
                using (var con = Db.Get())
                {
                    con.Open();
                    var cmd = new SQLiteCommand(
                        @"UPDATE Questions 
                          SET QuestionText = @q, OptionA = @a, OptionB = @b, 
                              OptionC = @c, OptionD = @d, CorrectOption = @co 
                          WHERE Id = @id", con);

                    cmd.Parameters.AddWithValue("@q", row.Cells["QuestionText"].Value);
                    cmd.Parameters.AddWithValue("@a", row.Cells["OptionA"].Value);
                    cmd.Parameters.AddWithValue("@b", row.Cells["OptionB"].Value);
                    cmd.Parameters.AddWithValue("@c", row.Cells["OptionC"].Value);
                    cmd.Parameters.AddWithValue("@d", row.Cells["OptionD"].Value);
                    cmd.Parameters.AddWithValue("@co", correct);
                    cmd.Parameters.AddWithValue("@id", row.Cells["Id"].Value);
                    cmd.ExecuteNonQuery();
                    Toast.Show(this, "Question updated");
                }
            }
            catch (Exception ex)
            {
                Msg.Show("Error: " + ex.Message, "Update Failed",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                LoadData();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (_grid.CurrentRow == null)
            {
                Msg.Show("Please select a question to delete.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (Msg.Show("Are you sure you want to delete this question?", "Confirm Delete",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            int id = Convert.ToInt32(_grid.CurrentRow.Cells["Id"].Value);
            try
            {
                using (var con = Db.Get())
                {
                    con.Open();
                    var cmd = new SQLiteCommand("DELETE FROM Questions WHERE Id = @id", con);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                Msg.Show("Error: " + ex.Message, "Delete Failed",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Toast.Show(this, "Question deleted successfully");
            LoadData();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}