using Library_BusinessLayer;
using PresentationLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Al_Nebras_LibraryPresentationLayer
{
    public partial class frmUserDashboard : Form
    {
        private bool IsUser = false;
        private bool IsAdministrator = false;
        private byte AdministrativeLevel = 0;

        public frmUserDashboard()
        {
            InitializeComponent();
        }
        DataTable dtUserTableData;
        
        private void ConvertToUserMode()
        {
            cbTableType.Items.AddRange(new object[] { "Reservstion", "Fines" });
        }

        private void UserDashboard_Load(object sender, EventArgs e)
        {
            cbTableType.Items.Clear();
            cbTableType.Items.Add("Books");
            cbTableType.SelectedIndex = 0;

            RefreshDataBasedOnSelection();

            if (dgvUserTable.RowCount > 0)
            {
               
                dgvUserTable.DefaultCellStyle.Font = new Font("Segoe UI", 14, FontStyle.Regular);
                dgvUserTable.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 16, FontStyle.Bold);
                dgvUserTable.RowTemplate.Height = 100;
                dgvUserTable.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
                dgvUserTable.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            }

            if (IsUser)
            {
                ConvertToUserMode();
            }

            lblDate.Text = DateTime.Now.ToString("dd/MM/yyyy");
        }

        private void dgvAllBooks_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (cbTableType.SelectedIndex != 0)
            {
                return;
            }

            ctrlBookInfo.BookID = int.Parse(dgvUserTable.CurrentRow.Cells[0].Value.ToString());
            ctrlBookInfo.LoadBookInfo();

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void CheckAdministrativeLevel(byte Level)
        {
            if (Level == 0)
            {
                AdministrativeLevel = 0;
                IsUser = false;
            }
            else if (Level == 1)
            {
                AdministrativeLevel = 1;
                IsUser = true;
            }
            else if(Level == 2)
            {
                AdministrativeLevel = 2;
                IsUser = true;
                IsAdministrator = true;
            }
            IsAdministrator = (AdministrativeLevel == 2) ? true : false;
            IsUser = (AdministrativeLevel == 1 || AdministrativeLevel == 2) ? true : false;
            btnAccountSettings.Enabled = IsUser;
            btnAccountSettings.Visible = IsUser;
            btnLogin.Enabled = !IsUser;
            btnLogin.Visible = !IsUser;

            btnAdminDashboard.Enabled = IsAdministrator;
            btnAdminDashboard.Visible = IsAdministrator;
            
        }

        private void btnLogIn_Click(object sender, EventArgs e)
        {
            frmAccountSettings LoginForm = new frmAccountSettings();
            LoginForm.DataBack += CheckAdministrativeLevel;
            LoginForm.ShowDialog();
            ConvertToUserMode();
        }

        private void btnAdminDashboard_Click(object sender, EventArgs e)
        {
            if (AdministrativeLevel == 2)
            {
                if (clsGlobal.CurrentUser.Admine.IsActive)
                {
                    frmAdminDashBoard frm = new frmAdminDashBoard();
                    frm.ShowDialog();
                }
                else
                {
                    MessageBox.Show("     Your admin account is not active.\nPlease contact the system administrator.", "Inactive Admin Account", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }

        }

        private void LoadBooksData()
        {
            dtUserTableData = clsBook.GetAllBooks();
            dgvUserTable.DataSource = dtUserTableData;

            dgvUserTable.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;

            if (cbFullDetails.Checked)
            {
                dgvUserTable.Columns[3].Visible = true;
                dgvUserTable.Columns[4].Visible = true;
                dgvUserTable.Columns[5].Visible = true;
                dgvUserTable.Columns[6].Visible = true;
                dgvUserTable.Columns[7].Visible = true;
            }
            else
            {
                dgvUserTable.Columns[3].Visible = false;
                dgvUserTable.Columns[4].Visible = false;
                dgvUserTable.Columns[5].Visible = false;
                dgvUserTable.Columns[6].Visible = false;
                dgvUserTable.Columns[7].Visible = false;

            }

            dgvUserTable.Columns[8].HeaderText = "Availability";

            ctrlBookInfo.Enabled = true;
            ctrlBookInfo.Visible = true;
            btnReserve.Visible = true;
            btnReserve.Enabled = true;
        }

        private void LoadReservationsData()
        {
            dtUserTableData = clsGlobal.CurrentUser.GetAllResevations();
            dgvUserTable.DataSource = dtUserTableData;

            dgvUserTable.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;

            ctrlBookInfo.Enabled = false;
            ctrlBookInfo.Visible = false;
            btnReserve.Visible = false;
            btnReserve.Enabled = false;
        }

        private void LoadFinesData()
        {
            dtUserTableData = clsGlobal.CurrentUser.GetAllFines();
            dgvUserTable.DataSource = dtUserTableData;

            dgvUserTable.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;

            ctrlBookInfo.Enabled = false;
            ctrlBookInfo.Visible = false;
            btnReserve.Visible = false;
            btnReserve.Enabled = false;
        }

        private void RefreshDataBasedOnSelection()
        {
            switch (cbTableType.SelectedIndex)
            {
                case 1:
                    LoadReservationsData();
                    dgvUserTable.ContextMenuStrip = null;
                    break;
                case 2:
                    LoadFinesData();
                    dgvUserTable.ContextMenuStrip = cmsFinesMenu;
                    break;
                default:
                    LoadBooksData();
                    dgvUserTable.ContextMenuStrip = cmsBooksMenu;
                    break;
            }

        }

        private void cbTableType_SelectedIndexChanged(object sender, EventArgs e)
        {
            RefreshDataBasedOnSelection();
        }

        private void btnAccountSettings_Click(object sender, EventArgs e)
        {
            frmAccountSettings frm = new frmAccountSettings(frmAccountSettings.enMode.ShowAccountInfo);
            frm.DataBack += CheckAdministrativeLevel;
            frm.ShowDialog();
            RefreshDataBasedOnSelection();
        }

        private void btnReserve_Click(object sender, EventArgs e)
        {
            if(clsGlobal.CurrentUser == null)
            {
                MessageBox.Show("Please log in to reserve a book.");
                return;
            }
            if (ctrlBookInfo.BookID == -1)
            {
                MessageBox.Show("Please select a book to reserve.");
                return;
            }

            if (ctrlBookInfo.IsAvailable)
            {
                int CopyID = clsBook.GetAvailableCopyIdOfBook(ctrlBookInfo.BookID);
                frmAddNewResevationScreen frm = new frmAddNewResevationScreen(clsGlobal.CurrentUser.UserID, CopyID);
                frm.ShowDialog();
            }
            else
            {
                MessageBox.Show("This book is not available for reservation.");
            }

            RefreshDataBasedOnSelection();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            RefreshDataBasedOnSelection();
        }

        private void payToolStripMenuItem_Click(object sender, EventArgs e)
        {
            clsFine.SetAsPaid(int.Parse(dgvUserTable.CurrentRow.Cells[0].Value.ToString()));
        }

       
    }//Class End
}
