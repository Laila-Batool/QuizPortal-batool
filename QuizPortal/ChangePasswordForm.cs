using System;
using System.Data.SQLite;
using System.Drawing;
using System.Windows.Forms;
using QuizPortal.Data;

namespace QuizPortal
{
    public class ChangePasswordForm : Form
    {
        readonly TextBox _cur, _new, _confirm;

        public ChangePasswordForm()
        {
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.ClientSize = new Size(460, 600);
            this.Text = "Change Password";
            Theme.Apply(this);

            Theme.AddGradientHeader(this, "Change Password", "Keep your account secure", 150);
            var card = Theme.AddCard(this, 370, 400, 120);

            _cur = Field(card, "Current Password", 28, "Enter current password");
            _new = Field(card, "New Password", 108, "At least 4 characters");
            _confirm = Field(card, "Confirm New Password", 188, "Re-enter new password");

            var save = new Button { Text = "SAVE PASSWORD", Size = new Size(300, 46), Location = new Point(35, 280) };
            Theme.StyleButton(save, Theme.Primary);
            Theme.Round(save, 10);
            save.Click += Save_Click;
            card.Controls.Add(save);

            var cancel = new Button { Text = "Cancel", Size = new Size(300, 40), Location = new Point(35, 340) };
            Theme.StyleButton(cancel, Theme.Dark);
            Theme.Round(cancel, 10);
            cancel.Click += (s, e) => this.Close();
            card.Controls.Add(cancel);

            this.AcceptButton = save;
            this.ActiveControl = _cur;
        }

        TextBox Field(Panel card, string caption, int y, string hint)
        {
            Theme.AddCaption(card, caption, 37, y);
            var t = new TextBox
            {
                Location = new Point(35, y + 22),
                Width = 300,
                Font = new Font("Segoe UI", 11f),
                BorderStyle = BorderStyle.FixedSingle,
                UseSystemPasswordChar = true
            };
            card.Controls.Add(t);
            Theme.Placeholder(t, hint);
            return t;
        }

        void Save_Click(object sender, EventArgs e)
        {
            if (_cur.Text == "" || _new.Text == "" || _confirm.Text == "")
            {
                Msg.Show("Please fill in all fields.", "Change Password", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (_new.Text.Length < 4)
            {
                Msg.Show("New password must be at least 4 characters long.", "Change Password", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (_new.Text != _confirm.Text)
            {
                Msg.Show("New password and confirmation do not match.", "Change Password", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var con = Db.Get())
                {
                    con.Open();

                    var check = new SQLiteCommand("SELECT COUNT(*) FROM Users WHERE Id = @id AND Password = @p", con);
                    check.Parameters.AddWithValue("@id", Session.UserId);
                    check.Parameters.AddWithValue("@p", Security.Hash(_cur.Text));
                    if (Convert.ToInt32(check.ExecuteScalar()) == 0)
                    {
                        Msg.Show("Your current password is incorrect.", "Change Password", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    var upd = new SQLiteCommand("UPDATE Users SET Password = @p WHERE Id = @id", con);
                    upd.Parameters.AddWithValue("@p", Security.Hash(_new.Text));
                    upd.Parameters.AddWithValue("@id", Session.UserId);
                    upd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                Msg.Show("Error: " + ex.Message, "Change Password", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Msg.Show("Your password has been changed.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.Close();
        }
    }
}