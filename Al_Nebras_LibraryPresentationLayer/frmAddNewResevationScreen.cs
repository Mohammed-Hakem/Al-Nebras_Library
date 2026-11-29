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

        private clsReservation Reservation;

        public frmAddNewResevationScreen(int UserID,int CopyID)
        {
            InitializeComponent();
            this.UserID = UserID;
            this.CopyID = CopyID;
        }

        private void btnReserve_Click(object sender, EventArgs e)
        {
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


    }//Class End
}
