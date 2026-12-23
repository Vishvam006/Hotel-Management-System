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
    public partial class RoomManagement : Form
    {
        public RoomManagement()
        {
            InitializeComponent();
        }

        private void LoadRoomNumbers()
        {

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\v11.0;AttachDbFilename=C:\Users\BAPS\Documents\HMS.mdf;Integrated Security=True;Connect Timeout=30");
            con.Open();

            string query = "INSERT INTO Room1(RoomNumber,RoomType,FloorNo,BedType,Price,Capacity,ACType,Status,Description) VALUES (@RoomNumber,@RoomType,@FloorNo,@BedType,@Price,@Capacity,@ACType,@Status,@Description)";

            SqlCommand cmd = new SqlCommand(query, con);

            //cmd.Parameters.AddWithValue("@ID", txtID.Text);
            cmd.Parameters.AddWithValue("@RoomNumber", txtRoomNumber.Text);
            //cmd.Parameters.AddWithValue("@RoomNumber", Convert.ToInt32(cmbRoomType.Text));
            cmd.Parameters.AddWithValue("@RoomType", cmbRoomType.Text);
            cmd.Parameters.AddWithValue("@FloorNo", txtFloorNo.Text);
            cmd.Parameters.AddWithValue("@BedType",cmbBedType.Text);
            cmd.Parameters.AddWithValue("@Price",txtPrice.Text);
            cmd.Parameters.AddWithValue("@Capacity", txtCapacity.Text);
            cmd.Parameters.AddWithValue("@ACType", cmbACType.Text);
            cmd.Parameters.AddWithValue("@Status", cmbStatus.Text);
            cmd.Parameters.AddWithValue("@Description", txtDescription.Text);

            //var reader = cmd.ExecuteReader();
            cmd.ExecuteNonQuery();
            con.Close();


            MessageBox.Show("Room information Added successfully.!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

            decimal price;
            int capacity;
            int floorNo;


             if (txtRoomNumber.Text.Trim() == "")
            {
                MessageBox.Show("Please Enter a valid RoomNumber", "Validaion", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtRoomNumber.Focus();
                return;
            }
            if (cmbRoomType.SelectedIndex == -1)
            {
                MessageBox.Show("Please Enter a valid RoomType", "Validaion", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbRoomType.Focus();
                return;
            }

            if (!int.TryParse(txtFloorNo.Text.Trim(), out floorNo) || floorNo <= 0)
            {
                MessageBox.Show("Please Enter a valid Floor No.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

           /* string bedtype = cmbBedType.Text.Trim();
            if (bedtype != "singal bed" && bedtype != "double bed" && bedtype != "king bed")
            {
                MessageBox.Show("Invalid Bed Type. Please enter a valid Bed Type (single bed, double bad, king bed).", "Validation", MessageBoxButtons.OK,MessageBoxIcon.Warning);
                cmbBedType.Focus();
                return;

            }*/

            if (cmbBedType.Text == "")
            {
                MessageBox.Show("Invelid Bed Type");
                return;
            }
           
            if(!decimal.TryParse(txtPrice.Text.Trim(), out price) || price <= 0)
            {
                MessageBox.Show("Please Enter a valid room price.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPrice.Focus();
                return;
            }

            
           // if (txtCapacity.Text.Trim() == "")
            if(!int.TryParse(txtCapacity.Text, out capacity) || capacity <= 0)
            {
                MessageBox.Show("Please Enter a valid room capacity.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCapacity.Focus();
                return;
            }

           // txtID.Text = " ";
            txtRoomNumber.Text = " ";
            cmbRoomType.Text = " ";
            txtFloorNo.Text = " ";
            cmbBedType.Text = " ";
            txtPrice.Text = " ";
            txtCapacity.Text = " ";
            cmbACType.Text = " ";
            cmbStatus.Text = " ";
            txtDescription.Text = " ";


            //MessageBox.Show("Room information Added successfully.!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
            Dashboard db = new Dashboard();
            db.Show();

        }

        private void btnDelete_Click(object sender, EventArgs e)
        {

            if (txtID.Text.Trim() == "")
            {
                MessageBox.Show("Please enter ID.");
                txtID.Focus();
                return;
            }


            SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\v11.0;AttachDbFilename=C:\Users\BAPS\Documents\HMS.mdf;Integrated Security=True;Connect Timeout=30");
            con.Open();

            string checkQuery = "SELECT COUNT(*) FROM Customer1 WHERE RoomNumber = @RoomNumber";

            SqlCommand checkCmd = new SqlCommand(checkQuery, con);
            checkCmd.Parameters.AddWithValue("@RoomNumber", txtRoomNumber.Text);

            int count = Convert.ToInt32(checkCmd.ExecuteScalar());

            if (count > 0)
            {
                MessageBox.Show(
                    "This room cannot be deleted because it is assigned to a customer.",
                    "Cannot Delete Room",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                con.Close();
                return;
            }
            // Delete room
            string deleteQuery = "DELETE FROM Room1 WHERE RoomNumber = @RoomNumber";

            SqlCommand deleteCmd = new SqlCommand(deleteQuery, con);
            deleteCmd.Parameters.AddWithValue("@RoomNumber", txtRoomNumber.Text);

            int rows = deleteCmd.ExecuteNonQuery();

            if (rows > 0)
            {
                MessageBox.Show(
                    "Room deleted successfully.",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Room not found.");
            }

            con.Close();

           /* string query = "DELETE FROM Room1 WHERE ID = @ID";
            SqlCommand cmd = new SqlCommand(query, con);

            cmd.Parameters.AddWithValue("@ID", txtID.Text);

            //var reader = cmd.ExecuteReader();
            int rows = cmd.ExecuteNonQuery();

            if (rows > 0)
            {
                MessageBox.Show("Deleted successfully.");
            }
            else
            {
                MessageBox.Show("ID not found.");
            }
            //cmd.ExecuteNonQuery();
            con.Close();*/
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

            if (txtID.Text.Trim() == "")
            {
                MessageBox.Show("Please enter ID.");
                txtID.Focus();
                return;
            }


            SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\v11.0;AttachDbFilename=C:\Users\BAPS\Documents\HMS.mdf;Integrated Security=True;Connect Timeout=30");
            con.Open();

            string query = "DELETE FROM Room1 WHERE ID = @ID";
            SqlCommand cmd = new SqlCommand(query, con);

            cmd.Parameters.AddWithValue("@ID", txtID.Text);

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

            txtID.Text = " ";
            txtRoomNumber.Text = " ";
            cmbRoomType.Text = " ";
            txtFloorNo.Text = " ";
            cmbBedType.Text = " ";
            txtPrice.Text = " ";
            txtCapacity.Text = " ";
            cmbACType.Text = " ";
            cmbStatus.Text = " ";
            txtDescription.Text = " ";
        }

        private void btnShowAll_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\v11.0;AttachDbFilename=C:\Users\BAPS\Documents\HMS.mdf;Integrated Security=True;Connect Timeout=30");
            con.Open();

            string query = "SELECT * FROM Room1";
            SqlCommand cmd = new SqlCommand(query, con);

            var reader = cmd.ExecuteReader();
         

            //dataGridView1.Rows.Add(RoomNumber, RoomType, FloorNo, BedType, Price, Capacity, ACType, Status, Description);

            DataTable table = new DataTable();
            table.Load(reader);

            dataGridView1.DataSource = table;

            con.Close();
        }
        private void RoomManagement_Load(object sender, EventArgs e)
        {
            dataGridView1.RowTemplate.Height = 30;
            dataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

            dataGridView1.Columns["Description"].FillWeight = 5000;
            dataGridView1.Columns["RoomNumber"].FillWeight = 70;
            dataGridView1.Columns["Price"].FillWeight = 80;
            //dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\v11.0;AttachDbFilename=C:\Users\BAPS\Documents\HMS.mdf;Integrated Security=True;Connect Timeout=30");
            con.Open();

            string query = @"UPDATE Room1 SET RoomType = @RoomType, FloorNo = @FloorNo, BedType = @BedType,Price = @Price,Capacity = @Capacity,Status = @Status,Description = @Description WHERE ID = @ID"; //RoomID = @RoomID
            SqlCommand cmd = new SqlCommand(query, con);

            cmd.Parameters.AddWithValue("@ID", txtID.Text);
            cmd.Parameters.AddWithValue("@RoomNumber", txtRoomNumber.Text);
            cmd.Parameters.AddWithValue("@RoomType", cmbRoomType.Text);
            cmd.Parameters.AddWithValue("@FloorNo", txtFloorNo.Text);
            cmd.Parameters.AddWithValue("@BedType", cmbBedType.Text);
            cmd.Parameters.AddWithValue("@Price", txtPrice.Text);
            cmd.Parameters.AddWithValue("@Capacity", txtCapacity.Text);
            cmd.Parameters.AddWithValue("@ACType", cmbACType.Text);
            cmd.Parameters.AddWithValue("@Status", cmbStatus.Text);
            cmd.Parameters.AddWithValue("@Description", txtDescription.Text);

            var reader = cmd.ExecuteReader();
            //cmd.ExecuteNonQuery();
            con.Close();

            MessageBox.Show("Room information Updated successfully.!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

          /*  LoadRoomData();    // Refresh DataGridView
            ClearFields();     // Clear all textboxes and comboboxes
            txtSearch.Focus(); */// Optional


        }

        private void btnFetch_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\v11.0;AttachDbFilename=C:\Users\BAPS\Documents\HMS.mdf;Integrated Security=True;Connect Timeout=30");
            con.Open();

            string query = "SELECT * FROM Room1 WHERE ID = @ID";
            SqlCommand cmd = new SqlCommand(query, con);

            cmd.Parameters.AddWithValue("@ID", txtID.Text);
          

            var reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                txtRoomNumber.Text = reader["RoomNumber"].ToString();
                cmbRoomType.Text = reader["RoomType"].ToString();
                txtFloorNo.Text = reader["FloorNo"].ToString();
                cmbBedType.Text = reader["BedType"].ToString();
                txtPrice.Text = reader["Price"].ToString();
                txtCapacity.Text = reader["Capacity"].ToString();
                cmbACType.Text = reader["ACType"].ToString();
                cmbStatus.Text = reader["Status"].ToString();
                txtDescription.Text = reader["Description"].ToString();
            }
            else
            {
                MessageBox.Show("No record found !", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            //cmd.ExecuteNonQuery();
            con.Close();

        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\v11.0;AttachDbFilename=C:\Users\BAPS\Documents\HMS.mdf;Integrated Security=True;Connect Timeout=30");
            con.Open();

            string query = "SELECT * FROM Room1 WHERE Id = @id OR RoomNumber = @room";

            SqlCommand cmd = new SqlCommand(query, con);

            int id;
            if (int.TryParse(txtSearch.Text.Trim(), out id))
                cmd.Parameters.AddWithValue("@id", id);
            else
                cmd.Parameters.AddWithValue("@id", -1);

            cmd.Parameters.AddWithValue("@room", txtSearch.Text.Trim());

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();

            da.Fill(dt);

            //dgvCustomer.DataSource = dt;
            //dgvCustomer.DataSource = dt;
            dataGridView1.DataSource = dt;

            con.Close();
            /*SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\v11.0;AttachDbFilename=C:\Users\BAPS\Documents\HMS.mdf;Integrated Security=True;Connect Timeout=30");
            con.Open();

            SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Room1 WHERE RoomNumber = '" + txtSearch.Text + "'", con);

            DataTable dt = new DataTable();

            da.Fill(dt);

            dataGridView1.DataSource = dt;

            con.Close();*/

        }

        private void ClearFields()
        {
            txtID.Clear();
            txtRoomNumber.Clear();
            txtPrice.Clear();
            txtFloorNo.Clear();

            cmbRoomType.SelectedIndex = -1;
            cmbBedType.SelectedIndex = -1;
           // txtFloorNo.SelectedIndex = -1;
            cmbStatus.SelectedIndex = -1;
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtID.Clear();          // If you have a Room ID textbox
            txtRoomNumber.Clear();
            txtPrice.Clear();
            txtDescription.Clear();
            txtFloorNo.Clear();
            txtCapacity.Clear();

            cmbRoomType.SelectedIndex = -1;
            cmbBedType.SelectedIndex = -1;
            cmbACType.SelectedIndex = -1;
            cmbStatus.SelectedIndex = -1;

            //nudCapacity.Value = 1;      // If using NumericUpDown

            //pictureBoxRoom.Image = null; // Clear room image (if using PictureBox)

            txtRoomNumber.Focus();      // Cursor returns to Room Number
        }

        private void RoomManagement_Load_1(object sender, EventArgs e)
        {

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            lbldate.Text = DateTime.Now.ToString("dd/MM/yy");
            lbltime.Text = DateTime.Now.ToString("hh:mm:ss:tt");
        }


    }
}
