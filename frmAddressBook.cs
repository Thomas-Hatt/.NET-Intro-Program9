using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Program_9
{
    public partial class frmAddressBook : Form
    {
        public frmAddressBook()
        {
            InitializeComponent();
        }

        private void tblContactsBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.tblContactsBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.contactsDataSet1);

        }

        private void frmAddressBook_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'contactsDataSet1.tblContacts' table. You can move, or remove it, as needed.
            this.tblContactsTableAdapter.Fill(this.contactsDataSet1.tblContacts);

        }

        private void tblContactsDataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnQueryByName_Click(object sender, EventArgs e)
        {
            // Show records by Name
            this.tblContactsTableAdapter.FillByName(this.contactsDataSet1.tblContacts, txtSearch.Text);
        }

        private void btnDisplayAll_Click(object sender, EventArgs e)
        {
            // Show all records
            this.tblContactsTableAdapter.Fill(this.contactsDataSet1.tblContacts);
        }

        private void btnDetails_Click(object sender, EventArgs e)
        {
            // Ensure that a row was selected
            if (tblContactsDataGridView.SelectedRows.Count == 0)
            {
                MessageBox.Show("Select a contact to view");
            }
            else
            {
                // Get the unique ID of the contact to send to frmAddressBook
                int intID = int.Parse(tblContactsDataGridView.CurrentRow.Cells[0].Value.ToString());

                // Open frmDetails.cs
                frmDetails frmDetails = new frmDetails(intID);
                frmDetails.ShowDialog();

                // Clear search text
                txtSearch.Clear();

                // Display all records
                this.tblContactsTableAdapter.Fill(this.contactsDataSet1.tblContacts);
            }
            
        }
    }
}
