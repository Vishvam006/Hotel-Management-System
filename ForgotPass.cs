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

namespace HOTEL_MANAGEMENT_SYSTEM
{
    public partial class ForgotPass : Form
    {
        public ForgotPass()
        {
            InitializeComponent();
        }

        private void btnResetPassword_Click(object sender, EventArgs e)
        {
           /* if (txtUsername.Text == "admin")
            {
                MessageBox.Show(
                    "Username : admin\nPassword : admin123",
                    "PassWord Reset",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show(
                    "Username not found!",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtUsername.Clear();
            txtEmail.Clear();
            txtNewPassword.Clear();
            txtSecurityAnswer.Clear();
            txtUsername.Focus();*/
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            if (txtUserName1.Text == " " || txtEmil1.Text == " " || txtNewPAssword1.Text == " " || txtConformPassword1.Text == " ")
            {
                MessageBox.Show("Please Fill all filds.");
                return;
            }

            if (txtNewPAssword1.Text != txtConformPassword1.Text)
            {
                MessageBox.Show("Password do not match.");
            }

            SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\v11.0;AttachDbFilename=C:\Users\BAPS\Documents\HMS.mdf;Integrated Security=True;Connect Timeout=30");

            con.Open();

            //Cheack if Username and Email exist
            SqlCommand cheack = new SqlCommand("SELECT COUNT(*) FROM Reset WHERE UserName=@UserName AND Email=@Email", con);

            cheack.Parameters.AddWithValue("@UserName", txtUserName1.Text);
            cheack.Parameters.AddWithValue("@Email", txtEmil1.Text);

            int count = (int)cheack.ExecuteScalar();

            if (count > 0)
            {
                SqlCommand update = new SqlCommand("UPDATE Reset SET Password = @Password WHERE UserName = @UserName", con);

                update.Parameters.AddWithValue("@Passowrd",txtNewPAssword1.Text);
                update.Parameters.AddWithValue("@UserName", txtUserName1.Text);

                update.ExecuteNonQuery();

                MessageBox.Show("Password Reset successfully");

                this.Close();
            }
            else
            {
                MessageBox.Show("Incorrect User Name and Email");
            }

            con.Close();

        }
    }
}
