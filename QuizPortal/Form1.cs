using System;
using System.Data.SQLite;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using QuizPortal.Data;

namespace QuizPortal
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            Theme.Apply(this);
            BuildLoginUI();
            // App khulte hi splash screen
            this.Load += (s, e) => { using (var sp = new SplashForm()) sp.ShowDialog(); };
        }

        void BuildLoginUI()
        {
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.ClientSize = new Size(460, 600);
            this.Text = "Quiz Portal - Login";

            foreach (var l in Controls.OfType<Label>().Where(x => !(x is LinkLabel)).ToList())
                l.Visible = false;

            Theme.AddGradientHeader(this, "Quiz Portal",
                "Test your knowledge. Track your progress.", 190);

            var card = Theme.AddCard(this, 370, 390, 150);

            Theme.AddLabel(card, "Welcome Back", new Font("Segoe UI", 18f, FontStyle.Bold), Theme.Dark, 35, 26);
            Theme.AddLabel(card, "Login to your account", new Font("Segoe UI", 10f), Theme.TextDim, 37, 66);
            Theme.AddCaption(card, "Username", 37, 108);
            Theme.AddCaption(card, "Password", 37, 186);

            card.Controls.Add(txtUserName);
            txtUserName.Font = new Font("Segoe UI", 11f);
            txtUserName.Width = 300;
            txtUserName.Location = new Point(35, 130);
            Theme.Placeholder(txtUserName, "Enter your username");

            card.Controls.Add(txtPassword);
            txtPassword.Font = new Font("Segoe UI", 11f);
            txtPassword.Width = 300;
            txtPassword.Location = new Point(35, 208);
            txtPassword.UseSystemPasswordChar = true;
            Theme.Placeholder(txtPassword, "Enter your password");

            var chkShow = new CheckBox
            {
                Text = "Show password",
                AutoSize = true,
                ForeColor = Theme.TextDim,
                Cursor = Cursors.Hand,
                Location = new Point(37, 250)
            };
            chkShow.CheckedChanged += (s, e) => txtPassword.UseSystemPasswordChar = !chkShow.Checked;
            card.Controls.Add(chkShow);

            card.Controls.Add(btnLogin);
            btnLogin.Text = "LOGIN";
            btnLogin.Size = new Size(300, 46);
            btnLogin.Location = new Point(35, 290);
            Theme.Round(btnLogin, 10);

            card.Controls.Add(linkRegister);
            linkRegister.Text = "New student? Create an account";
            linkRegister.AutoSize = true;
            linkRegister.LinkBehavior = LinkBehavior.HoverUnderline;
            linkRegister.Location = new Point((370 - linkRegister.PreferredWidth) / 2, 352);

            this.AcceptButton = btnLogin;
            this.ActiveControl = txtUserName;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (txtUserName.Text.Trim() == "" || txtPassword.Text == "")
            {
                Msg.Show("Please enter username and password.", "Login",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (var con = Db.Get())
            {
                con.Open();
                var cmd = new SQLiteCommand(
                  "SELECT Id, FullName, Role FROM Users WHERE Username=@u AND Password=@p", con);
                cmd.Parameters.AddWithValue("@u", txtUserName.Text.Trim());
                cmd.Parameters.AddWithValue("@p", Security.Hash(txtPassword.Text));

                using (var r = cmd.ExecuteReader())
                {
                    if (!r.Read())
                    {
                        Msg.Show("Invalid username or password.", "Login Failed",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    Session.UserId = r.GetInt32(0);
                    Session.FullName = r.GetString(1);
                    Session.Username = txtUserName.Text.Trim();
                    Session.Role = r.GetString(2);
                }
            }

            this.Hide();
            Form dash;
            if (Session.Role == "Admin") dash = new AdminDashboard();
            else dash = new StudentDashboard();

            dash.FormClosed += (s, args) =>
            {
                txtUserName.Clear();
                txtPassword.Clear();
                Session.UserId = 0;
                Session.FullName = null;
                Session.Username = null;
                Session.Role = null;
                this.Show();
            };
            dash.Show();
        }

        private void linkRegister_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            new RegisterForm().ShowDialog();
        }
    }
}