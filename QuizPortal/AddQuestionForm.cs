using System;
using System.Data.SQLite;
using System.Drawing;
using System.Windows.Forms;
using QuizPortal.Data;

namespace QuizPortal
{
    public partial class AddQuestionForm : Form
    {
        public AddQuestionForm()
        {
            InitializeComponent();
            Theme.Apply(this);
            BuildUI();
        }

        void BuildUI()
        {
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.ClientSize = new Size(600, 740);
            this.Text = "Add New Question";

            Theme.HideOldLabels(this);
            Theme.AddHeader(this, "Add New Question");

            var card = Theme.AddCard(this, 520, 560, 90);

            Theme.AddCaption(card, "Question", 20, 18);
            card.Controls.Add(txtQuestion);
            txtQuestion.Multiline = true;
            txtQuestion.ScrollBars = ScrollBars.Vertical;
            txtQuestion.Font = new Font("Segoe UI", 11f);
            txtQuestion.Size = new Size(480, 80);
            txtQuestion.Location = new Point(20, 40);

            Place(card, "Option A", txtA, 135, "Enter option A");
            Place(card, "Option B", txtB, 200, "Enter option B");
            Place(card, "Option C", txtC, 265, "Enter option C");
            Place(card, "Option D", txtD, 330, "Enter option D");

            Theme.AddCaption(card, "Correct Answer", 20, 395);
            card.Controls.Add(cmbCorrect);
            cmbCorrect.DropDownStyle = ComboBoxStyle.DropDownList;
            if (cmbCorrect.Items.Count == 0)
                cmbCorrect.Items.AddRange(new object[] { "A", "B", "C", "D" });
            cmbCorrect.Font = new Font("Segoe UI", 11f);
            cmbCorrect.Width = 200;
            cmbCorrect.Location = new Point(20, 417);

            card.Controls.Add(btnSave);
            btnSave.Text = "SAVE QUESTION";
            btnSave.Size = new Size(235, 46);
            btnSave.Location = new Point(20, 485);
            Theme.StyleButton(btnSave, Theme.Primary);
            Theme.Round(btnSave, 10);

            card.Controls.Add(btnClose);
            btnClose.Text = "CLOSE";
            btnClose.Size = new Size(235, 46);
            btnClose.Location = new Point(265, 485);
            Theme.StyleButton(btnClose, Theme.Dark);
            Theme.Round(btnClose, 10);

            this.ActiveControl = txtQuestion;
        }

        void Place(Panel card, string caption, TextBox t, int y, string hint)
        {
            Theme.AddCaption(card, caption, 20, y);
            card.Controls.Add(t);
            t.Font = new Font("Segoe UI", 11f);
            t.Width = 480;
            t.Location = new Point(20, y + 22);
            Theme.Placeholder(t, hint);
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (txtQuestion.Text.Trim() == "" || txtA.Text.Trim() == "" ||
                txtB.Text.Trim() == "" || txtC.Text.Trim() == "" ||
                txtD.Text.Trim() == "" || cmbCorrect.SelectedIndex == -1)
            {
                Msg.Show("Please fill in all fields and select the correct option.", "Add Question",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var con = Db.Get())
                {
                    con.Open();
                    var cmd = new SQLiteCommand(
                      @"INSERT INTO Questions
                        (QuestionText,OptionA,OptionB,OptionC,OptionD,CorrectOption)
                        VALUES (@q,@a,@b,@c,@d,@co)", con);
                    cmd.Parameters.AddWithValue("@q", txtQuestion.Text.Trim());
                    cmd.Parameters.AddWithValue("@a", txtA.Text.Trim());
                    cmd.Parameters.AddWithValue("@b", txtB.Text.Trim());
                    cmd.Parameters.AddWithValue("@c", txtC.Text.Trim());
                    cmd.Parameters.AddWithValue("@d", txtD.Text.Trim());
                    cmd.Parameters.AddWithValue("@co", cmbCorrect.Text);
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                Msg.Show("Error: " + ex.Message, "Add Question",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Toast.Show(this, "Question saved successfully!");
            txtQuestion.Clear(); txtA.Clear(); txtB.Clear();
            txtC.Clear(); txtD.Clear();
            cmbCorrect.SelectedIndex = -1;
            txtQuestion.Focus();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtC_TextChanged(object sender, EventArgs e)
        {
            // khali (Designer ke event ke liye rakha hai)
        }
    }
}