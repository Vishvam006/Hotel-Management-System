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
    public partial class CheckOut : Form
    {
        public CheckOut()
        {
            InitializeComponent();
        }

        private void CheckOut_Load(object sender, EventArgs e)
        {
            cmbPaymentMethod.Items.Clear();
            cmbPaymentMethod.Items.Add("Cash");
            cmbPaymentMethod.Items.Add("Card");
            cmbPaymentMethod.Items.Add("UPI");

            cmbPaymentStatus.Items.Clear();
            cmbPaymentStatus.Items.Add("Paid");
            cmbPaymentStatus.Items.Add("Pending");

            LoadCheckInID();
        }

       
        private void LoadCheckInID()
        {
            cmbCheckInID.Items.Clear();

            SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\v11.0;AttachDbFilename=C:\Users\BAPS\Documents\HMS.mdf;Integrated Security=True;Connect Timeout=30");
            con.Open();

          
            SqlCommand cmd = new SqlCommand("SELECT CheckInID FROM CheckIn WHERE CheckInID = CheckInID",con);
           // cmd.Parameters.AddWithValue("@CheckInID", cmbCheckInID.Text);

            SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                cmbCheckInID.Items.Add(dr["CheckInID"].ToString());
            }
            dr.Close();
            con.Close();
        }

        private void cmbCheckInID_SelectedIndexChanged(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\v11.0;AttachDbFilename=C:\Users\BAPS\Documents\HMS.mdf;Integrated Security=True;Connect Timeout=30");
            con.Open();

            SqlCommand cmd = new SqlCommand(@"SELECT CustomerID, CustomerName, RoomNumber, RoomType, ActualCheckInDate, TotalDays, TotalAmount FROM CheckIn WHERE Status = 'Checked In'", con);

            cmd.Parameters.AddWithValue("@CheckInID", cmbCheckInID.Text);

            SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                txtCustomerID.Text = dr["CustomerID"].ToString();
                txtCustomerName.Text = dr["CustomerName"].ToString();
                txtRoomNumber.Text = dr["RoomNumber"].ToString();
                txtRoomType.Text = dr["RoomType"].ToString();
                txtTodaysCheckIn.Text = dr["ActualCheckInDate"].ToString();
                txtTotalDays.Text = dr["TotalDays"].ToString();
                txtTotalAmount.Text = dr["TotalAmount"].ToString();
            }
            dr.Close();
            con.Close();
        }

        private void LoadCustomerName()
        {
            SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\v11.0;AttachDbFilename=C:\Users\BAPS\Documents\HMS.mdf;Integrated Security=True;Connect Timeout=30");
            con.Open();
            SqlCommand cmd = new SqlCommand("SELECT CustomerName FROM Customer1 WHERE CustomerID = @id", con);
            cmd.Parameters.AddWithValue("@id", txtCustomerID.Text);

            SqlDataReader dr = cmd.ExecuteReader();
            if (dr.Read())
            {
                txtCustomerName.Text = dr["CustomerName"].ToString();
            }
            dr.Close();
            con.Close();
        }

        private void LoadRoomType()
        {


            SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\v11.0;AttachDbFilename=C:\Users\BAPS\Documents\HMS.mdf;Integrated Security=True;Connect Timeout=30");

            SqlCommand cmd = new SqlCommand("SELECT RoomType FROM Room1 WHERE RoomNumber = @room", con);
            cmd.Parameters.AddWithValue("@room", txtRoomNumber.Text);

            con.Open();

            SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                txtRoomType.Text = dr["RoomType"].ToString();
            }

            dr.Close();
            con.Close();
        }

        private void CalculateTotal()
        {

        }

        private void dtpCheckOutDate_ValueChanged(object sender, EventArgs e)
        {
           
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
            Dashboard db = new Dashboard();
            db.Show();
        }

        private void btnCheckOut_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\v11.0;AttachDbFilename=C:\Users\BAPS\Documents\HMS.mdf;Integrated Security=True;Connect Timeout=30");
            con.Open();

            SqlCommand cmd = new SqlCommand(@"INSERT INTO CheckOut (CheckInID, CustomerID, CustomerName, RoomNumber, RoomType, TodaysCheckIn, CheckOutDate, TotalDays, TotalAmount, PaymetMethod, PaymentStatus) VALUES (@CheckInID, @CustomerID, @CustomerName, @RoomNumber, @RoomType, @TodaysCheckIn, @CheckOutDate, @TotalDays, @TotalAmount, @PaymentMethod, @PaymentStatus)", con);

            //cmd.Parameters.AddWithValue("@CheckOutID", txtCheckOutID.Text);
            cmd.Parameters.AddWithValue("@CheckInID", Convert.ToInt32(cmbCheckInID.Text));
            cmd.Parameters.AddWithValue("@CustomerID", Convert.ToInt32(txtCustomerID.Text));
            cmd.Parameters.AddWithValue("@CustomerName", txtCustomerName.Text);
            cmd.Parameters.AddWithValue("@RoomNumber", Convert.ToInt32(txtRoomNumber.Text));
            cmd.Parameters.AddWithValue("@RoomType", txtRoomType.Text);
            cmd.Parameters.AddWithValue("@TodaysCheckIn", txtTodaysCheckIn.Text);
            cmd.Parameters.AddWithValue("@CheckOutDate", dtpCheckOutDate.Value);
            cmd.Parameters.AddWithValue("@TotalDays", Convert.ToInt32(txtTotalDays.Text));
            cmd.Parameters.AddWithValue("@TotalAmount", Convert.ToDecimal(txtTotalAmount.Text));
            cmd.Parameters.AddWithValue("@PaymentMethod", cmbPaymentMethod.Text);
            cmd.Parameters.AddWithValue("@PaymentStatus", cmbPaymentStatus.Text);

            cmd.ExecuteNonQuery();
            con.Close();

            //Update Room Status to Available
            SqlCommand cmdRoom = new SqlCommand("UPDATE Room1 SET Status='Available' WHERE RoomNumber=@RoomNumber", con);
            cmdRoom.Parameters.AddWithValue("@RoomNumber", txtRoomNumber.Text);

            con.Open();
            cmdRoom.ExecuteNonQuery();
            con.Close();
            
            //success
            MessageBox.Show("Customer Checked In Successfully.", "Check-In", MessageBoxButtons.OK, MessageBoxIcon.Information);

            ClearFields();
            //Update Reservation Status to Checked out

            /*SqlCommand cmdReservation = new SqlCommand("UPDATE Reservation SET Status='Checked Out' WHERE ReservationID=@ReservationID", con);

            cmdReservation.Parameters.AddWithValue("@ReservationID", cmbReservationID.Text);

            con.Open();
            cmdReservation.ExecuteNonQuery();
            con.Close();*/
        }

        private void ClearFields()
        {
            txtCheckOutID.Clear();
            txtCustomerID.Clear();
            txtCustomerName.Clear();
            txtRoomNumber.Clear();
            txtRoomType.Clear();
            txtTodaysCheckIn.Clear();
            txtTotalAmount.Clear();
            txtTotalDays.Clear();

            cmbCheckInID.SelectedIndex = -1;
            cmbPaymentMethod.SelectedIndex = -1;
            cmbPaymentStatus.SelectedIndex = -1;

            dtpCheckOutDate.Value = DateTime.Now;

        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtCheckOutID.Clear();
            txtCustomerID.Clear();
            txtCustomerName.Clear();
            txtRoomNumber.Clear();
            txtRoomType.Clear();
            txtTodaysCheckIn.Clear();
            txtTotalAmount.Clear();
            txtTotalDays.Clear();

            cmbCheckInID.SelectedIndex = -1;
            cmbPaymentMethod.SelectedIndex = -1;
            cmbPaymentStatus.SelectedIndex = -1;

            dtpCheckOutDate.Value = DateTime.Now;
        }

        private void btnShowAll_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\v11.0;AttachDbFilename=C:\Users\BAPS\Documents\HMS.mdf;Integrated Security=True;Connect Timeout=30");
            con.Open();

            string query = "SELECT * FROM CheckOut";
            SqlCommand cmd = new SqlCommand(query, con);

            var reader = cmd.ExecuteReader();

            DataTable table = new DataTable();
            table.Load(reader);

            dgvcheckout.DataSource = table;

            con.Close();
        }

        private void LoadCheckOutData()
        {
            SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\v11.0;AttachDbFilename=C:\Users\BAPS\Documents\HMS.mdf;Integrated Security=True;Connect Timeout=30");

            try
            {
                con.Open();

                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM CheckOut", con);

                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvcheckout.DataSource = dt;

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

        private void btnSearch_Click(object sender, EventArgs e)
        {

            string search = txtSearch.Text.Trim();

            if (search == "")
            {
                LoadCheckOutData();
                return;
            }

            SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\v11.0;AttachDbFilename=C:\Users\BAPS\Documents\HMS.mdf;Integrated Security=True;Connect Timeout=30");
            con.Open();

            string query = @"SELECT CheckOutID, CheckInID, CustomerName, RoomNumber, TodaysCheckIn, CheckOutDate, TotalDays, TotalAmount, PaymetMethod, PaymentStatus FROM CheckOut WHERE  CAST(CheckOutID AS NVARCHAR) LIKE @Search OR CAST(RoomNumber AS NVARCHAR) LIKE @Search OR CustomerName LIKE @Search ORDER BY CheckOutID DESC";

            SqlCommand cmd = new SqlCommand(query, con);

            cmd.Parameters.AddWithValue("@Search", "%" + search + "%");

            SqlDataAdapter da = new SqlDataAdapter(cmd);

            DataTable dt = new DataTable();

            da.Fill(dt);

            //dgvCheckOut.DataSource = dt;

            dgvcheckout.DataSource = dt;

            if (dt.Rows.Count == 0)
            {
                MessageBox.Show("No record found.");
            }
            
            /*SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\v11.0;AttachDbFilename=C:\Users\BAPS\Documents\HMS.mdf;Integrated Security=True;Connect Timeout=30");
            con.Open();

            string query = "SELECT * FROM CheckOut WHERE CheckOutID = @CheckInID OR RoomNumber = @RoomNumber OR CustomerName = @CustomerName";
            SqlCommand cmd = new SqlCommand(query, con);

            int id;
            if (int.TryParse(txtSearch.Text.Trim(), out id))
                cmd.Parameters.AddWithValue("@CheckInID", id);
            else
                cmd.Parameters.AddWithValue("@CheckInID", -1);

            cmd.Parameters.AddWithValue("RoomNumber", txtRoomNumber.Text.Trim());
            cmd.Parameters.AddWithValue("@CustomerName", txtCustomerName.Text.Trim());

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();

            da.Fill(dt);
            dgvcheckout.DataSource = dt;

            con.Close();*/
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            lbldate.Text = DateTime.Now.ToString("dd/MM/yy");
            lbltime.Text = DateTime.Now.ToString("hh:mm:ss:tt");
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (txtCheckOutID.Text.Trim() == "")
            {
                MessageBox.Show("Please enter ID.");
                txtCheckOutID.Focus();
                return;
            }

            SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\v11.0;AttachDbFilename=C:\Users\BAPS\Documents\HMS.mdf;Integrated Security=True;Connect Timeout=30");
            con.Open();

            string query = "DELETE FROM CheckOut WHERE CheckOutID = @CheckOutID";
            SqlCommand cmd = new SqlCommand(query, con);

            cmd.Parameters.AddWithValue("@CheckOutID", txtCheckOutID.Text);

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
        }

        private void btnFetch_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\v11.0;AttachDbFilename=C:\Users\BAPS\Documents\HMS.mdf;Integrated Security=True;Connect Timeout=30");
            con.Open();

            string query = "SELECT * FROM CheckOut WHERE CheckOutID = @CheckOutID";
            SqlCommand cmd = new SqlCommand(query, con);

            cmd.Parameters.AddWithValue("@CheckOutID", txtCheckOutID.Text);

            var reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                cmbCheckInID.Text = reader["CheckInID"].ToString();
                txtCustomerID.Text = reader["CustomerID"].ToString();
                txtCustomerName.Text = reader["CustomerName"].ToString();
                txtRoomNumber.Text = reader["RoomNumber"].ToString();
                txtRoomType.Text = reader["RoomType"].ToString();
                txtTodaysCheckIn.Text = reader["TodaysCheckIn"].ToString();
                txtTotalAmount.Text = reader["TotalAmount"].ToString();
                txtTotalDays.Text = reader["TotalDays"].ToString();
               //cmbPaymentMethod.Text = reader["PaymentMethod"].ToString();
              //cmbPaymentStatus.Text = reader["PaymentStatus"].ToString();
            }
            else
            {
                MessageBox.Show("No record found !", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            con.Close();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\v11.0;AttachDbFilename=C:\Users\BAPS\Documents\HMS.mdf;Integrated Security=True;Connect Timeout=30");
            string query = @"UPDATE CheckOut Set CheckInID = @CheckInID, CustomerID = @CustomerID, CustomerName = @CustomerName, RoomNumber = @RoomType, RoomType = @RoomType, TodaysCheckIn = @TodaysCheckIn, CheckOutDate = @CheckOutDate, TotalDays = @TotalDays, TotalAmount = @TotalAmount, PaymentMethod = @PaymentMethod, PaymentStatus = @PaymentStatus WHERE CheckOutID = @CheckOutID";
            SqlCommand cmd = new SqlCommand(query, con);

            cmd.Parameters.AddWithValue("@CheckOutID", txtCheckOutID.Text);

            cmd.Parameters.AddWithValue("@CheckInID", cmbCheckInID.Text);

            cmd.Parameters.AddWithValue("@CustomerID", txtCustomerID.Text);

            cmd.Parameters.AddWithValue("@CustomerName", txtCustomerName.Text);

            cmd.Parameters.AddWithValue("@RoomNumber", txtRoomNumber.Text);

            cmd.Parameters.AddWithValue("@RoomType", txtRoomType.Text);

            cmd.Parameters.AddWithValue("@TodaysCheckIn", txtTodaysCheckIn.Text);

            cmd.Parameters.AddWithValue("@CheckOutDate", dtpCheckOutDate.Value);

            cmd.Parameters.AddWithValue("@TotalDays", txtTotalDays.Text);

            cmd.Parameters.AddWithValue("@TotalAmount", txtTotalAmount.Text);

            cmd.Parameters.AddWithValue("@PaymentMethod", cmbPaymentMethod.Text);

            cmd.Parameters.AddWithValue("@PaymentStatus", cmbPaymentStatus.Text);

            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();

            MessageBox.Show("Customer Check-Out datails Updeted Successfully.", "Update", MessageBoxButtons.OK, MessageBoxIcon.Information);

        }


    }
}
