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
    public partial class Dashboard : Form
    {
        public Dashboard()
        {
            InitializeComponent();
        }

        int imageIndex = 0;
        Image[] hotelImages;

        PictureBox currentBox;
        PictureBox nextBox;

        int nextIndex;
        int slideDiraction;

        int slideSpeed = 30;

        bool isSliding = false;

        private void Dashboard_Load(object sender, EventArgs e)
        {

           hotelImages = new Image[]
            {
                Properties.Resources.Hotelphoto,
                Properties.Resources.LobbyReception,
                Properties.Resources.KingRoom,
                Properties.Resources.twinroom
            };

           currentBox = pictureBoxHotel;
           nextBox = pictureBoxSlide;

           currentBox.Image = hotelImages[0];
           currentBox.Location = new Point(0, 0);

           nextBox.Location = new Point(pnlHotelSlider.Width, 0);

           currentBox.BringToFront();

           timerAuto.Interval = 3000;
           timerSlide.Interval = 20;

           timerAuto.Start();
                  


            SqlConnection con = new SqlConnection (@"Data Source=(LocalDB)\v11.0;AttachDbFilename=C:\Users\BAPS\Documents\HMS.mdf;Integrated Security=True;Connect Timeout=30");

            con.Open();

            SqlCommand cmd1 = new SqlCommand("SELECT COUNT(*) FROM Room1", con);
            lblTotalRooms.Text = cmd1.ExecuteScalar().ToString();

            // Available Rooms
            SqlCommand cmdAvailable = new SqlCommand("SELECT COUNT(*) FROM Room1 WHERE Status = 'Available'", con);

            SqlCommand cmd3 = new SqlCommand("SELECT COUNT(*) FROM Room1 WHERE Status = 'Occupied'", con);
            lblOccupiedRooms.Text = cmd3.ExecuteScalar().ToString();

            // Total Revenue
            SqlCommand cmdRevenue = new SqlCommand("SELECT ISNULL(SUM(TotalAmount), 0) FROM CheckOut", con);

            int availableRooms = Convert.ToInt32(cmdAvailable.ExecuteScalar());
            decimal totalRevenue = Convert.ToDecimal(cmdRevenue.ExecuteScalar());
         

            con.Close();
            //LoadTotalRooms();

            //lblAvailableRooms.Text 
            lblAvailabaleRooms.Text = availableRooms.ToString();
            lblTotalRevenue.Text = "₹ " + totalRevenue.ToString("N2");

           

            timer2.Start();

            
        }


        private void timer1_Tick(object sender, EventArgs e)
        {
           // lblDate.Text = DateTime.Now.ToString("dd MMM yyyy");
            //blTime.Text = DateTime.Now.ToString("hh:mm:ss tt");
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
             DialogResult result = MessageBox.Show("Are you sure you want to logout?","Logout Confirmation",MessageBoxButtons.YesNo,MessageBoxIcon.Question);

             if (result == DialogResult.Yes)
             {
                 // Open Login Form
                 Login login = new Login();
                 login.Show();

                 // Hide or Close the current form
                 this.Hide();   // or this.Close();
             }
             else
             {
                 // User clicked No
                 // Do nothing, stay on the current form
                 return;
             }

        }

        private void btnRooms_Click(object sender, EventArgs e)
        {
            RoomManagement roommanagement = new RoomManagement();
            roommanagement.Show();

            this.Hide();
        }

        private void lable5_Click(object sender, EventArgs e)
        {

        }

        private void LoadTotalRooms(object sender, EventArgs e)
        {
            //SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\v11.0;AttachDbFilename=C:\Users\BAPS\Documents\HMS.mdf;Integrated Security=True;Connect Timeout=30");
        }

        private void timer1(object sender, EventArgs e)
        {
            
        }

        private void timer2_Tick(object sender, EventArgs e)
        {
            lblDate.Text = DateTime.Now.ToString("dd/MM/yyyy");
            lblTime.Text = DateTime.Now.ToString("hh:mm:ss:tt");
        }

        private void btnCustomers_Click(object sender, EventArgs e)
        {
            Customer customer = new Customer();
            customer.Show();
            this.Hide();
        }

        private void btnReservation_Click(object sender, EventArgs e)
        {
            Reservation reservation = new Reservation();
            reservation.Show();
            this.Hide();
        }

        

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            
        }

        private void btnDashboard_Click_1(object sender, EventArgs e)
        {

        }

        private void btnCheckIn_Click(object sender, EventArgs e)
        {
            CheckIn1 checkin1 = new CheckIn1();
            checkin1.Show();
            this.Hide();
        }

        private void btnCheackOut_Click(object sender, EventArgs e)
        {
            CheckOut checkout = new CheckOut();
            checkout.Show();
            this.Hide();
        }

        private void StartSlide(int direction)
        {
            if (isSliding)
                return;

            isSliding = true;

            slideDiraction = direction;

            if (direction == 1)
            {
                //next image

                nextIndex = imageIndex + 1;

                if (nextIndex >= hotelImages.Length)
                {
                    nextIndex = 0;
                }

                nextBox.Image = hotelImages[nextIndex];

                nextBox.Location = new Point(pnlHotelSlider.Width, 0);

                nextBox.BringToFront();

            }
            else
            {
                //previous image
                nextIndex = imageIndex - 1;

                if (nextIndex < 0)
                {
                    nextIndex = hotelImages.Length - 1;
                }

                nextBox.Image = hotelImages[nextIndex];

                nextBox.Location = new Point(-pnlHotelSlider.Width, 0);

                nextBox.BringToFront();

            }

            timerSlide.Start();

        }

        private void timerSlide_Tick(object sender, EventArgs e)
        {
            int panelwidth = pnlHotelSlider.Width;

            if (slideDiraction == 1)
            {
                //Slide to start
                currentBox.Left -= slideSpeed;
                nextBox.Left -= slideSpeed;

                if (nextBox.Left <= 0)
                {
                    nextBox.Left = 0;
                    currentBox.Left = -panelwidth;

                    FinishSlide();
                }
            }
            else
            {
                //Slide to right

                currentBox.Left += slideSpeed;
                nextBox.Left += slideSpeed;

                if (nextBox.Left >= 0)
                {
                    nextBox.Left = 0;
                    currentBox.Left = panelwidth;

                    FinishSlide();
                }
            }
        }

        private void FinishSlide()
        {
            timerSlide.Stop();

            imageIndex = nextIndex;

            PictureBox temp = currentBox;
            currentBox = nextBox;
            nextBox = temp;

            currentBox.Location = new Point(0, 0);

            if (slideDiraction == 1)
            {
                nextBox.Location = new Point(pnlHotelSlider.Width, 0);
            }
            else
            {
                nextBox.Location = new Point(-pnlHotelSlider.Width, 0);
            }

            currentBox.BringToFront();

            isSliding = false;
        }

        private void timerAuto_Tick(object sender, EventArgs e)
        {
            if (!isSliding)
            {
                StartSlide(1);
            }
        }

        private void btnBilling_Click(object sender, EventArgs e)
        {
            Billing billing = new Billing();
            billing.Show();
            this.Hide();
        }
    }
}
