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
    public partial class NewUser : Form
    {
        public NewUser()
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

        private void btnSubmit_Click(object sender, EventArgs e)
        {

            if (txtFullName.Text.Trim() == " ")
            {
                MessageBox.Show("Please Enter Full Name.");
                txtFullName.Focus();
                return;
            }

            if (txtUserName.Text.Trim() == " ")
            {
                MessageBox.Show("Please Enter Ussername.");
                txtUserName.Focus();
                return;
            }

            if (txtPassword.Text  == " ")
            {
                MessageBox.Show("Please Enter Password.");
                txtPassword.Focus();
                return;
            }

            if (txtConformPassword.Text == " ")
            {
                MessageBox.Show("Please confirm password.");
                txtConformPassword.Focus();
                return;
            }

            if (txtPassword.Text != txtConformPassword.Text)
            {
                MessageBox.Show("Password and Conform password do not match.");
                txtConformPassword.Focus();
                return;
            }

            string passwordHash = HashPassword(txtPassword.Text);

            SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\v11.0;AttachDbFilename=C:\Users\BAPS\Documents\HMS.mdf;Integrated Security=True;Connect Timeout=30");
            con.Open();

            string checkquery = "SELECT COUNT(*) FROM New WHERE Username = @Username";
            using (SqlCommand checkcmd = new SqlCommand(checkquery, con))
            {

                checkcmd.Parameters.AddWithValue("@Username", txtUserName.Text.Trim());

                int count = Convert.ToInt32(checkcmd.ExecuteScalar());
                //int count = Convert.ToInt32(checkCmd.ExecuteScalar());

                if (count > 0)
                {
                    MessageBox.Show("Username already exists. Please choose another username.");
                    txtUserName.Focus();
                    return;
                }
            }

            string inserQuery = @"INSERT INTO New(FullName, Username, Email, PasswordHash, UserRole) VALUES (@FullName, @Username, @Email, @PasswordHash, @UserRole)";
            using (SqlCommand cmd = new SqlCommand(inserQuery, con))
            {
                cmd.Parameters.AddWithValue("@FullName", txtFullName.Text.Trim());
                cmd.Parameters.AddWithValue("@Username", txtUserName.Text.Trim());
                cmd.Parameters.AddWithValue("@Email", txtEmail.Text.Trim());
                cmd.Parameters.AddWithValue("@PasswordHash", passwordHash);
                cmd.Parameters.AddWithValue("@UserRole", "Admin");

                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Account created successfully!\nYou can now login with your new username and password.", "Registration Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.Close();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            /*lblDate.Text = DateTime.Now.ToString("dd/MM/yyyy");
            lblTime.Text = DateTime.Now.ToString("hh:mm:ss:tt");*/

            lblDate.Text = DateTime.Now.ToString("dd/MM/yyyy");
            lblTime.Text = DateTime.Now.ToString("hh:mm:ss:tt");
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
            Login login = new Login();
            login.Show();
        }
    }
}
