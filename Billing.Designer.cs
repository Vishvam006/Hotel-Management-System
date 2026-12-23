namespace HOTEL_MANAGEMENT_SYSTEM
{
    partial class Billing
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.panel1 = new System.Windows.Forms.Panel();
            this.lbltime = new System.Windows.Forms.Label();
            this.lbldate = new System.Windows.Forms.Label();
            this.time = new System.Windows.Forms.Label();
            this.Date = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.lblCheckOutId = new System.Windows.Forms.Label();
            this.lblCustomerID = new System.Windows.Forms.Label();
            this.lblRoomNumber = new System.Windows.Forms.Label();
            this.lblRoomType = new System.Windows.Forms.Label();
            this.lblCheckInDate = new System.Windows.Forms.Label();
            this.lblCheckOutDate = new System.Windows.Forms.Label();
            this.lblTotalDays = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.txtTotalDays = new System.Windows.Forms.TextBox();
            this.dtpCheckOut = new System.Windows.Forms.DateTimePicker();
            this.dtpCheckIn = new System.Windows.Forms.DateTimePicker();
            this.txtRoomType = new System.Windows.Forms.TextBox();
            this.txtRoomNumber = new System.Windows.Forms.TextBox();
            this.btnFetch = new System.Windows.Forms.Button();
            this.cmbCheckOutID = new System.Windows.Forms.ComboBox();
            this.txtCustomerID = new System.Windows.Forms.TextBox();
            this.panel3 = new System.Windows.Forms.Panel();
            this.txtTotalAmount = new System.Windows.Forms.TextBox();
            this.txtTax = new System.Windows.Forms.TextBox();
            this.txtDiscount = new System.Windows.Forms.TextBox();
            this.txtExtraCharges = new System.Windows.Forms.TextBox();
            this.txtRoomCharges = new System.Windows.Forms.TextBox();
            this.txtRoomPrice = new System.Windows.Forms.TextBox();
            this.lblTOTALAMOUNT = new System.Windows.Forms.Label();
            this.lblTax = new System.Windows.Forms.Label();
            this.lblDiscount = new System.Windows.Forms.Label();
            this.lblRoomCharges = new System.Windows.Forms.Label();
            this.lblExtraCharges = new System.Windows.Forms.Label();
            this.lblRoomPriceDay = new System.Windows.Forms.Label();
            this.dgvBilling = new System.Windows.Forms.DataGridView();
            this.panel4 = new System.Windows.Forms.Panel();
            this.btnPayNow = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            this.btnPrint = new System.Windows.Forms.Button();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.btnCalculate = new System.Windows.Forms.Button();
            this.btnShow = new System.Windows.Forms.Button();
            this.btnSearch = new System.Windows.Forms.Button();
            this.panel = new System.Windows.Forms.Panel();
            this.cmbPaymentStatus = new System.Windows.Forms.ComboBox();
            this.txtBalance = new System.Windows.Forms.TextBox();
            this.txtAmountPaid = new System.Windows.Forms.TextBox();
            this.cmbPaymentMethod = new System.Windows.Forms.ComboBox();
            this.lblBalance = new System.Windows.Forms.Label();
            this.lblAmountPaid = new System.Windows.Forms.Label();
            this.lblPaymentStatus = new System.Windows.Forms.Label();
            this.lblPaymentMethod = new System.Windows.Forms.Label();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.txtCustomerName = new System.Windows.Forms.TextBox();
            this.lblCustomerName = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBilling)).BeginInit();
            this.panel4.SuspendLayout();
            this.panel.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.DarkBlue;
            this.panel1.Controls.Add(this.lbltime);
            this.panel1.Controls.Add(this.lbldate);
            this.panel1.Controls.Add(this.time);
            this.panel1.Controls.Add(this.Date);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1370, 100);
            this.panel1.TabIndex = 2;
            // 
            // lbltime
            // 
            this.lbltime.AutoSize = true;
            this.lbltime.ForeColor = System.Drawing.Color.White;
            this.lbltime.Location = new System.Drawing.Point(1125, 49);
            this.lbltime.Name = "lbltime";
            this.lbltime.Size = new System.Drawing.Size(0, 13);
            this.lbltime.TabIndex = 57;
            // 
            // lbldate
            // 
            this.lbldate.AutoSize = true;
            this.lbldate.ForeColor = System.Drawing.Color.White;
            this.lbldate.Location = new System.Drawing.Point(1125, 13);
            this.lbldate.Name = "lbldate";
            this.lbldate.Size = new System.Drawing.Size(0, 13);
            this.lbldate.TabIndex = 56;
            this.lbldate.Click += new System.EventHandler(this.lbldate_Click);
            // 
            // time
            // 
            this.time.AutoSize = true;
            this.time.ForeColor = System.Drawing.Color.White;
            this.time.Location = new System.Drawing.Point(1052, 49);
            this.time.Name = "time";
            this.time.Size = new System.Drawing.Size(36, 13);
            this.time.TabIndex = 55;
            this.time.Text = "Time :";
            // 
            // Date
            // 
            this.Date.AutoSize = true;
            this.Date.ForeColor = System.Drawing.Color.White;
            this.Date.Location = new System.Drawing.Point(1052, 14);
            this.Date.Name = "Date";
            this.Date.Size = new System.Drawing.Size(36, 13);
            this.Date.TabIndex = 54;
            this.Date.Text = "Date :";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.Transparent;
            this.label4.Location = new System.Drawing.Point(-1, 3);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(32, 24);
            this.label4.TabIndex = 53;
            this.label4.Text = "🏨";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("MV Boli", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label2.Location = new System.Drawing.Point(535, 33);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(58, 39);
            this.label2.TabIndex = 1;
            this.label2.Text = "💳";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("MV Boli", 9.75F, System.Drawing.FontStyle.Bold);
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(26, 9);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(233, 17);
            this.label3.TabIndex = 52;
            this.label3.Text = "HOTEL MANAGEMENT SYSTEM";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("MV Boli", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(588, 37);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(307, 34);
            this.label1.TabIndex = 0;
            this.label1.Text = "BILLING - PAYMENT";
            // 
            // lblCheckOutId
            // 
            this.lblCheckOutId.AutoSize = true;
            this.lblCheckOutId.Location = new System.Drawing.Point(9, 14);
            this.lblCheckOutId.Name = "lblCheckOutId";
            this.lblCheckOutId.Size = new System.Drawing.Size(78, 13);
            this.lblCheckOutId.TabIndex = 3;
            this.lblCheckOutId.Text = "Check-Out ID :";
            // 
            // lblCustomerID
            // 
            this.lblCustomerID.AutoSize = true;
            this.lblCustomerID.Location = new System.Drawing.Point(9, 38);
            this.lblCustomerID.Name = "lblCustomerID";
            this.lblCustomerID.Size = new System.Drawing.Size(71, 13);
            this.lblCustomerID.TabIndex = 4;
            this.lblCustomerID.Text = "Customer ID :";
            // 
            // lblRoomNumber
            // 
            this.lblRoomNumber.AutoSize = true;
            this.lblRoomNumber.Location = new System.Drawing.Point(9, 94);
            this.lblRoomNumber.Name = "lblRoomNumber";
            this.lblRoomNumber.Size = new System.Drawing.Size(81, 13);
            this.lblRoomNumber.TabIndex = 5;
            this.lblRoomNumber.Text = "Room Number :";
            // 
            // lblRoomType
            // 
            this.lblRoomType.AutoSize = true;
            this.lblRoomType.Location = new System.Drawing.Point(9, 121);
            this.lblRoomType.Name = "lblRoomType";
            this.lblRoomType.Size = new System.Drawing.Size(68, 13);
            this.lblRoomType.TabIndex = 6;
            this.lblRoomType.Text = "Room Type :";
            // 
            // lblCheckInDate
            // 
            this.lblCheckInDate.AutoSize = true;
            this.lblCheckInDate.Location = new System.Drawing.Point(9, 154);
            this.lblCheckInDate.Name = "lblCheckInDate";
            this.lblCheckInDate.Size = new System.Drawing.Size(82, 13);
            this.lblCheckInDate.TabIndex = 7;
            this.lblCheckInDate.Text = "Check-In Date :";
            // 
            // lblCheckOutDate
            // 
            this.lblCheckOutDate.AutoSize = true;
            this.lblCheckOutDate.Location = new System.Drawing.Point(9, 185);
            this.lblCheckOutDate.Name = "lblCheckOutDate";
            this.lblCheckOutDate.Size = new System.Drawing.Size(87, 13);
            this.lblCheckOutDate.TabIndex = 8;
            this.lblCheckOutDate.Text = "Check-Out Date:";
            // 
            // lblTotalDays
            // 
            this.lblTotalDays.AutoSize = true;
            this.lblTotalDays.Location = new System.Drawing.Point(9, 215);
            this.lblTotalDays.Name = "lblTotalDays";
            this.lblTotalDays.Size = new System.Drawing.Size(64, 13);
            this.lblTotalDays.TabIndex = 9;
            this.lblTotalDays.Text = "Total Days :";
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.txtCustomerName);
            this.panel2.Controls.Add(this.lblCustomerName);
            this.panel2.Controls.Add(this.txtTotalDays);
            this.panel2.Controls.Add(this.dtpCheckOut);
            this.panel2.Controls.Add(this.dtpCheckIn);
            this.panel2.Controls.Add(this.txtRoomType);
            this.panel2.Controls.Add(this.txtRoomNumber);
            this.panel2.Controls.Add(this.btnFetch);
            this.panel2.Controls.Add(this.cmbCheckOutID);
            this.panel2.Controls.Add(this.txtCustomerID);
            this.panel2.Controls.Add(this.lblCheckOutId);
            this.panel2.Controls.Add(this.lblTotalDays);
            this.panel2.Controls.Add(this.lblCustomerID);
            this.panel2.Controls.Add(this.lblCheckOutDate);
            this.panel2.Controls.Add(this.lblRoomNumber);
            this.panel2.Controls.Add(this.lblCheckInDate);
            this.panel2.Controls.Add(this.lblRoomType);
            this.panel2.Location = new System.Drawing.Point(3, 123);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(484, 245);
            this.panel2.TabIndex = 10;
            // 
            // txtTotalDays
            // 
            this.txtTotalDays.Location = new System.Drawing.Point(114, 215);
            this.txtTotalDays.Name = "txtTotalDays";
            this.txtTotalDays.Size = new System.Drawing.Size(200, 20);
            this.txtTotalDays.TabIndex = 58;
            // 
            // dtpCheckOut
            // 
            this.dtpCheckOut.Location = new System.Drawing.Point(114, 185);
            this.dtpCheckOut.Name = "dtpCheckOut";
            this.dtpCheckOut.Size = new System.Drawing.Size(200, 20);
            this.dtpCheckOut.TabIndex = 57;
            // 
            // dtpCheckIn
            // 
            this.dtpCheckIn.Location = new System.Drawing.Point(114, 148);
            this.dtpCheckIn.Name = "dtpCheckIn";
            this.dtpCheckIn.Size = new System.Drawing.Size(200, 20);
            this.dtpCheckIn.TabIndex = 56;
            // 
            // txtRoomType
            // 
            this.txtRoomType.Location = new System.Drawing.Point(114, 121);
            this.txtRoomType.Name = "txtRoomType";
            this.txtRoomType.Size = new System.Drawing.Size(163, 20);
            this.txtRoomType.TabIndex = 55;
            // 
            // txtRoomNumber
            // 
            this.txtRoomNumber.Location = new System.Drawing.Point(114, 94);
            this.txtRoomNumber.Name = "txtRoomNumber";
            this.txtRoomNumber.Size = new System.Drawing.Size(163, 20);
            this.txtRoomNumber.TabIndex = 54;
            // 
            // btnFetch
            // 
            this.btnFetch.BackColor = System.Drawing.Color.SteelBlue;
            this.btnFetch.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnFetch.ForeColor = System.Drawing.Color.White;
            this.btnFetch.Location = new System.Drawing.Point(221, 7);
            this.btnFetch.Name = "btnFetch";
            this.btnFetch.Size = new System.Drawing.Size(75, 28);
            this.btnFetch.TabIndex = 53;
            this.btnFetch.Text = "Fetch";
            this.btnFetch.UseVisualStyleBackColor = false;
            // 
            // cmbCheckOutID
            // 
            this.cmbCheckOutID.FormattingEnabled = true;
            this.cmbCheckOutID.Location = new System.Drawing.Point(114, 11);
            this.cmbCheckOutID.Name = "cmbCheckOutID";
            this.cmbCheckOutID.Size = new System.Drawing.Size(101, 21);
            this.cmbCheckOutID.TabIndex = 51;
            // 
            // txtCustomerID
            // 
            this.txtCustomerID.Location = new System.Drawing.Point(114, 38);
            this.txtCustomerID.Name = "txtCustomerID";
            this.txtCustomerID.Size = new System.Drawing.Size(163, 20);
            this.txtCustomerID.TabIndex = 50;
            // 
            // panel3
            // 
            this.panel3.Controls.Add(this.txtTotalAmount);
            this.panel3.Controls.Add(this.txtTax);
            this.panel3.Controls.Add(this.txtDiscount);
            this.panel3.Controls.Add(this.txtExtraCharges);
            this.panel3.Controls.Add(this.txtRoomCharges);
            this.panel3.Controls.Add(this.txtRoomPrice);
            this.panel3.Controls.Add(this.lblTOTALAMOUNT);
            this.panel3.Controls.Add(this.lblTax);
            this.panel3.Controls.Add(this.lblDiscount);
            this.panel3.Controls.Add(this.lblRoomCharges);
            this.panel3.Controls.Add(this.lblExtraCharges);
            this.panel3.Controls.Add(this.lblRoomPriceDay);
            this.panel3.Location = new System.Drawing.Point(518, 123);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(387, 230);
            this.panel3.TabIndex = 11;
            // 
            // txtTotalAmount
            // 
            this.txtTotalAmount.Location = new System.Drawing.Point(108, 177);
            this.txtTotalAmount.Name = "txtTotalAmount";
            this.txtTotalAmount.Size = new System.Drawing.Size(186, 20);
            this.txtTotalAmount.TabIndex = 64;
            // 
            // txtTax
            // 
            this.txtTax.Location = new System.Drawing.Point(108, 147);
            this.txtTax.Name = "txtTax";
            this.txtTax.Size = new System.Drawing.Size(186, 20);
            this.txtTax.TabIndex = 63;
            // 
            // txtDiscount
            // 
            this.txtDiscount.Location = new System.Drawing.Point(108, 114);
            this.txtDiscount.Name = "txtDiscount";
            this.txtDiscount.Size = new System.Drawing.Size(186, 20);
            this.txtDiscount.TabIndex = 62;
            // 
            // txtExtraCharges
            // 
            this.txtExtraCharges.Location = new System.Drawing.Point(108, 81);
            this.txtExtraCharges.Name = "txtExtraCharges";
            this.txtExtraCharges.Size = new System.Drawing.Size(186, 20);
            this.txtExtraCharges.TabIndex = 61;
            // 
            // txtRoomCharges
            // 
            this.txtRoomCharges.Location = new System.Drawing.Point(108, 48);
            this.txtRoomCharges.Name = "txtRoomCharges";
            this.txtRoomCharges.Size = new System.Drawing.Size(186, 20);
            this.txtRoomCharges.TabIndex = 60;
            // 
            // txtRoomPrice
            // 
            this.txtRoomPrice.Location = new System.Drawing.Point(108, 12);
            this.txtRoomPrice.Name = "txtRoomPrice";
            this.txtRoomPrice.Size = new System.Drawing.Size(186, 20);
            this.txtRoomPrice.TabIndex = 59;
            // 
            // lblTOTALAMOUNT
            // 
            this.lblTOTALAMOUNT.AutoSize = true;
            this.lblTOTALAMOUNT.Location = new System.Drawing.Point(3, 180);
            this.lblTOTALAMOUNT.Name = "lblTOTALAMOUNT";
            this.lblTOTALAMOUNT.Size = new System.Drawing.Size(98, 13);
            this.lblTOTALAMOUNT.TabIndex = 52;
            this.lblTOTALAMOUNT.Text = "TOTAL AMOUNT :";
            // 
            // lblTax
            // 
            this.lblTax.AutoSize = true;
            this.lblTax.Location = new System.Drawing.Point(3, 147);
            this.lblTax.Name = "lblTax";
            this.lblTax.Size = new System.Drawing.Size(31, 13);
            this.lblTax.TabIndex = 51;
            this.lblTax.Text = "Tax :";
            // 
            // lblDiscount
            // 
            this.lblDiscount.AutoSize = true;
            this.lblDiscount.Location = new System.Drawing.Point(3, 111);
            this.lblDiscount.Name = "lblDiscount";
            this.lblDiscount.Size = new System.Drawing.Size(55, 13);
            this.lblDiscount.TabIndex = 50;
            this.lblDiscount.Text = "Discount :";
            // 
            // lblRoomCharges
            // 
            this.lblRoomCharges.AutoSize = true;
            this.lblRoomCharges.Location = new System.Drawing.Point(3, 48);
            this.lblRoomCharges.Name = "lblRoomCharges";
            this.lblRoomCharges.Size = new System.Drawing.Size(83, 13);
            this.lblRoomCharges.TabIndex = 10;
            this.lblRoomCharges.Text = "Room Charges :";
            // 
            // lblExtraCharges
            // 
            this.lblExtraCharges.AutoSize = true;
            this.lblExtraCharges.Location = new System.Drawing.Point(3, 81);
            this.lblExtraCharges.Name = "lblExtraCharges";
            this.lblExtraCharges.Size = new System.Drawing.Size(79, 13);
            this.lblExtraCharges.TabIndex = 11;
            this.lblExtraCharges.Text = "Extra Charges :";
            // 
            // lblRoomPriceDay
            // 
            this.lblRoomPriceDay.AutoSize = true;
            this.lblRoomPriceDay.Location = new System.Drawing.Point(3, 19);
            this.lblRoomPriceDay.Name = "lblRoomPriceDay";
            this.lblRoomPriceDay.Size = new System.Drawing.Size(92, 13);
            this.lblRoomPriceDay.TabIndex = 49;
            this.lblRoomPriceDay.Text = "Room Price/Day :";
            // 
            // dgvBilling
            // 
            this.dgvBilling.BackgroundColor = System.Drawing.Color.White;
            this.dgvBilling.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvBilling.Location = new System.Drawing.Point(18, 435);
            this.dgvBilling.Name = "dgvBilling";
            this.dgvBilling.Size = new System.Drawing.Size(1313, 274);
            this.dgvBilling.TabIndex = 12;
            // 
            // panel4
            // 
            this.panel4.BackColor = System.Drawing.Color.White;
            this.panel4.Controls.Add(this.btnPayNow);
            this.panel4.Controls.Add(this.btnClear);
            this.panel4.Controls.Add(this.btnExit);
            this.panel4.Controls.Add(this.btnPrint);
            this.panel4.Controls.Add(this.txtSearch);
            this.panel4.Controls.Add(this.btnCalculate);
            this.panel4.Controls.Add(this.btnShow);
            this.panel4.Controls.Add(this.btnSearch);
            this.panel4.Location = new System.Drawing.Point(15, 374);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(1325, 45);
            this.panel4.TabIndex = 48;
            // 
            // btnPayNow
            // 
            this.btnPayNow.Location = new System.Drawing.Point(736, 8);
            this.btnPayNow.Name = "btnPayNow";
            this.btnPayNow.Size = new System.Drawing.Size(80, 28);
            this.btnPayNow.TabIndex = 45;
            this.btnPayNow.Text = "PAY NOW";
            this.btnPayNow.UseVisualStyleBackColor = true;
            this.btnPayNow.Click += new System.EventHandler(this.btnPayNow_Click);
            // 
            // btnClear
            // 
            this.btnClear.BackColor = System.Drawing.Color.RosyBrown;
            this.btnClear.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClear.ForeColor = System.Drawing.Color.White;
            this.btnClear.Location = new System.Drawing.Point(582, 3);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(75, 33);
            this.btnClear.TabIndex = 34;
            this.btnClear.Text = "Clear";
            this.btnClear.UseVisualStyleBackColor = false;
            // 
            // btnExit
            // 
            this.btnExit.BackColor = System.Drawing.Color.Gray;
            this.btnExit.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnExit.ForeColor = System.Drawing.Color.White;
            this.btnExit.Location = new System.Drawing.Point(466, 6);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(75, 33);
            this.btnExit.TabIndex = 44;
            this.btnExit.Text = "Exit";
            this.btnExit.UseVisualStyleBackColor = false;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // btnPrint
            // 
            this.btnPrint.BackColor = System.Drawing.Color.Green;
            this.btnPrint.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPrint.ForeColor = System.Drawing.Color.White;
            this.btnPrint.Location = new System.Drawing.Point(1073, 3);
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.Size = new System.Drawing.Size(135, 33);
            this.btnPrint.TabIndex = 21;
            this.btnPrint.Text = "PRINT RECEIPT";
            this.btnPrint.UseVisualStyleBackColor = false;
            // 
            // txtSearch
            // 
            this.txtSearch.AccessibleName = "";
            this.txtSearch.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSearch.Location = new System.Drawing.Point(3, 3);
            this.txtSearch.Multiline = true;
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.ScrollBars = System.Windows.Forms.ScrollBars.Horizontal;
            this.txtSearch.Size = new System.Drawing.Size(156, 33);
            this.txtSearch.TabIndex = 33;
            this.txtSearch.Tag = "";
            this.txtSearch.Text = "\r\n";
            // 
            // btnCalculate
            // 
            this.btnCalculate.BackColor = System.Drawing.Color.Red;
            this.btnCalculate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCalculate.ForeColor = System.Drawing.Color.White;
            this.btnCalculate.Location = new System.Drawing.Point(881, 3);
            this.btnCalculate.Name = "btnCalculate";
            this.btnCalculate.Size = new System.Drawing.Size(103, 33);
            this.btnCalculate.TabIndex = 24;
            this.btnCalculate.Text = "CALCULATE";
            this.btnCalculate.UseVisualStyleBackColor = false;
            // 
            // btnShow
            // 
            this.btnShow.BackColor = System.Drawing.Color.MidnightBlue;
            this.btnShow.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnShow.ForeColor = System.Drawing.Color.White;
            this.btnShow.Location = new System.Drawing.Point(243, 3);
            this.btnShow.Name = "btnShow";
            this.btnShow.Size = new System.Drawing.Size(100, 33);
            this.btnShow.TabIndex = 26;
            this.btnShow.Text = "Show";
            this.btnShow.UseVisualStyleBackColor = false;
            // 
            // btnSearch
            // 
            this.btnSearch.BackColor = System.Drawing.Color.MidnightBlue;
            this.btnSearch.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSearch.ForeColor = System.Drawing.Color.White;
            this.btnSearch.Location = new System.Drawing.Point(153, 3);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(84, 33);
            this.btnSearch.TabIndex = 25;
            this.btnSearch.Text = "Search";
            this.btnSearch.UseVisualStyleBackColor = false;
            // 
            // panel
            // 
            this.panel.Controls.Add(this.cmbPaymentStatus);
            this.panel.Controls.Add(this.txtBalance);
            this.panel.Controls.Add(this.txtAmountPaid);
            this.panel.Controls.Add(this.cmbPaymentMethod);
            this.panel.Controls.Add(this.lblBalance);
            this.panel.Controls.Add(this.lblAmountPaid);
            this.panel.Controls.Add(this.lblPaymentStatus);
            this.panel.Controls.Add(this.lblPaymentMethod);
            this.panel.Location = new System.Drawing.Point(929, 123);
            this.panel.Name = "panel";
            this.panel.Size = new System.Drawing.Size(341, 230);
            this.panel.TabIndex = 49;
            // 
            // cmbPaymentStatus
            // 
            this.cmbPaymentStatus.FormattingEnabled = true;
            this.cmbPaymentStatus.Location = new System.Drawing.Point(112, 40);
            this.cmbPaymentStatus.Name = "cmbPaymentStatus";
            this.cmbPaymentStatus.Size = new System.Drawing.Size(158, 21);
            this.cmbPaymentStatus.TabIndex = 69;
            // 
            // txtBalance
            // 
            this.txtBalance.Location = new System.Drawing.Point(112, 94);
            this.txtBalance.Name = "txtBalance";
            this.txtBalance.Size = new System.Drawing.Size(158, 20);
            this.txtBalance.TabIndex = 68;
            // 
            // txtAmountPaid
            // 
            this.txtAmountPaid.Location = new System.Drawing.Point(112, 67);
            this.txtAmountPaid.Name = "txtAmountPaid";
            this.txtAmountPaid.Size = new System.Drawing.Size(158, 20);
            this.txtAmountPaid.TabIndex = 67;
            // 
            // cmbPaymentMethod
            // 
            this.cmbPaymentMethod.FormattingEnabled = true;
            this.cmbPaymentMethod.Location = new System.Drawing.Point(112, 11);
            this.cmbPaymentMethod.Name = "cmbPaymentMethod";
            this.cmbPaymentMethod.Size = new System.Drawing.Size(158, 21);
            this.cmbPaymentMethod.TabIndex = 65;
            // 
            // lblBalance
            // 
            this.lblBalance.AutoSize = true;
            this.lblBalance.Location = new System.Drawing.Point(13, 101);
            this.lblBalance.Name = "lblBalance";
            this.lblBalance.Size = new System.Drawing.Size(52, 13);
            this.lblBalance.TabIndex = 53;
            this.lblBalance.Text = "Balance :";
            // 
            // lblAmountPaid
            // 
            this.lblAmountPaid.AutoSize = true;
            this.lblAmountPaid.Location = new System.Drawing.Point(13, 74);
            this.lblAmountPaid.Name = "lblAmountPaid";
            this.lblAmountPaid.Size = new System.Drawing.Size(73, 13);
            this.lblAmountPaid.TabIndex = 52;
            this.lblAmountPaid.Text = "Amount Paid :";
            // 
            // lblPaymentStatus
            // 
            this.lblPaymentStatus.AutoSize = true;
            this.lblPaymentStatus.Location = new System.Drawing.Point(13, 45);
            this.lblPaymentStatus.Name = "lblPaymentStatus";
            this.lblPaymentStatus.Size = new System.Drawing.Size(87, 13);
            this.lblPaymentStatus.TabIndex = 51;
            this.lblPaymentStatus.Text = "Payment Status :";
            // 
            // lblPaymentMethod
            // 
            this.lblPaymentMethod.AutoSize = true;
            this.lblPaymentMethod.Location = new System.Drawing.Point(13, 14);
            this.lblPaymentMethod.Name = "lblPaymentMethod";
            this.lblPaymentMethod.Size = new System.Drawing.Size(93, 13);
            this.lblPaymentMethod.TabIndex = 50;
            this.lblPaymentMethod.Text = "Payment Method :";
            // 
            // timer1
            // 
            this.timer1.Enabled = true;
            this.timer1.Interval = 1000;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // txtCustomerName
            // 
            this.txtCustomerName.Location = new System.Drawing.Point(114, 67);
            this.txtCustomerName.Name = "txtCustomerName";
            this.txtCustomerName.Size = new System.Drawing.Size(163, 20);
            this.txtCustomerName.TabIndex = 60;
            // 
            // lblCustomerName
            // 
            this.lblCustomerName.AutoSize = true;
            this.lblCustomerName.Location = new System.Drawing.Point(9, 67);
            this.lblCustomerName.Name = "lblCustomerName";
            this.lblCustomerName.Size = new System.Drawing.Size(88, 13);
            this.lblCustomerName.TabIndex = 59;
            this.lblCustomerName.Text = "Customer Name :";
            // 
            // Billing
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1370, 749);
            this.Controls.Add(this.panel);
            this.Controls.Add(this.panel4);
            this.Controls.Add(this.dgvBilling);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Name = "Billing";
            this.Text = "Billing";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBilling)).EndInit();
            this.panel4.ResumeLayout(false);
            this.panel4.PerformLayout();
            this.panel.ResumeLayout(false);
            this.panel.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lbltime;
        private System.Windows.Forms.Label lbldate;
        private System.Windows.Forms.Label time;
        private System.Windows.Forms.Label Date;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblCheckOutId;
        private System.Windows.Forms.Label lblCustomerID;
        private System.Windows.Forms.Label lblRoomNumber;
        private System.Windows.Forms.Label lblRoomType;
        private System.Windows.Forms.Label lblCheckInDate;
        private System.Windows.Forms.Label lblCheckOutDate;
        private System.Windows.Forms.Label lblTotalDays;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.DataGridView dgvBilling;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Button btnPrint;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnCalculate;
        private System.Windows.Forms.Button btnShow;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Button btnPayNow;
        private System.Windows.Forms.Label lblRoomPriceDay;
        private System.Windows.Forms.Label lblRoomCharges;
        private System.Windows.Forms.Label lblExtraCharges;
        private System.Windows.Forms.Label lblDiscount;
        private System.Windows.Forms.Label lblTOTALAMOUNT;
        private System.Windows.Forms.Label lblTax;
        private System.Windows.Forms.Panel panel;
        private System.Windows.Forms.Label lblPaymentMethod;
        private System.Windows.Forms.Label lblPaymentStatus;
        private System.Windows.Forms.Label lblAmountPaid;
        private System.Windows.Forms.Label lblBalance;
        private System.Windows.Forms.ComboBox cmbCheckOutID;
        private System.Windows.Forms.TextBox txtCustomerID;
        private System.Windows.Forms.Button btnFetch;
        private System.Windows.Forms.DateTimePicker dtpCheckOut;
        private System.Windows.Forms.DateTimePicker dtpCheckIn;
        private System.Windows.Forms.TextBox txtRoomType;
        private System.Windows.Forms.TextBox txtRoomNumber;
        private System.Windows.Forms.TextBox txtTotalDays;
        private System.Windows.Forms.TextBox txtTax;
        private System.Windows.Forms.TextBox txtExtraCharges;
        private System.Windows.Forms.TextBox txtRoomCharges;
        private System.Windows.Forms.TextBox txtRoomPrice;
        private System.Windows.Forms.TextBox txtTotalAmount;
        private System.Windows.Forms.TextBox txtDiscount;
        private System.Windows.Forms.ComboBox cmbPaymentMethod;
        private System.Windows.Forms.TextBox txtAmountPaid;
        private System.Windows.Forms.TextBox txtBalance;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.ComboBox cmbPaymentStatus;
        private System.Windows.Forms.TextBox txtCustomerName;
        private System.Windows.Forms.Label lblCustomerName;
    }
}