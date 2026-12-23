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
    public partial class Billing : Form
    {
        public Billing()
        {
            InitializeComponent();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
            Dashboard db = new Dashboard();
            db.Show();
        }

        private void lbldate_Click(object sender, EventArgs e)
        {

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            lbldate.Text = DateTime.Now.ToString("dd/MM/yyyy");
            lbltime.Text = DateTime.Now.ToString("hh:mm:ss:tt");
        }

        private void Billing_Load(Object sender, EventArgs e)
        {
            LoadCheckOutIDs();
            LoadBillingData();
            //cmbPaymentMethod.Items.Clear();

            cmbPaymentMethod.Items.Add("Cash");
            cmbPaymentMethod.Items.Add("UPI");
            cmbPaymentMethod.Items.Add("Credit Card");
            cmbPaymentMethod.Items.Add("Debit Card");

            cmbPaymentStatus.Items.Add("Paid");
            cmbPaymentStatus.Items.Add("Partial");
            cmbPaymentStatus.Items.Add("Pending");

            cmbPaymentMethod.SelectedIndex = 0;
            cmbPaymentStatus.SelectedIndex = 0;

            txtExtraCharges.Text = "0";
            txtDiscount.Text = "0";
            txtTax.Text = "0";
        }

        private void LoadCheckOutIDs()
        {
            SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\v11.0;AttachDbFilename=C:\Users\BAPS\Documents\HMS.mdf;Integrated Security=True;Connect Timeout=30");
            con.Open();

            SqlCommand cmd = new SqlCommand("SELECT CheckOutID FROM CheckOut WHERE CheckOutID = @CheckOutID", con);

            SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                cmbCheckOutID.Items.Add(dr["CheckOutID"].ToString());
            }

            dr.Close();
            con.Close();
            /*string query = "SELECT CheckOutID FROM CheckOut";

            SqlDataAdapter da = new SqlDataAdapter(query, con);

            DataTable dt = new DataTable();
            da.Fill(dt);

            cmbCheckOutID.DataSource = dt;
            cmbCheckOutID.DisplayMember = "CheckOutID";
            cmbCheckOutID.ValueMember = "CheckOutID";

            con.Close();*/
        }

        private void GetRoomPrice()
        {
            SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\v11.0;AttachDbFilename=C:\Users\BAPS\Documents\HMS.mdf;Integrated Security=True;Connect Timeout=30");
            con.Open();

            string query = "SELECT Price FROM Room1 WHERE RoomNumber = @RoomNumber";

            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@RoomNumber", Convert.ToInt32(txtRoomNumber.Text));

            object result = cmd.ExecuteScalar();

            con.Close();

            if (result != null)
            {
                txtRoomPrice.Text = result.ToString();
            }
        }

        private void btnCalculate_Click(Object Sender, EventArgs e)
        {
            decimal roomPrice = Convert.ToDecimal(txtRoomPrice.Text);

            int totalDays = Convert.ToInt32(txtTotalDays.Text);

            decimal roomCharges = roomPrice * totalDays;

            decimal extraCharges = Convert.ToDecimal(txtExtraCharges.Text);

            decimal discount = Convert.ToDecimal(txtDiscount.Text);

            decimal tax = Convert.ToDecimal(txtTax.Text);

            decimal total = roomCharges + extraCharges + tax - discount;

            txtRoomCharges.Text = roomCharges.ToString("0.00");

            txtTotalAmount.Text = total.ToString("0.00");
        }

        private void txtAmountPaid_Leave(object sender, EventArgs e)
        {
            decimal total = Convert.ToDecimal(txtTotalAmount.Text);

            decimal paid = Convert.ToDecimal(txtAmountPaid.Text);

            decimal balance = total - paid;

            txtBalance.Text = balance.ToString("0.00");
        }

        private void btnPayNow_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\v11.0;AttachDbFilename=C:\Users\BAPS\Documents\HMS.mdf;Integrated Security=True;Connect Timeout=30");
            con.Open();

            string query = @"INSERT INTO Billing ( CheckOutID, CustomerID, CustomerName, RoomNumber, RoomType, CheckInDate, CheckOutDate, TotalDays, RoommPrice, RoomCharges, Discount, Tax, TotalAmount, PaymentMethod, PaymentStatus, AmountPAid, Balance, PaymentDate) VALUES (@CheckOutID, @CustomerID, @CustomerName, @RoomNumber, @RoomType, @CheckInDate, @CheckOutDate, @TotalDays, @RoommPrice, @RoomCharges, @Discount, @Tax, @TotalAmount, @PaymentMethod, @PaymentStatus, @AmountPAid, @Balance, @PaymentDate)";
            SqlCommand cmd = new SqlCommand(query, con);

            decimal total = Convert.ToDecimal(txtTotalAmount.Text);

            decimal paid = Convert.ToDecimal(txtAmountPaid.Text);

            decimal balance = total - paid;

            txtBalance.Text = balance.ToString("0.00");

            cmd.Parameters.AddWithValue("@CheckOutID", Convert.ToInt32(cmbCheckOutID.Text));

            cmd.Parameters.AddWithValue("@CustomerID", Convert.ToInt32(txtCustomerID.Text));

            cmd.Parameters.AddWithValue("@CustomerName", txtCustomerName.Text);

            cmd.Parameters.AddWithValue("@RoomNumber", Convert.ToInt32(txtRoomNumber.Text));

            cmd.Parameters.AddWithValue("@RoomType", Convert.ToInt32(txtRoomType.Text));

            cmd.Parameters.AddWithValue("@CheckInDate", dtpCheckIn.Value);

            cmd.Parameters.AddWithValue("@CheckOutDate", dtpCheckOut.Value);

            cmd.Parameters.AddWithValue("@TotalDays", Convert.ToInt32(txtTotalDays.Text));

            cmd.Parameters.AddWithValue("@RoomPrice", Convert.ToDecimal(txtRoomPrice.Text));

            cmd.Parameters.AddWithValue("@RoomCcharges", Convert.ToDecimal(txtRoomCharges.Text));

            cmd.Parameters.AddWithValue("@Discount", Convert.ToDecimal(txtDiscount.Text));

            cmd.Parameters.AddWithValue("@Tax", Convert.ToDecimal(txtTax.Text));

            cmd.Parameters.AddWithValue("@TotalAmount", total);

            cmd.Parameters.AddWithValue("@PaymentMethod", cmbPaymentMethod.Text);
            
            cmd.Parameters.AddWithValue("@PaymentStatus", cmbPaymentStatus.Text);

            cmd.Parameters.AddWithValue("AmountPAid", paid);

            cmd.Parameters.AddWithValue("@Balance", balance);

            cmd.Parameters.AddWithValue("@PAymentDate", DateTime.Now);

            cmd.ExecuteNonQuery();
            con.Close();

            MessageBox.Show("Payment completed successfully.");

            LoadBillingData();
        }

        private void LoadBillingData()
        {
            SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\v11.0;AttachDbFilename=C:\Users\BAPS\Documents\HMS.mdf;Integrated Security=True;Connect Timeout=30");
            con.Open();

            string query = "SELECT * FROM Billing ORDER BYBillingID DESC";

            SqlDataAdapter da = new SqlDataAdapter(query, con);

            DataTable dt = new DataTable();
            da.Fill(dt);

            dgvBilling.DataSource = dt;
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtCustomerID.Clear();
            txtCustomerName.Clear();
            txtRoomNumber.Clear();
            txtRoomType.Clear();

            txtTotalDays.Clear();

            txtRoomPrice.Clear();
            txtRoomCharges.Clear();
            txtExtraCharges.Text = "0";
            txtDiscount.Text = "0";
            txtTax.Text = "0";
            txtTotalAmount.Clear();

            txtAmountPaid.Clear();
            txtBalance.Clear();

            cmbPaymentMethod.SelectedIndex = 0;
            cmbPaymentStatus.SelectedIndex = 0;
        }
    }
}
