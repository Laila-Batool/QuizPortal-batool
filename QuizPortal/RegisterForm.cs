using System;
using System.Data.SQLite;
using System.Drawing;
using System.Windows.Forms;
using QuizPortal.Data;

namespace QuizPortal
{
    public partial class RegisterForm : Form
    {
        public RegisterForm()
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
            this.ClientSize = new Size(460, 600);
            this.Text = "Quiz Portal - Create Account";

            Theme.HideOldLabels(this);
            Theme.AddGradientHeader(this, "Create Account", "Join Quiz Portal as a student", 170);

            var card = Theme.AddCard(this, 370, 410, 135);

            Theme.AddCaption(card, "Full Name", 37, 28);
            card.Controls.Add(txtName);
            txtName.Font = new Font("Segoe UI", 11f);
            txtName.Width = 300;
            txtName.Location = new Point(35, 50);
            Theme.Placeholder(txtName, "Enter your full name");

            Theme.AddCaption(card, "Username", 37, 108);
            card.Controls.Add(txtUserName);
            txtUserName.Font = new Font("Segoe UI", 11f);
            txtUserName.Width = 300;
            txtUserName.Location = new Point(35, 130);
            Theme.Placeholder(txtUserName, "Choose a username");

            Theme.AddCaption(card, "Password", 37, 188);
            card.Controls.Add(txtPassword);
            txtPassword.Font = new Font("Segoe UI", 11f);
            txtPassword.Width = 300;
            txtPassword.Location = new Point(35, 210);
            txtPassword.UseSystemPasswordChar = true;
            Theme.Placeholder(txtPassword, "Create a password");

            Theme.AddLabel(card, "At least 4 characters", new Font("Segoe UI", 9f), Theme.TextDim, 37, 246);

            card.Controls.Add(btnRegister);
            btnRegister.Text = "REGISTER";
            btnRegister.Size = new Size(300, 46);
            btnRegister.Location = new Point(35, 285);
            Theme.StyleButton(btnRegister, Theme.Primary);
            Theme.Round(btnRegister, 10);

            card.Controls.Add(btnBack);
            btnBack.Text = "Back to Login";
            btnBack.Size = new Size(300, 40);
            btnBack.Location = new Point(35, 345);
            Theme.StyleButton(btnBack, Theme.Dark);
            Theme.Round(btnBack, 10);

            this.AcceptButton = btnRegister;
            this.ActiveControl = txtName;
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            if (txtName.Text.Trim() == "" || txtUserName.Text.Trim() == "" || txtPassword.Text == "")
            {
                Msg.Show("Please fill in all fields.", "Register",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (txtPassword.Text.Length < 4)
            {
                Msg.Show("Password must be at least 4 characters long.", "Register",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                using (var con = Db.Get())
                {
                    con.Open();
                    var cmd = new SQLiteCommand(
                      "INSERT INTO Users (FullName,Username,Password,Role) VALUES (@n,@u,@p,'Student')", con);
                    cmd.Parameters.AddWithValue("@n", txtName.Text.Trim());
                    cmd.Parameters.AddWithValue("@u", txtUserName.Text.Trim());
                    cmd.Parameters.AddWithValue("@p", Security.Hash(txtPassword.Text));
                    cmd.ExecuteNonQuery();
                }
                Msg.Show("Registration successful! You can now log in.", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            catch (SQLiteException ex) when (ex.ResultCode == SQLiteErrorCode.Constraint)
            {
                Msg.Show("This username already exists. Please choose another.", "Register",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                Msg.Show("Error: " + ex.Message, "Register",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}