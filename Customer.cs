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
    public partial class Customer : Form
    {
        public Customer()
        {
            InitializeComponent();
        }

        private void LoadRoomNumber()
        {
            cmbRoomNumber.Items.Clear();

            SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\v11.0;AttachDbFilename=C:\Users\BAPS\Documents\HMS.mdf;Integrated Security=True;Connect Timeout=30");

            con.Open();

            SqlCommand cmd = new SqlCommand("SELECT RoomNumber FROM Room1 WHERE Status='Available'", con);

            SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                cmbRoomNumber.Items.Add(dr["RoomNumber"].ToString());
            }
            dr.Close();
            con.Close();
        }

        private void Customer_Load(object sender, EventArgs e)
        {
            LoadRoomNumber();
        }

        private void LoadCustomerData()
        {
            SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\v11.0;AttachDbFilename=C:\Users\BAPS\Documents\HMS.mdf;Integrated Security=True;Connect Timeout=30");

            try
            {
                con.Open();

                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Customer1", con);

                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvCustomer.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                con.Close();
            }
        }

        private void cmbRoomNumber_SelectedIndexChanged(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\v11.0;AttachDbFilename=C:\Users\BAPS\Documents\HMS.mdf;Integrated Security=True;Connect Timeout=30");

            con.Open();

            SqlCommand cmd = new SqlCommand("SELECT RoomType, BedType, ACType, Price, Status FROM Room1 WHERE RoomNumber = @RoomNumber", con);

            cmd.Parameters.AddWithValue("@RoomNumber", cmbRoomNumber.Text);

            SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                txtRoomType.Text = dr["RoomType"].ToString();
                txtBedType.Text = dr["BedType"].ToString();
                txtACType.Text = dr["ACType"].ToString();
                txtPrice.Text = dr["Price"].ToString();
                txtStatus.Text = dr["Status"].ToString();
            }

            dr.Close();
            con.Close();

        }

       /* private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                txtCustomerID.Text = row.Cells["CustomerId"].Value.ToString();
                txtCustomerName.Text = row.Cells["CustomerName"].Value.ToString();
                txtPhone.Text = row.Cells["Phone"].Value.ToString();
                txtEmail.Text = row.Cells["Email"].Value.ToString();
                txtNationality.Text = row.Cells["Nationality"].Value.ToString();
                rtxtAddress.Text = row.Cells["Address"].Value.ToString();
                cmbGender.Text = row.Cells["Gender"].Value.ToString();
                cmbIDProofType.Text = row.Cells["IDProofType"].Value.ToString();
                cmbRoomNumber.Text = row.Cells["RoomNumber"].Value.ToString();
                txtIDProofNumber.Text = row.Cells["IDProofNumber"].Value.ToString();
            }
        }*/

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
            Dashboard db = new Dashboard();
            db.Show();
        }      

        private void btnSave_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\v11.0;AttachDbFilename=C:\Users\BAPS\Documents\HMS.mdf;Integrated Security=True;Connect Timeout=30");
            con.Open();

            string query = @"INSERT INTO Customer1(RoomNumber,CustomerName,Age,Gender,Email,Address,Phone,CheackInDate,IDProofType,IDProofNumber,Nationality) VALUES (@RoomNumber,@CustomerName,@Age,@Gender,@Email,@Address,@Phone,@CheackInDate,@IDProofType,@IDProofNumber,@Nationality)";
            SqlCommand cmd = new SqlCommand(query,con);

            //cmd.Parameters.AddWithValue("@CustomerID", txtCustomerID.Text);
            cmd.Parameters.AddWithValue("@RoomNumber", cmbRoomNumber.Text);
            cmd.Parameters.AddWithValue("@CustomerName", txtCustomerName.Text);
            cmd.Parameters.AddWithValue("@Age", txtAge.Text);
            cmd.Parameters.AddWithValue("@Gender", cmbGender.Text);
            cmd.Parameters.AddWithValue("@Email", txtEmail.Text);
            cmd.Parameters.AddWithValue("@Address", rtxtAddress.Text);
            cmd.Parameters.AddWithValue("@Phone", txtPhone.Text.Trim());
            //cmd.Parameters.AddWithValue("@Phone", Convert.ToInt64(txtPhone.Text));
            cmd.Parameters.AddWithValue("@CheackInDate", dtpCheackIn.Value);
            cmd.Parameters.AddWithValue("@IDProofType", cmbIDProofType.Text);
            cmd.Parameters.AddWithValue("@IDProofNumber", txtIDProofNumber.Text);
            cmd.Parameters.AddWithValue("@Nationality", txtNationality.Text);

           cmd.ExecuteNonQuery();
            con.Close();

            MessageBox.Show("Customer datails Saved Successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

        }

        private void btnShowAll_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\v11.0;AttachDbFilename=C:\Users\BAPS\Documents\HMS.mdf;Integrated Security=True;Connect Timeout=30");
            con.Open();

            string query = "SELECT * FROM Customer1";
            SqlCommand cmd = new SqlCommand(query, con);

            var reader = cmd.ExecuteReader();

            /*while (reader.Read())
            {
                dgvCustomer.Rows.Add(reader["CustomerID"],reader["RoomNumber"], reader["CustomerName"], reader["Email"], reader["Phone"], reader["Age"],reader["Gender"], reader["Address"], reader["Nationality"], reader["CheackInDate"],reader["IDProofType"],reader["IDProofNumber"]);
            }*/

            //dataGridView1.Rows.Add(RoomNumber, RoomType, FloorNo, BedType, Price, Capacity, ACType, Status, Description);

            DataTable table = new DataTable();
            table.Load(reader);

            dgvCustomer.DataSource = table;

            con.Close();

            LoadCustomerData();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (txtCustomerID.Text.Trim() == "")
            {
                MessageBox.Show("Please enter ID.");
                txtCustomerID.Focus();
                return;
            }

            SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\v11.0;AttachDbFilename=C:\Users\BAPS\Documents\HMS.mdf;Integrated Security=True;Connect Timeout=30");
            con.Open();

            string query = "DELETE FROM Customer1 WHERE CustomerID = @CustomerID";
            SqlCommand cmd = new SqlCommand(query, con);

            cmd.Parameters.AddWithValue("@CustomerID", txtCustomerID.Text);

            int rows = cmd.ExecuteNonQuery();

            if (rows > 0)
            {
                MessageBox.Show("Deleted successfully.", "Delete", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("ID not found.", "Delete", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
            }

            con.Close();


           /* string query = "DELETE FROM Customer1 WHERE CustomerID = @CustomerID";
            SqlCommand cmd = new SqlCommand(query, con);

            cmd.Parameters.AddWithValue("@CustomerID", txtCustomerID.Text);

            //var reader = cmd.ExecuteReader();
            int rows = cmd.ExecuteNonQuery();

            if (rows > 0)
            {
                MessageBox.Show("Deleted successfully.", "Delete", MessageBoxButtons.OK,MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("ID not found.","Delete",MessageBoxButtons.OK,MessageBoxIcon.Asterisk);
            }
            //cmd.ExecuteNonQuery();
            con.Close();*/
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (txtCustomerID.Text.Trim() == "")
            {
                MessageBox.Show("Please enter ID.");
                txtCustomerID.Focus();
                return;
            }


            SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\v11.0;AttachDbFilename=C:\Users\BAPS\Documents\HMS.mdf;Integrated Security=True;Connect Timeout=30");
            con.Open();

            string query = "DELETE FROM Customer1 WHERE CustomerID = @CustomerID";
            SqlCommand cmd = new SqlCommand(query, con);

            cmd.Parameters.AddWithValue("@CustomerID", txtCustomerID.Text);

            //var reader = cmd.ExecuteReader();
            int rows = cmd.ExecuteNonQuery();

            if (rows > 0)
            {
                MessageBox.Show("Room deleted successfully.");
            }
            else
            {
                MessageBox.Show("Room ID not found.");
            }
            //cmd.ExecuteNonQuery();
            con.Close();
        }

        private void btnFetch_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\v11.0;AttachDbFilename=C:\Users\BAPS\Documents\HMS.mdf;Integrated Security=True;Connect Timeout=30");
            con.Open();

            string query = "SELECT * FROM Customer1 WHERE CustomerID = @CustomerID";
            SqlCommand cmd = new SqlCommand(query, con);

            cmd.Parameters.AddWithValue("@CustomerID", txtCustomerID.Text);


            var reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                cmbRoomNumber.Text = reader["RoomNumber"].ToString();
                txtCustomerName.Text = reader["CustomerName"].ToString();
                txtEmail.Text = reader["Email"].ToString();
                txtPhone.Text = reader["Phone"].ToString();
                txtIDProofNumber.Text = reader["IDProofNumber"].ToString();
                txtNationality.Text = reader["Nationality"].ToString();
                rtxtAddress.Text = reader["Address"].ToString();
                txtAge.Text = reader["Age"].ToString();
                cmbGender.Text = reader["Gender"].ToString();
                cmbIDProofType.Text = reader["IDProofType"].ToString();
                dtpCheackIn.Text = reader["CheackInDate"].ToString();

            }
            else
            {
                MessageBox.Show("No record found !", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            //cmd.ExecuteNonQuery();
            con.Close();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\v11.0;AttachDbFilename=C:\Users\BAPS\Documents\HMS.mdf;Integrated Security=True;Connect Timeout=30");
            con.Open();
            string query = @"UPDATE Customer1 SET RoomNumber = @RoomNumber, CustomerName = @CustomerName, Age = @Age, Gender = @Gender, Email = @Email, Address = @Address, Phone = @Phone, CheackInDate = @CheackInDate, IDProofType = @IDProofType, IDProofNumber = @IDProofNumber, Nationality = @Nationality WHERE CustomerID = @CustomerID"; //RoomID = @RoomID
            SqlCommand cmd = new SqlCommand(query, con);

            cmd.Parameters.AddWithValue("@CustomerID", txtCustomerID.Text);
            cmd.Parameters.AddWithValue("@RoomNumber", cmbRoomNumber.Text);
            cmd.Parameters.AddWithValue("@CustomerName", txtCustomerName.Text);
            cmd.Parameters.AddWithValue("@Age", txtAge.Text);
            cmd.Parameters.AddWithValue("@Gender", cmbGender.Text);
            cmd.Parameters.AddWithValue("@Email", txtEmail.Text);
            cmd.Parameters.AddWithValue("@Address", rtxtAddress.Text);
           // cmd.Parameters.AddWithValue("@Phone", Convert.ToInt64(txtPhone.Text));
            cmd.Parameters.AddWithValue("@Phone",txtPhone.Text.Trim());
            cmd.Parameters.AddWithValue("@CheackInDate", dtpCheackIn.Value);
            cmd.Parameters.AddWithValue("@IDProofType", cmbIDProofType.Text);
            cmd.Parameters.AddWithValue("@IDProofNumber", txtIDProofNumber.Text);
            cmd.Parameters.AddWithValue("@Nationality", txtNationality.Text);

            cmd.ExecuteNonQuery();
            con.Close();

            MessageBox.Show("Customer datails Updeted Successfully.", "Update", MessageBoxButtons.OK, MessageBoxIcon.Information);

            
           
        }

        private void button1_Click(object sender, EventArgs e)
        {
            txtCustomerID.Clear();
            txtCustomerName.Clear();
            txtEmail.Clear();
            txtAge.Clear();
            txtIDProofNumber.Clear();
            txtNationality.Clear();
            txtPhone.Clear();
            txtRoomType.Clear();
            txtPrice.Clear();
            txtACType.Clear();
            txtBedType.Clear();
            txtStatus.Clear();
            rtxtAddress.Clear();
            

            cmbGender.SelectedIndex = -1;
            cmbIDProofType.SelectedIndex = -1;
            cmbRoomNumber.SelectedIndex = -1;
           

            dtpCheackIn.Value = DateTime.Today;
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {

            if (txtSearch.Text.Trim() == "")
            {
                MessageBox.Show("Please enter Customer ID or Room Number.",
                                "Search",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return;
            }

            SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\v11.0;AttachDbFilename=C:\Users\BAPS\Documents\HMS.mdf;Integrated Security=True;Connect Timeout=30");
            con.Open();


            string query = "SELECT * FROM Customer1 WHERE CustomerId = @CustomerID OR RoomNumber = @RoomNumber";

            SqlCommand cmd = new SqlCommand(query, con);

            int id;
            if (int.TryParse(txtSearch.Text.Trim(), out id))
                cmd.Parameters.AddWithValue("@CustomerID", id);
            else
                cmd.Parameters.AddWithValue("@CustomerID", -1);

            cmd.Parameters.AddWithValue("@RoomNumber", txtSearch.Text.Trim());

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();

            da.Fill(dt);

            //dgvCustomer.DataSource = dt;
            dgvCustomer.DataSource = dt;
            //dataGridView1.DataSource = dt;

            con.Close();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            lbldate.Text = DateTime.Now.ToString("dd/MM/yy");
            lbltime.Text = DateTime.Now.ToString("hh:mm:ss:tt");
        }
    }
}
