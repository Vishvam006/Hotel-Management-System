using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Security.Cryptography;

namespace HOTEL_MANAGEMENT_SYSTEM
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        private string HashPassword(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = Encoding.UTF8.GetBytes(password);
                byte[] hash = sha256.ComputeHash(bytes);

                StringBuilder result = new StringBuilder();

                foreach (byte b in hash)
                {
                    result.Append(b.ToString("x2"));
                }

                return result.ToString();
            }
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {

            /*SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\v11.0;AttachDbFilename=C:\Users\BAPS\Documents\HMS.mdf;Integrated Security=True;Connect Timeout=30");

            string query = "INSERT INTO LogIn(UserName,Password) VALUE (@UserNamae,@Password)";
            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@UserNamae", txtUsername.Text);
            cmd.Parameters.AddWithValue("@Password", txtPassword.Text);
            


            if (txtUsername.Text == "admin" && txtPassword.Text == "admin123")
            {
                ////MessageBox.Show("Login Successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                Dashboard dashboard = new Dashboard();
                dashboard.Show();

                this.Hide();
            }
            else
            {
                MessageBox.Show("Invalid Username or Password!","Login Faild",MessageBoxButtons.OK,MessageBoxIcon.Error);
            }

            txtPassword.Clear();
            txtPassword.Focus();*/

            string passwordHash = HashPassword(txtPassword.Text);

            string query = @"SELECT UserID, FullName, Username, UserRole FROM New WHERE Username = @Username AND PasswordHash = @PasswordHash";

            using (SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\v11.0;AttachDbFilename=C:\Users\BAPS\Documents\HMS.mdf;Integrated Security=True;Connect Timeout=30"))
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@Username", txtUsername.Text.Trim());
                    cmd.Parameters.AddWithValue("@PasswordHash", passwordHash);
                   
                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        string FullName = reader["FullName"].ToString();
                        string role = reader["UserRole"].ToString();

                        MessageBox.Show("Welcome " + FullName + "!", "Login Succesfull", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        reader.Close();

                        Dashboard dashboard = new Dashboard();
                        dashboard.Show();
                        this.Hide();
                    }
                    else
                    {
                        reader.Close();

                        MessageBox.Show("Invalid username or password.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
       
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtUsername.Clear();
            txtPassword.Clear();
            txtUsername.Focus();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
        }

        private void linkAbout_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            About frm = new About();
            frm.ShowDialog();
        }

        private void linkForgotPassword_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\v11.0;AttachDbFilename=C:\Users\BAPS\Documents\HMS.mdf;Integrated Security=True;Connect Timeout=30");

            string query = "SELECT COUNT (*) FROM LogIn WHERE UserNamae = @UserNamae UPDATE LogIn SET Password = @NewPassword WHERE UserNamae = @UserNamae";
            SqlCommand cmd = new SqlCommand(query, con);

            cmd.Parameters.AddWithValue("@UserNamae", txtUsername.Text);
            cmd.Parameters.AddWithValue("@NewPassword", txtPassword.Text);


            con.Open();
            var reader = cmd.ExecuteReader();

 
            //ForgotPass frm = new ForgotPass();
            //frm.ShowDialog();

            ForgotPass frm = new ForgotPass();
            frm.ShowDialog();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            NewUser newuser = new NewUser();
            newuser.ShowDialog();
        }


    }
}
