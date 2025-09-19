using System.Drawing;
using System.Windows.Forms;

namespace Assignment_4._1
{
    partial class Form1
    {
        private System.ComponentModel.IContainer? components = null;

        private Label lblFirstName;
        private Label lblLastName;
        private Label lblMobilePhone;
        private Label lblWorkPhone;
        private Label lblAddress;

        private TextBox txtFirstName;
        private TextBox txtLastName;
        private TextBox txtMobilePhone;
        private TextBox txtWorkPhone;
        private TextBox txtAddress;

        private DataGridView dgvContacts;

        private Button btnAdd;
        private Button btnDelete;
        private Button btnSearch;
        private Button btnClear;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblFirstName = new Label();
            lblLastName = new Label();
            lblMobilePhone = new Label();
            lblWorkPhone = new Label();
            lblAddress = new Label();
            txtFirstName = new TextBox();
            txtLastName = new TextBox();
            txtMobilePhone = new TextBox();
            txtWorkPhone = new TextBox();
            txtAddress = new TextBox();
            dgvContacts = new DataGridView();
            btnAdd = new Button();
            btnDelete = new Button();
            btnSearch = new Button();
            btnClear = new Button();
            lblSearch = new Label();
            txtSearchName = new TextBox();
            ((System.ComponentModel.ISupportInitialize)dgvContacts).BeginInit();
            SuspendLayout();
            // 
            // lblFirstName
            // 
            lblFirstName.AutoSize = true;
            lblFirstName.Location = new Point(41, 20);
            lblFirstName.Name = "lblFirstName";
            lblFirstName.Size = new Size(101, 25);
            lblFirstName.TabIndex = 0;
            lblFirstName.Text = "First Name:";
            // 
            // lblLastName
            // 
            lblLastName.AutoSize = true;
            lblLastName.Location = new Point(41, 76);
            lblLastName.Name = "lblLastName";
            lblLastName.Size = new Size(99, 25);
            lblLastName.TabIndex = 1;
            lblLastName.Text = "Last Name:";
            // 
            // lblMobilePhone
            // 
            lblMobilePhone.AutoSize = true;
            lblMobilePhone.Location = new Point(41, 132);
            lblMobilePhone.Name = "lblMobilePhone";
            lblMobilePhone.Size = new Size(126, 25);
            lblMobilePhone.TabIndex = 2;
            lblMobilePhone.Text = "Mobile Phone:";
            // 
            // lblWorkPhone
            // 
            lblWorkPhone.AutoSize = true;
            lblWorkPhone.Location = new Point(371, 20);
            lblWorkPhone.Name = "lblWorkPhone";
            lblWorkPhone.Size = new Size(113, 25);
            lblWorkPhone.TabIndex = 3;
            lblWorkPhone.Text = "Work Phone:";
            // 
            // lblAddress
            // 
            lblAddress.AutoSize = true;
            lblAddress.Location = new Point(389, 73);
            lblAddress.Name = "lblAddress";
            lblAddress.Size = new Size(81, 25);
            lblAddress.TabIndex = 4;
            lblAddress.Text = "Address:";
            // 
            // txtFirstName
            // 
            txtFirstName.Location = new Point(148, 17);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.Size = new Size(150, 31);
            txtFirstName.TabIndex = 5;
            // 
            // txtLastName
            // 
            txtLastName.Location = new Point(148, 73);
            txtLastName.Name = "txtLastName";
            txtLastName.Size = new Size(150, 31);
            txtLastName.TabIndex = 6;
            // 
            // txtMobilePhone
            // 
            txtMobilePhone.Location = new Point(173, 129);
            txtMobilePhone.Name = "txtMobilePhone";
            txtMobilePhone.Size = new Size(150, 31);
            txtMobilePhone.TabIndex = 7;
            // 
            // txtWorkPhone
            // 
            txtWorkPhone.Location = new Point(490, 17);
            txtWorkPhone.Name = "txtWorkPhone";
            txtWorkPhone.Size = new Size(150, 31);
            txtWorkPhone.TabIndex = 8;
            // 
            // txtAddress
            // 
            txtAddress.Location = new Point(490, 70);
            txtAddress.Name = "txtAddress";
            txtAddress.Size = new Size(300, 31);
            txtAddress.TabIndex = 9;
            // 
            // dgvContacts
            // 
            dgvContacts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvContacts.Location = new Point(12, 180);
            dgvContacts.Name = "dgvContacts";
            dgvContacts.RowHeadersWidth = 62;
            dgvContacts.Size = new Size(926, 320);
            dgvContacts.TabIndex = 10;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(30, 525);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(112, 34);
            btnAdd.TabIndex = 11;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(216, 525);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(112, 34);
            btnDelete.TabIndex = 12;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(402, 525);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(112, 34);
            btnSearch.TabIndex = 13;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(588, 525);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(112, 34);
            btnClear.TabIndex = 14;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // lblSearch
            // 
            lblSearch.AutoSize = true;
            lblSearch.Location = new Point(389, 132);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(145, 25);
            lblSearch.TabIndex = 15;
            lblSearch.Text = "Search by Name:";
            // 
            // txtSearchName
            // 
            txtSearchName.Location = new Point(525, 129);
            txtSearchName.Name = "txtSearchName";
            txtSearchName.Size = new Size(265, 31);
            txtSearchName.TabIndex = 16;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(960, 580);
            Controls.Add(txtSearchName);
            Controls.Add(lblSearch);
            Controls.Add(lblFirstName);
            Controls.Add(lblLastName);
            Controls.Add(lblMobilePhone);
            Controls.Add(lblWorkPhone);
            Controls.Add(lblAddress);
            Controls.Add(txtFirstName);
            Controls.Add(txtLastName);
            Controls.Add(txtMobilePhone);
            Controls.Add(txtWorkPhone);
            Controls.Add(txtAddress);
            Controls.Add(dgvContacts);
            Controls.Add(btnAdd);
            Controls.Add(btnDelete);
            Controls.Add(btnSearch);
            Controls.Add(btnClear);
            Name = "Form1";
            Text = "Contacts";
            ((System.ComponentModel.ISupportInitialize)dgvContacts).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
        private Label lblSearch;
        private TextBox txtSearchName;
    }
}
