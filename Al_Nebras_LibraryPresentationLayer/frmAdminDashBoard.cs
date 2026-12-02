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

namespace PresentationLayer
{
    public partial class frmAdminDashBoard : Form
    {
        public frmAdminDashBoard()
        {
            InitializeComponent();
        }
        DataTable dtAmineTableData;

        private void LoadAllReservations()
        {
            dtAmineTableData = clsReservation.GetAllReservations();
            dgvAdmineDataTable.DataSource = dtAmineTableData;
            //dgvReservationsTable.Visible = true;
            //dgvFinesTable.Visible = false;
            dgvAdmineDataTable.ContextMenuStrip = cmsReservationsMenu;
        }

        private void LoadAllFines()
        {
            dtAmineTableData = clsFine.GetAllFines();
            dgvAdmineDataTable.DataSource = dtAmineTableData;
            //dgvAdmineTableDataTable.Visible = false;
            //dgvFinesTable.Visible = true;
            dgvAdmineDataTable.ContextMenuStrip = cmsFinesMenu;
        }

        private void RefreshDataBasedOnSelection()
        {
            if (cbTableType.SelectedIndex == 0)
            {
                LoadAllReservations();
            }
            else if (cbTableType.SelectedIndex == 1)
            {
                LoadAllFines();
            }
        }

        private void frmAdminDashBoard_Load(object sender, EventArgs e)
        {
            cbTableType.SelectedIndex = 0;
            RefreshDataBasedOnSelection();

            if (dgvAdmineDataTable.RowCount > 0)
            {

                dgvAdmineDataTable.DefaultCellStyle.Font = new Font("Segoe UI", 14, FontStyle.Regular);
                dgvAdmineDataTable.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 16, FontStyle.Bold);
                dgvAdmineDataTable.RowTemplate.Height = 100;
                dgvAdmineDataTable.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
                dgvAdmineDataTable.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            }
        }

        private void cbTableType_SelectedIndexChanged(object sender, EventArgs e)
        {
            RefreshDataBasedOnSelection();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            RefreshDataBasedOnSelection();
        }

        private void deactivateToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if(clsReservation.DeactivateReservation(int.Parse(dgvAdmineDataTable.CurrentRow.Cells[0].Value.ToString())))
            {
                MessageBox.Show("Reservation Deactivated Successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                RefreshDataBasedOnSelection();
            }
            else
            {
                MessageBox.Show("Failed to Deactivate Reservation", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void setAsPaidToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }
    }// Class End
}
