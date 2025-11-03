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
    public partial class frmDetails : Form
    {
        int _contactID;

        public frmDetails(int contactID)
        {
            _contactID = contactID;
            InitializeComponent();
        }

        private void tblContactsBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
        }

        private void tblContactsBindingNavigatorSaveItem_Click_1(object sender, EventArgs e)
        {
            this.Validate();
            this.tblContactsBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.contactsDataSet1);

        }

        private void frmDetails_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'contactsDataSet1.tblContacts' table. You can move, or remove it, as needed.
            this.tblContactsTableAdapter.FillByID(this.contactsDataSet1.tblContacts, _contactID);

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            // Close the current form
            this.Close();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            // Validate the data

            // Last Name
            if (lastNameTextBox.Text.Length < 2)
            {
                MessageBox.Show("Enter a last name");
                lastNameTextBox.Focus();
            }

            // First Name
            else if (firstNameTextBox.Text.Length < 2)
            {
                MessageBox.Show("Enter a first name");
                firstNameTextBox.Focus();
            }

            // Street
            else if (streetTextBox.Text.Length < 5)
            {
                MessageBox.Show("Enter a street name");
                streetTextBox.Focus();
            }

            // City
            else if (cityTextBox.Text.Length < 3)
            {
                MessageBox.Show("Enter a city name");
                cityTextBox.Focus();
            }

            // State
            else if (stateTextBox.Text.Length < 2)
            {
                MessageBox.Show("Enter the state");
                stateTextBox.Focus();
            }

            // Zip code
            else if (zipTextBox.Text.Length < 5)
            {
                MessageBox.Show("Enter a zip code");
                zipTextBox.Focus();
            }
            else
            {
                // Save the user's changes
                this.Validate();
                this.tblContactsBindingSource.EndEdit();
                this.tableAdapterManager.UpdateAll(this.contactsDataSet1);

                // Close the current form
                this.Close();
            }
        }
    }
}
