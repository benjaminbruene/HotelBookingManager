using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace HotelBookingManager
{
    public partial class Form1 : Form
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        //Declare a BookingManager object
        private readonly BookingManager manager = new();

        //Event Sender Method
        private void btnBook_Click(object sender, EventArgs e) => BookRoom();
        private void btnCancel_Click(object sender, EventArgs e) => CancelBooking();
        private void btnView_Click(object sender, EventArgs e) => RefreshList();
        private void btnExit_Click(object sender, EventArgs e) => Close();

        //Void to Book a Hotel Room
        private void BookRoom()
        {
            try
            {
                var room = txtRoom.Text.Trim();
                var guest = txtGuest.Text.Trim();
                var c_in = dtIn.Value;
                var c_out = dtOut.Value;

                //Validate that Guest and Room Number are not empty
                if (string.IsNullOrWhiteSpace(room) || string.IsNullOrWhiteSpace(guest))
                    throw new ArgumentException("Guest and room Number are required.");
                //Valid that check out is after check in
                if (c_out <= c_in)
                    throw new ArgumentException("Check-Out must be after Check-In.");

                //Create a booking and add it
                var b = new Booking(room, guest, c_in, c_out);
                manager.Add(b);

                //Call helpers
                RefreshList();
                ClearInputs();
                SetStatus($"Room {room} book for {guest}.", success: true);
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                SetStatus(ex.Message, success: false);
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Conflict", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                SetStatus(ex.Message, success: false);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unexpected error. See Details.\n", ex.Message,
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                SetStatus("Unexpected error.", success: false);
            }
        }

        //Void to Cancel a Booking
        private void CancelBooking()
        {
            //Get information from the text boxes
            var room = txtRoom.Text.Trim();
            var guest = txtGuest.Text.Trim();

            //Reject empty text boxes
            if (string.IsNullOrWhiteSpace(room) || string.IsNullOrWhiteSpace(guest))
            {
                MessageBox.Show("Enter both Room and Guest to cancel.", "Cancel Booking",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            //Attempt to cancel the reservation
            var ok = manager.Cancel(room, guest);
            if (ok)
            {
                RefreshList();
                ClearInputs();
                SetStatus($"Cancelled booking for {guest} in room {room}.", success: true);
            }
            else
            {
                MessageBox.Show("No matching booking found.", "Cancel Booking",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                SetStatus("No matching booking found.", success: false);
            }

        }


        //Method to refresh the Bookings List View
        private void RefreshList()
        {
            lvBookings.BeginUpdate();
            lvBookings.Items.Clear();


            foreach (var b in manager.All())
            {
                var item = new ListViewItem(new[]
                    {
                        b.RoomNumber,
                        b.CheckIn.ToString("yyyy-MM-dd HH:mm"),
                        b.CheckOut.ToString("yyyy-MM-dd HH:mm"),
                        b.GuestName
                    });
                lvBookings.Items.Add(item);
            }

            lvBookings.AutoResizeColumns(ColumnHeaderAutoResizeStyle.ColumnContent);
            lvBookings.EndUpdate();
            SetStatus($"Loaded {lvBookings.Items.Count} booking(s).", success: true);
        }

        //void to load selected booking into inputs
        private void LoadSelectionIntoInputs()
        {
            if (lvBookings.SelectedItems.Count == 0) return;
            var sel = lvBookings.SelectedItems[0];
            txtRoom.Text = sel.SubItems[0].Text;
            dtIn.Value = DateTime.Parse(sel.SubItems[1].Text);
            dtOut.Value = DateTime.Parse(sel.SubItems[2].Text);
            txtGuest.Text = sel.SubItems[3].Text;
            SetStatus("Loaded Selection into inputs." , success: true);
        }


        //void to update the Status Label
        private void SetStatus(string message, bool success)
        {
            lblStatus.Text = message;
            lblStatus.ForeColor = success ? Color.FromArgb(24, 128, 56) : Color.FromArgb(176, 32, 32);
        }

        //Void to clear all inputs
        private void ClearInputs()
        {
            txtGuest.Clear();
            txtRoom.Clear();
            txtGuest.Focus();
        }

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnRoom = new Button();
            label1 = new Label();
            btnCancel = new Button();
            btnView = new Button();
            btnExit = new Button();
            dtIn = new DateTimePicker();
            label2 = new Label();
            label3 = new Label();
            dtOut = new DateTimePicker();
            label4 = new Label();
            label5 = new Label();
            txtGuest = new TextBox();
            txtRoom = new TextBox();
            lblStatus = new Label();
            lvBookings = new ListView();
            Room = new ColumnHeader();
            Check_In = new ColumnHeader();
            Check_Out = new ColumnHeader();
            Guest = new ColumnHeader();
            SuspendLayout();
            // 
            // btnRoom
            // 
            btnRoom.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRoom.Location = new Point(162, 400);
            btnRoom.Name = "btnRoom";
            btnRoom.Size = new Size(133, 41);
            btnRoom.TabIndex = 0;
            btnRoom.Text = "Book Room";
            btnRoom.UseVisualStyleBackColor = true;
            btnRoom.Click += btnBook_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Black;
            label1.Font = new Font("Segoe UI", 28F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ButtonHighlight;
            label1.Location = new Point(153, 40);
            label1.Name = "label1";
            label1.Size = new Size(966, 74);
            label1.TabIndex = 1;
            label1.Text = "WELCOME TO THE WRENFIELD HOTEL";
            // 
            // btnCancel
            // 
            btnCancel.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCancel.Location = new Point(355, 400);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(172, 41);
            btnCancel.TabIndex = 2;
            btnCancel.Text = "Cancel Booking";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // btnView
            // 
            btnView.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnView.Location = new Point(582, 400);
            btnView.Name = "btnView";
            btnView.Size = new Size(181, 41);
            btnView.TabIndex = 3;
            btnView.Text = "View All Bookings";
            btnView.UseVisualStyleBackColor = true;
            btnView.Click += btnView_Click;
            // 
            // btnExit
            // 
            btnExit.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnExit.Location = new Point(852, 400);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(139, 41);
            btnExit.TabIndex = 4;
            btnExit.Text = "Exit";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnView_Click;
            // 
            // dtIn
            // 
            dtIn.Location = new Point(257, 261);
            dtIn.Name = "dtIn";
            dtIn.Size = new Size(304, 31);
            dtIn.TabIndex = 5;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = SystemColors.Control;
            label2.Location = new Point(130, 188);
            label2.Name = "label2";
            label2.Size = new Size(119, 25);
            label2.TabIndex = 6;
            label2.Text = "Guest Name:";
            label2.Click += label2_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = SystemColors.Control;
            label3.Location = new Point(165, 266);
            label3.Name = "label3";
            label3.Size = new Size(86, 25);
            label3.TabIndex = 7;
            label3.Text = "Check-In:";
            // 
            // dtOut
            // 
            dtOut.Location = new Point(728, 260);
            dtOut.Name = "dtOut";
            dtOut.Size = new Size(319, 31);
            dtOut.TabIndex = 8;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = SystemColors.Control;
            label4.Location = new Point(611, 266);
            label4.Name = "label4";
            label4.Size = new Size(102, 25);
            label4.TabIndex = 9;
            label4.Text = "Check-Out:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = SystemColors.Control;
            label5.Location = new Point(582, 188);
            label5.Name = "label5";
            label5.Size = new Size(140, 25);
            label5.TabIndex = 10;
            label5.Text = "Room Number:";
            // 
            // txtGuest
            // 
            txtGuest.Location = new Point(268, 188);
            txtGuest.Name = "txtGuest";
            txtGuest.Size = new Size(293, 31);
            txtGuest.TabIndex = 11;
            txtGuest.TextChanged += textBox1_TextChanged;
            // 
            // txtRoom
            // 
            txtRoom.Location = new Point(728, 188);
            txtRoom.Name = "txtRoom";
            txtRoom.Size = new Size(242, 31);
            txtRoom.TabIndex = 12;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblStatus.ForeColor = SystemColors.Control;
            lblStatus.Location = new Point(130, 700);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(65, 25);
            lblStatus.TabIndex = 14;
            lblStatus.Text = "Ready.";
            // 
            // lvBookings
            // 
            lvBookings.Columns.AddRange(new ColumnHeader[] { Room, Check_In, Check_Out, Guest });
            lvBookings.Location = new Point(142, 461);
            lvBookings.Name = "lvBookings";
            lvBookings.Size = new Size(872, 226);
            lvBookings.TabIndex = 15;
            lvBookings.UseCompatibleStateImageBehavior = false;
            // 
            // Room
            // 
            Room.Width = 80;
            // 
            // Check_In
            // 
            Check_In.Width = 140;
            // 
            // Check_Out
            // 
            Check_Out.Width = 140;
            // 
            // Guest
            // 
            Guest.Width = 250;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Black;
            ClientSize = new Size(1143, 750);
            Controls.Add(lvBookings);
            Controls.Add(lblStatus);
            Controls.Add(txtRoom);
            Controls.Add(txtGuest);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(dtOut);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(dtIn);
            Controls.Add(btnExit);
            Controls.Add(btnView);
            Controls.Add(btnCancel);
            Controls.Add(label1);
            Controls.Add(btnRoom);
            Margin = new Padding(4, 5, 4, 5);
            Name = "Form1";
            Text = "Hotel Booking Manager";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnRoom;
        private Label label1;
        private Button btnCancel;
        private Button btnView;
        private Button btnExit;
        private DateTimePicker dtIn;
        private Label label2;
        private Label label3;
        private DateTimePicker dtOut;
        private Label label4;
        private Label label5;
        private TextBox txtGuest;
        private TextBox txtRoom;
        private Label lblStatus;
        private ListView lvBookings;
        private ColumnHeader Room;
        private ColumnHeader Check_In;
        private ColumnHeader Check_Out;
        private ColumnHeader Guest;
    }
}
