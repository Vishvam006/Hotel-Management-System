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
    public partial class Reservation : Form
    {
        public Reservation()
        {
            InitializeComponent();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
            Dashboard db = new Dashboard();
            db.Show();
        }

       

        private void Reservation_Load(object sender, EventArgs e)
        {
            cmbStatus.Items.Clear();

            cmbStatus.Items.Add("Reserved");
            cmbStatus.Items.Add("Cancelled");

            cmbStatus.SelectedIndex = 0;

            LoadCustomerID();
            LoadRoomNumber();
        }

        private void LoadCustomerID()
        {

            cmbCustomerID.Items.Clear();

            SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\v11.0;AttachDbFilename=C:\Users\BAPS\Documents\HMS.mdf;Integrated Security=True;Connect Timeout=30");

            con.Open();

            SqlCommand cmd = new SqlCommand("SELECT CustomerID FROM Customer1 WHERE CustomerID = CustomerID", con);

            SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                cmbCustomerID.Items.Add(dr["CustomerID"].ToString());
            }
            dr.Close();
            con.Close();
        }

      
        
        private void cmbCustomerID_SelectedIndexChanged(object sender, EventArgs e)
        {
            //cmbCustomerID.Items.Clear();

            SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\v11.0;AttachDbFilename=C:\Users\BAPS\Documents\HMS.mdf;Integrated Security=True;Connect Timeout=30");
            con.Open();

            SqlCommand cmd = new SqlCommand("SELECT CustomerName FROM Customer1 WHERE CustomerID = @CustomerID;", con);

            cmd.Parameters.AddWithValue("@CustomerID", cmbCustomerID.Text);

            SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                txtCustomerName.Text = dr["CustomerName"].ToString();
            }

            dr.Close();
            con.Close();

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

        private void cmbRoomNumber_SelectedIndexChanged(object sender, EventArgs e)
        {

            //cmbRoomNumber.Items.Clear();

            SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\v11.0;AttachDbFilename=C:\Users\BAPS\Documents\HMS.mdf;Integrated Security=True;Connect Timeout=30");
            con.Open();

            SqlCommand cmd = new SqlCommand("SELECT RoomType,Price FROM Room1 WHERE RoomNumber=@RoomNumber", con);

            cmd.Parameters.AddWithValue("@RoomNumber", cmbRoomNumber.Text);

            SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                txtRoomType.Text = dr["RoomType"].ToString();
                txtPrice.Text = dr["Price"].ToString();
                
            }

            dr.Close();
            con.Close();          
        }

        private void CalculateDays()
        {
            int days = (dtpCheckOutDate.Value - dtpCheckInDate.Value).Days;

            if (days < 1)
                days = 1;

            txtTotalDays.Text = days.ToString();
        }

        private void dtpCheckIn_ValueChanged(object sender, EventArgs e)
        {
            CalculateDays();
            CalculateAmount();
        }

        private void dtpCheckOut_ValueChanged(object sender, EventArgs e)
        {
            CalculateDays();
            CalculateAmount();
        }

        private void CalculateAmount()
        {
            

            if (txtPrice.Text != "" && txtTotalDays.Text != "")
            {
                double price = Convert.ToDouble(txtPrice.Text);
                int days = Convert.ToInt32(txtTotalDays.Text);

                txtTotalAmount.Text = (price * days).ToString();
            }           
        }

        private void btnExit_Click_1(object sender, EventArgs e)
        {
            this.Close();
            Dashboard db = new Dashboard();
            db.Show();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {

        }

        private void btnReserved_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\v11.0;AttachDbFilename=C:\Users\BAPS\Documents\HMS.mdf;Integrated Security=True;Connect Timeout=30");

            string query = "INSERT INTO Reservation(CustomerID,CustomerName,RoomNumber,RoomType,ReservationDate,CheckInDate,CheckOutDate,Adults,Children,TotalDays,TotalAmount,Status,Remarks) VALUES (@CustomerID,@CustomerName,@RoomNumber,@RoomType,@ReservationDate,@CheckInDate,@CheckOutDate,@Adults,@Children,@TotalDays,@TotalAmount,@Status,@Remarks)";
            SqlCommand cmd = new SqlCommand(query,con);

            //cmd.Parameters.AddWithValue("@ReservationID", txtReservationID.Text);
            cmd.Parameters.AddWithValue("@CustomerID", cmbCustomerID.Text);

            cmd.Parameters.AddWithValue("@CustomerName", txtCustomerName.Text);

            cmd.Parameters.AddWithValue("@RoomNumber", cmbRoomNumber.Text);

            cmd.Parameters.AddWithValue("@RoomType", txtRoomType.Text);

            cmd.Parameters.AddWithValue("@ReservationDate", dtpReservationDate.Value);

            cmd.Parameters.AddWithValue("@CheckInDate", dtpCheckInDate.Value);

            cmd.Parameters.AddWithValue("@CheckOutDate", dtpCheckOutDate.Value);

            cmd.Parameters.AddWithValue("@Adults", numAdults.Value);

            cmd.Parameters.AddWithValue("@Children", numChildren.Value);

            cmd.Parameters.AddWithValue("@TotalDays", txtTotalDays.Text);

            cmd.Parameters.AddWithValue("@TotalAmount", txtTotalAmount.Text);

            cmd.Parameters.AddWithValue("@Status", cmbStatus.Text);

            cmd.Parameters.AddWithValue("@Remarks", txtRemarks.Text);

            con.Open();

            cmd.ExecuteNonQuery();

            con.Close();

            MessageBox.Show("Reservation Added Successfully.","Success", MessageBoxButtons.OK,MessageBoxIcon.Information);

        }

        private void btnShowAll_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\v11.0;AttachDbFilename=C:\Users\BAPS\Documents\HMS.mdf;Integrated Security=True;Connect Timeout=30");
            con.Open();

            string query = "SELECT * FROM Reservation";
            SqlCommand cmd = new SqlCommand(query, con);

            var reader = cmd.ExecuteReader();

            DataTable table = new DataTable();
            table.Load(reader);

            dataGridView1.DataSource = table;
            

            con.Close();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {

            SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\v11.0;AttachDbFilename=C:\Users\BAPS\Documents\HMS.mdf;Integrated Security=True;Connect Timeout=30");
            string query = @"UPDATE Reservation SET CustomerID = @CustomerID, CustomerName = @CustomerName, RoomNumber = @RoomNumber, RoomType = @RoomType, ReservationDate = @ReservationDate, CheckInDate = @CheckInDate, CheckOutDate = @CheckOutDate, Adults = @Adults, Children = @Children, TotalDays = @TotalDays, TotalAmount = @TotalAmount, Status = @Status, Remarks = @Remarks WHERE ReservationID = @ReservationID";
            SqlCommand cmd = new SqlCommand(query, con);

            cmd.Parameters.AddWithValue("@ReservationID", txtReservationID.Text);

            cmd.Parameters.AddWithValue("@CustomerID", cmbCustomerID.Text);

            cmd.Parameters.AddWithValue("@CustomerName", txtCustomerName.Text);

            cmd.Parameters.AddWithValue("@RoomNumber", cmbRoomNumber.Text);

            cmd.Parameters.AddWithValue("@RoomType", txtRoomType.Text);

            cmd.Parameters.AddWithValue("@ReservationDate", dtpReservationDate.Value);

            cmd.Parameters.AddWithValue("@CheckInDate", dtpCheckInDate.Value);

            cmd.Parameters.AddWithValue("@CheckOutDate", dtpCheckOutDate.Value);

            cmd.Parameters.AddWithValue("@Adults", numAdults.Value);

            cmd.Parameters.AddWithValue("@Children", numChildren.Value);

            cmd.Parameters.AddWithValue("@TotalDays", txtTotalDays.Text);

            cmd.Parameters.AddWithValue("@TotalAmount", txtTotalAmount.Text);

            cmd.Parameters.AddWithValue("@Status", cmbStatus.Text);

            cmd.Parameters.AddWithValue("@Remarks", txtRemarks.Text);

            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();

            MessageBox.Show("Customer datails Updeted Successfully.", "Update", MessageBoxButtons.OK, MessageBoxIcon.Information);

        }

        private void btnFetch_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\v11.0;AttachDbFilename=C:\Users\BAPS\Documents\HMS.mdf;Integrated Security=True;Connect Timeout=30");
            con.Open();

            string query = "SELECT * FROM Reservation WHERE ReservationID = @ReservationID";
            SqlCommand cmd = new SqlCommand(query, con);

            cmd.Parameters.AddWithValue("@ReservationID",txtReservationID.Text );


            var reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                cmbCustomerID.Text = reader["CustomerID"].ToString();
                txtCustomerName.Text = reader["CustomerName"].ToString();
                cmbRoomNumber.Text = reader["RoomNumber"].ToString();
                cmbStatus.Text = reader["Status"].ToString();               
                txtRemarks.Text = reader["Remarks"].ToString();
                txtTotalAmount.Text = reader["TotalAmount"].ToString();
                txtTotalDays.Text = reader["TotalDays"].ToString();
                dtpReservationDate.Text = reader["ReservationDate"].ToString();
                dtpCheckInDate.Text = reader["CheckInDate"].ToString();
                dtpCheckOutDate.Text = reader["CheckOutDate"].ToString();
                numAdults.Text = reader["Adults"].ToString();
                numChildren.Text = reader["Children"].ToString();
                
            }
            else
            {
                MessageBox.Show("No record found !", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            
            con.Close();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (txtReservationID.Text.Trim() == "")
            {
                MessageBox.Show("Please enter ID.");
                txtReservationID.Focus();
                return;
            }

            SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\v11.0;AttachDbFilename=C:\Users\BAPS\Documents\HMS.mdf;Integrated Security=True;Connect Timeout=30");
            con.Open();

            string query = "DELETE FROM Reservation WHERE ReservationID = @ReservationID";
            SqlCommand cmd = new SqlCommand(query, con);

            cmd.Parameters.AddWithValue("@ReservationID", txtReservationID.Text);

            //var reader = cmd.ExecuteReader();
            int rows = cmd.ExecuteNonQuery();

            if (rows > 0)
            {
                MessageBox.Show("Deleted successfully.", "Delete", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("ID not found.", "Delete", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
            }
            //cmd.ExecuteNonQuery();
            con.Close();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {              

            // Reservation ID
            txtReservationID.Clear();

            // Customer
            cmbCustomerID.SelectedIndex = -1;
            txtCustomerName.Clear();

            // Room
            cmbRoomNumber.SelectedIndex = -1;
            txtRoomType.Clear();
            txtPrice.Clear();

            // Dates
            dtpReservationDate.Value = DateTime.Today;
            dtpCheckInDate.Value = DateTime.Today;
            dtpCheckOutDate.Value = DateTime.Today;

            // Guests
            numAdults.Value = 1;
            numChildren.Value = 0;

            // Calculation
            txtTotalDays.Clear();
            txtTotalAmount.Clear();

            // Status
            cmbStatus.SelectedIndex = 0;   // Reserved

            // Remarks
            txtRemarks.Clear();

            // Move cursor to Customer ID
            cmbCustomerID.Focus();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {

            string search = txtSearch.Text.Trim();

            if (search == "")
            {
                LoadReservationData();
                return;
            }

            SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\v11.0;AttachDbFilename=C:\Users\BAPS\Documents\HMS.mdf;Integrated Security=True;Connect Timeout=30");
            con.Open();
            string query = @"SELECT ReservationID, CustomerID, CustomerName, RoomNumber, RoomType, ReservationDate, CheckInDate, CheckOutDate, Adults, Children, TotalDays FROM Reservation WHERE CAST(ReservationID AS VARCHAR(20)) LIKE @Search OR CustomerName LIKE @Search OR CAST(RoomNumber AS VARCHAR(20)) LIKE @Search";
                 
             using (SqlCommand cmd = new SqlCommand(query, con))
             {
                 cmd.Parameters.AddWithValue("@Search", "%" + search + "%");

                 SqlDataAdapter da = new SqlDataAdapter(cmd);
                 DataTable dt = new DataTable();
                 da.Fill(dt);

                 dataGridView1.DataSource = dt;
             }
        }

        private void LoadReservationData()
        {
            SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\v11.0;AttachDbFilename=C:\Users\BAPS\Documents\HMS.mdf;Integrated Security=True;Connect Timeout=30");

            try
            {
                con.Open();

                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Reservation", con);

                DataTable dt = new DataTable();
                da.Fill(dt);

                dataGridView1.DataSource = dt;               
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

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (txtReservationID.Text.Trim() == "")
            {
                MessageBox.Show("Please enter ID.");
                txtReservationID.Focus();
                return;
            }


            SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\v11.0;AttachDbFilename=C:\Users\BAPS\Documents\HMS.mdf;Integrated Security=True;Connect Timeout=30");
            con.Open();

            string query = "DELETE FROM Reservation WHERE ReservationID = @ReservationID";
            SqlCommand cmd = new SqlCommand(query, con);

            cmd.Parameters.AddWithValue("@ReservationID", txtReservationID.Text);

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

        private void dtpReservationDate_ValueChanged(object sender, EventArgs e)
        {
            //lblReservationDate.Text = DateTime.("dd MM yyyy");
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            lbldate.Text = DateTime.Now.ToString("dd/MM/yy");
            lbltime.Text = DateTime.Now.ToString("hh:mm:ss:tt");
        }
    }
}
