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
    public partial class CheckIn1 : Form
    {
        public CheckIn1()
        {
            InitializeComponent();
        }

        private void CheckIn1_Load(object sender, EventArgs e)
        {
            txtStatus.Text = "Checked In";

            LoadReservation();
            LoadCheckInData();

            btnShow.PerformClick();

        }

        private void LoadReservation()
        {
            cmbReservationID.Items.Clear();

            SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\v11.0;AttachDbFilename=C:\Users\BAPS\Documents\HMS.mdf;Integrated Security=True;Connect Timeout=30");
            con.Open();

            SqlCommand cmd = new SqlCommand("SELECT ReservationID FROM Reservation WHERE Status = 'Reserved'",con);

            SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                cmbReservationID.Items.Add(dr["ReservationID"].ToString());
            }
            dr.Close();
            con.Close();
            
        }

        private void cmbReservationId_SelectedIndexChanged(object sender, EventArgs e)
        {
            //cmbReservationID.Items.Clear();

            /*if (cmbReservationID.SelectedValue == null)
                return;
            int reservationID;
            if (!int.TryParse(cmbReservationID.SelectedValue.ToString(), out reservationID))
                return;*/

            SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\v11.0;AttachDbFilename=C:\Users\BAPS\Documents\HMS.mdf;Integrated Security=True;Connect Timeout=30");
            con.Open();

            SqlCommand cmd = new SqlCommand(@"SELECT CustomerID, CustomerName, RoomNumber, RoomType, ReservationDate, Adults, Children, TotalDays, TotalAmount FROM Reservation WHERE ReservationID = @ReservationID", con);
            cmd.Parameters.AddWithValue("@ReservationID", cmbReservationID.Text);

            SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                txtCustomerID.Text = dr["CustomerID"].ToString();
                txtCustomerName.Text = dr["CustomerName"].ToString();
                txtRoomType.Text = dr["RoomType"].ToString();
                txtReservationCheckInDate.Text = Convert.ToDateTime(dr["ReservationDate"]).ToShortDateString();
                txtRoomNumber.Text = dr["RoomNumber"].ToString();
                txtAdults.Text = dr["Adults"].ToString();
                txtChildren.Text = dr["Children"].ToString();
                txtTotalDays.Text = dr["TotalDays"].ToString();
                txtTotalAmount.Text = dr["TotalAmount"].ToString();
            }
            dr.Close();
            con.Close();
           
        }

        private void LoadReservationDetails()
        {   
            
        }

        private void LoadCustomerName()
        {
            
            SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\v11.0;AttachDbFilename=C:\Users\BAPS\Documents\HMS.mdf;Integrated Security=True;Connect Timeout=30");

            SqlCommand cmd = new SqlCommand("SELECT CustomerName FROM Customer1 WHERE CustomerID = @id", con);

            cmd.Parameters.AddWithValue("@id", txtCustomerID.Text);

            con.Open();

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

        private void btnReserved_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\v11.0;AttachDbFilename=C:\Users\BAPS\Documents\HMS.mdf;Integrated Security=True;Connect Timeout=30");

            //Insert into CheckIn table
            SqlCommand cmd = new SqlCommand("INSERT INTO CheckIn(CheckInID, ReservationID, CustomerID, CustomerName, RoomNumber, RoomType, ReservationCheckInDate ,CheckInDate, Adults, Children, Status, TotalDays, TotalAmount) VALUES (@CheckInID, @ReservationID, @CustomerID, @CustomerName, @RoomNumber, @RoomType, @ReservationCheckInDate ,@CheckInDate, @Adults, @Children, @Status, @TotalDays, @TotalAmount)", con);

            cmd.Parameters.AddWithValue("@CheckInID", txtCheckInID.Text);
            cmd.Parameters.AddWithValue("@ReservationID", cmbReservationID.Text);
            cmd.Parameters.AddWithValue("@CustomerID", txtCustomerID.Text);
            cmd.Parameters.AddWithValue("@CustomerName", txtCustomerName.Text);
            cmd.Parameters.AddWithValue("@RoomNumber", txtRoomNumber.Text);
            cmd.Parameters.AddWithValue("@RoomType", txtRoomType.Text);
            cmd.Parameters.AddWithValue("@ReservationCheckInDate", txtReservationCheckInDate.Text);
            cmd.Parameters.AddWithValue("@CheckInDate", dtpActualCheckInDate.Value);
            cmd.Parameters.AddWithValue("@Adults", txtAdults.Text);
            cmd.Parameters.AddWithValue("@Children", txtChildren.Text);
            cmd.Parameters.AddWithValue("@Status", txtStatus.Text);
            cmd.Parameters.AddWithValue("@TotalDays", txtTotalDays.Text);
            cmd.Parameters.AddWithValue("@TotalAmount", txtTotalAmount.Text);

            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();

            //Update Room Status to Occupied
            SqlCommand cmdRoom = new SqlCommand("UPDATE Room1 SET Status='Occupied' WHERE RoomNumber=@RoomNumber", con);
            cmdRoom.Parameters.AddWithValue("@RoomNumber", txtRoomNumber.Text);

            con.Open();
            cmdRoom.ExecuteNonQuery();
            con.Close();

            //Update Reservation Status to Checked In

            SqlCommand cmdReservation = new SqlCommand("UPDATE Reservation SET Status='Checked In' WHERE ReservationID=@ReservationID", con);

            cmdReservation.Parameters.AddWithValue("@ReservationID", cmbReservationID.Text);

            con.Open();
            cmdReservation.ExecuteNonQuery();
            con.Close();

            //Success message
            MessageBox.Show("Customer Checked In Successfully.", "Check-In", MessageBoxButtons.OK, MessageBoxIcon.Information);
             
            //Refresh data
           
        }


        private void LoadCheckInData()
        {
            /*SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\v11.0;AttachDbFilename=C:\Users\BAPS\Documents\HMS.mdf;Integrated Security=True;Connect Timeout=30");
            con.Open();

            SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM CheckIn", con);
            DataTable dt = new DataTable();

            da.Fill(dt);

            dgvCheckIn.DataSource = dt;

            con.Close();*/
            SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\v11.0;AttachDbFilename=C:\Users\BAPS\Documents\HMS.mdf;Integrated Security=True;Connect Timeout=30");

            SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM CheckIn", con);

            DataTable dt = new DataTable();
            da.Fill(dt);

            dgvCheckIn.DataSource = dt;
        }

        private void dgvCheckIn_CellClick(object sender,DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvCheckIn.Rows[e.RowIndex];

                txtCheckInID.Text = row.Cells["CheckInID"].Value.ToString();

                cmbReservationID.Text =
                    row.Cells["ReservationID"].Value.ToString();

                txtCustomerID.Text =
                    row.Cells["CustomerID"].Value.ToString();

                txtCustomerName.Text =
                    row.Cells["CustomerName"].Value.ToString();

                txtRoomNumber.Text =
                    row.Cells["RoomNumber"].Value.ToString();

                dtpActualCheckInDate.Value =
                    Convert.ToDateTime(row.Cells["CheckInDate"].Value);

                txtAdults.Text =
                    row.Cells["Adults"].Value.ToString();

                txtChildren.Text =
                    row.Cells["Children"].Value.ToString();

                txtStatus.Text =
                    row.Cells["Status"].Value.ToString();

                LoadCustomerName();
                LoadRoomType();
                LoadCheckInData();
            }
        }

        private void btnShowAll_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\v11.0;AttachDbFilename=C:\Users\BAPS\Documents\HMS.mdf;Integrated Security=True;Connect Timeout=30");

            SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM CheckIn", con);

            DataTable dt = new DataTable();
            da.Fill(dt);

            dgvCheckIn.DataSource = dt;
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
            Dashboard db = new Dashboard();
            db.Show();
        }

        private void ClearFields()
        {
            txtCheckInID.Clear();

            txtCustomerID.Clear();

            txtCustomerName.Clear();

            txtRoomNumber.Clear();

            txtRoomType.Clear();

            txtReservationCheckInDate.Clear();            

            txtAdults.Clear();

            txtChildren.Clear();

            txtStatus.Text = "Checked In";

            dtpActualCheckInDate.Value = DateTime.Today;

            txtTotalDays.Clear();

            txtTotalAmount.Clear();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\v11.0;AttachDbFilename=C:\Users\BAPS\Documents\HMS.mdf;Integrated Security=True;Connect Timeout=30");
            con.Open();

            string query = "SELECT * FROM CheckIn WHERE CheckInID = ReservationID OR RoomNumber = @RoomNumber";
            SqlCommand cmd = new SqlCommand(query, con);

            int id;
            if (int.TryParse(txtSearch.Text.Trim(), out id))
                cmd.Parameters.AddWithValue("@ReservationID", id);
            else
                cmd.Parameters.AddWithValue("@ReservationID", -1);

            cmd.Parameters.AddWithValue("@RoomNumber", txtSearch.Text.Trim());

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();

            da.Fill(dt);

            dgvCheckIn.DataSource = dt;

            con.Close();

        }

        private void btnChecked_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\v11.0;AttachDbFilename=C:\Users\BAPS\Documents\HMS.mdf;Integrated Security=True;Connect Timeout=30");

            //Insert into CheckIn table
            SqlCommand cmd = new SqlCommand(@"INSERT INTO CheckIn(ReservationID, CustomerID, CustomerName, RoomNumber, RoomType, ReservationCheckInDate ,ActualCheckInDate, Adults, Children, Status, TotalDays, TotalAmount) VALUES (@ReservationID, @CustomerID, @CustomerName, @RoomNumber, @RoomType, @ReservationCheckInDate ,@ActualCheckInDate, @Adults, @Children, @Status, @TotalDays, @TotalAmount)", con);

            //cmd.Parameters.AddWithValue("@CheckInID", txtCheckInID.Text);
            cmd.Parameters.AddWithValue("@ReservationID", cmbReservationID.Text);
            cmd.Parameters.AddWithValue("@CustomerID", txtCustomerID.Text);
            cmd.Parameters.AddWithValue("@CustomerName", txtCustomerName.Text);
            cmd.Parameters.AddWithValue("@RoomNumber", txtRoomNumber.Text);
            cmd.Parameters.AddWithValue("@RoomType", txtRoomType.Text);
            cmd.Parameters.AddWithValue("@ReservationCheckInDate", txtReservationCheckInDate.Text);
            cmd.Parameters.AddWithValue("@ActualCheckInDate", dtpActualCheckInDate.Value);
            cmd.Parameters.AddWithValue("@Adults", txtAdults.Text);
            cmd.Parameters.AddWithValue("@Children", txtChildren.Text);
            cmd.Parameters.AddWithValue("@Status", txtStatus.Text);
            cmd.Parameters.AddWithValue("@TotalDays", txtTotalDays.Text);
            cmd.Parameters.AddWithValue("@TotalAmount", txtTotalAmount.Text);

            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();

            //Update Room Status to Occupied
            SqlCommand cmdRoom = new SqlCommand("UPDATE Room1 SET Status='Occupied' WHERE RoomNumber=@RoomNumber", con);
            cmdRoom.Parameters.AddWithValue("@RoomNumber", txtRoomNumber.Text);

            con.Open();
            cmdRoom.ExecuteNonQuery();
            con.Close();           

            //Update Reservation Status to Checked In

            SqlCommand cmdReservation = new SqlCommand("UPDATE Reservation SET Status='Checked In' WHERE ReservationID=@ReservationID", con);

            cmdReservation.Parameters.AddWithValue("@ReservationID", cmbReservationID.Text);

            con.Open();
            cmdReservation.ExecuteNonQuery();
            con.Close();

            //Success message
            MessageBox.Show("Customer Checked In Successfully.", "Check-In", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            cmbReservationID.SelectedIndex = -1 ;

            txtCheckInID.Clear();

            txtCustomerID.Clear();

            txtCustomerName.Clear();

            txtRoomNumber.Clear();

            txtRoomType.Clear();

            txtReservationCheckInDate.Clear();

            txtAdults.Clear();

            txtChildren.Clear();

            txtStatus.Text = "Checked In";

            dtpActualCheckInDate.Value = DateTime.Today;

            txtTotalDays.Clear();

            txtTotalAmount.Clear();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (txtCheckInID.Text.Trim() == "")
            {
                MessageBox.Show("Please enter ID.");
                txtCheckInID.Focus();
                return;
            }

            SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\v11.0;AttachDbFilename=C:\Users\BAPS\Documents\HMS.mdf;Integrated Security=True;Connect Timeout=30");
            con.Open();

            string checkQuery = "SELECT COUNT(*) FROM CheckIn WHERE ReservationID = @ReservationID";

            SqlCommand checkCmd = new SqlCommand(checkQuery, con);
            checkCmd.Parameters.AddWithValue("@ReservationID", cmbReservationID.Text);

            int count = Convert.ToInt32(checkCmd.ExecuteScalar());
            if (count > 0)
            {
                MessageBox.Show("This room cannot be deleted because it is assigned to a customer.", "Cannot Delete Room", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                con.Close();
                return;
            }
            // Delete room
            string deleteQuery = "DELETE FROM CheckIn WHERE RoomNumber = @ReservationID";
            SqlCommand deleteCmd = new SqlCommand(deleteQuery, con);
            deleteCmd.Parameters.AddWithValue("@ReservationID", cmbReservationID.Text);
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

        }

        private void dgvCheckIn_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (txtCheckInID.Text.Trim() == "")
            {
                MessageBox.Show("Please enter ID.");
                txtCustomerID.Focus();
                return;
            }

            SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\v11.0;AttachDbFilename=C:\Users\BAPS\Documents\HMS.mdf;Integrated Security=True;Connect Timeout=30");
            con.Open();

            string query = "DELETE FROM CheckIn1 WHERE CheckInID = @CheckInID";
            SqlCommand cmd = new SqlCommand("query,con");

            cmd.Parameters.AddWithValue("@CheckInID", txtCheckInID.Text);

            int rows = cmd.ExecuteNonQuery();
            if (rows > 0)
            {
                MessageBox.Show("Room deleted successfully.");
            }
            else
            {
                MessageBox.Show("Room ID not found.");
            }

            con.Close();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            lbldate.Text = DateTime.Now.ToString("dd/MM/yy");
            lbltime.Text = DateTime.Now.ToString("hh:mm:ss:tt");
        }

        private void btnFetch_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\v11.0;AttachDbFilename=C:\Users\BAPS\Documents\HMS.mdf;Integrated Security=True;Connect Timeout=30");
            con.Open();

            string query = @"SELECT * FROM CheckIn WHERE CheckInID = @CheckInID";
            SqlCommand cmd = new SqlCommand(query, con);

            cmd.Parameters.AddWithValue("@CheckInID", txtCheckInID.Text);

            var reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                cmbReservationID.Text = reader["ReservationID"].ToString();
                txtCustomerName.Text = reader["CustomerName"].ToString();
                txtCustomerID.Text = reader["CustomerID"].ToString();
                txtRoomNumber.Text = reader["RoomNumber"].ToString();
                txtRoomType.Text = reader["RoomType"].ToString();
                txtReservationCheckInDate.Text = reader["ReservationCheckInDate"].ToString();
                dtpActualCheckInDate.Text = reader["ActualCheckInDate"].ToString();
                txtChildren.Text = reader["Children"].ToString();
                txtAdults.Text = reader["Adults"].ToString();
                txtTotalAmount.Text = reader["TotalAmount"].ToString();
                txtTotalDays.Text = reader["TotalDays"].ToString();
            }
            else
            {
                MessageBox.Show("No record found !", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            con.Close();
        }
    }
}
