using Library_BusinessLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Al_Nebras_LibraryPresentationLayer
{
    public partial class frmAddNewResevationScreen : Form
    {
        private int UserID = -1;
        private int CopyID = -1;

        private int TotalPrice = 0;

        private clsReservation Reservation;


        public frmAddNewResevationScreen(int UserID,int CopyID)
        {
            InitializeComponent();
            this.UserID = UserID;
            this.CopyID = CopyID;
        }

        private void btnReserve_Click(object sender, EventArgs e)
        {
            if(clsReservation.FindByCopyID(CopyID) != null)
            {
                MessageBox.Show("This copy is already reserved.");
                return;
            }

            Reservation = new clsReservation();
            Reservation.UserID = UserID;
            Reservation.CopyID = CopyID;
            Reservation.ReservationDate = dtpFrom.Value;
            Reservation.ReservationEnd = dtpTo.Value;
            Reservation.IsActive = true;

            if (Reservation.Save())
            {
                MessageBox.Show("Reservation saved successfully.");
            }
            else
            {
                MessageBox.Show("Failed to save reservation.");
            }
        }

        private void frmAddNewResevationScreen_Load(object sender, EventArgs e)
        {
            dtpFrom.Value = DateTime.Now;
            dtpTo.Value = DateTime.Now;
        }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {
            dtpTo.Value = dtpFrom.Value.AddDays((int)numericUpDown1.Value);
            TotalPrice = (int)numericUpDown1.Value * 5; // Assuming $5 per day
            lblTotalPrice.Text = $"${TotalPrice}";
        }
    }//Class End
}
