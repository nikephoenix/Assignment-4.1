using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Assignment_4._1
{
    public partial class Form1 : Form
    {
        // Dictionary to store contacts, using the person's full name as the key.
        private readonly Dictionary<string, Person> phoneBook = new Dictionary<string, Person>();

        public Form1()
        {
            InitializeComponent();
            InitializeDataGridView();
        }

        private void InitializeDataGridView()
        {
            // Configure DataGridView columns.
            dgvContacts.AutoGenerateColumns = false;
            dgvContacts.ColumnCount = 5;

            dgvContacts.Columns[0].Name = "FirstName";
            dgvContacts.Columns[0].HeaderText = "First Name";
            dgvContacts.Columns[0].DataPropertyName = "FirstName";

            dgvContacts.Columns[1].Name = "LastName";
            dgvContacts.Columns[1].HeaderText = "Last Name";
            dgvContacts.Columns[1].DataPropertyName = "LastName";

            dgvContacts.Columns[2].Name = "MobilePhone";
            dgvContacts.Columns[2].HeaderText = "Mobile Phone";
            dgvContacts.Columns[2].DataPropertyName = "MobilePhone";

            dgvContacts.Columns[3].Name = "WorkPhone";
            dgvContacts.Columns[3].HeaderText = "Work Phone";
            dgvContacts.Columns[3].DataPropertyName = "WorkPhone";

            dgvContacts.Columns[4].Name = "Address";
            dgvContacts.Columns[4].HeaderText = "Address";
            dgvContacts.Columns[4].DataPropertyName = "Address";

            // Bind to an empty list initially so the grid paints cleanly.
            DisplayAllContacts();
        }

        // Shows all contacts in the grid.
        private void DisplayAllContacts()
        {
            var list = new List<Person>(phoneBook.Values);
            dgvContacts.DataSource = null;      // reset binding first
            dgvContacts.DataSource = list;
        }

        // Add button
        private void btnAdd_Click(object? sender, EventArgs e)
        {
            string firstName = txtFirstName.Text.Trim();
            string lastName = txtLastName.Text.Trim();
            string mobile = txtMobilePhone.Text.Trim();
            string workPhone = txtWorkPhone.Text.Trim();
            string address = txtAddress.Text.Trim();

            if (string.IsNullOrWhiteSpace(firstName) || string.IsNullOrWhiteSpace(lastName))
            {
                MessageBox.Show("First Name and Last Name are required.", "Input Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var p = new Person
            {
                FirstName = firstName,
                LastName = lastName,
                MobilePhone = mobile,
                WorkPhone = workPhone,
                Address = address
            };

            if (phoneBook.ContainsKey(p.FullName))
            {
                MessageBox.Show("A contact with this name already exists.", "Add Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            phoneBook.Add(p.FullName, p);
            ClearInputFields();
            DisplayAllContacts();
        }

        // Delete button
        private void btnDelete_Click(object? sender, EventArgs e)
        {
            if (dgvContacts.CurrentRow == null)
            {
                MessageBox.Show("Please select a contact to delete.", "Delete",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Build the key from the current row (assumes bound to Person)
            var first = dgvContacts.CurrentRow.Cells["FirstName"].Value?.ToString() ?? "";
            var last = dgvContacts.CurrentRow.Cells["LastName"].Value?.ToString() ?? "";
            string fullName = $"{first} {last}".Trim();

            if (string.IsNullOrWhiteSpace(fullName))
                return;

            var result = MessageBox.Show($"Delete {fullName}?",
                "Confirm Deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes && phoneBook.Remove(fullName))
            {
                DisplayAllContacts();
            }
        }

        // Search button — uses FirstName + LastName textboxes as the search key
        private void btnSearch_Click(object? sender, EventArgs e)
        {
            string searchName = txtSearchName.Text.Trim();

            if (string.IsNullOrWhiteSpace(searchName))
            {
                MessageBox.Show("Please enter a name to search.");
                return;
            }

            if (phoneBook.TryGetValue(searchName, out Person person))
            {
                // Fill the textboxes with the person's info
                txtFirstName.Text = person.FirstName;
                txtLastName.Text = person.LastName;
                txtMobilePhone.Text = person.MobilePhone;
                txtWorkPhone.Text = person.WorkPhone;
                txtAddress.Text = person.Address;

                MessageBox.Show($"Contact '{searchName}' found!");
            }
            else
            {
                MessageBox.Show($"Contact '{searchName}' not found.");
            }
        }

        // Clear button
        private void btnClear_Click(object? sender, EventArgs e)
        {
            ClearInputFields();
            DisplayAllContacts(); // show full list again after clearing inputs
        }

        // Utility: clear inputs
        private void ClearInputFields()
        {
            txtFirstName.Clear();
            txtLastName.Clear();
            txtMobilePhone.Clear();
            txtWorkPhone.Clear();
            txtAddress.Clear();
            txtFirstName.Focus();
        }
    }
}
