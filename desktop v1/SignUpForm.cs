using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using HospitalManagement.Model;
using HospitalManagement.Services;

namespace desktop_v1
{
    public partial class SignUpForm : Form
    {
        public SignUpForm()
        {
            InitializeComponent();
        }

        private void SignUpForm_Load(object sender, EventArgs e)
        {

        }

        private void btnCreateAccount_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (!int.TryParse(txtPatientId.Text.Trim(), out int patientId))
            {
                MessageBox.Show("Please enter a valid numeric Patient ID.", "Invalid ID",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPatientId.Focus();
                return;
            }

            MUser newUser = new MUser(username, password, "Patient", patientId);
            string result = UserService.signUp(newUser);

            MessageBox.Show(result, "Sign Up", MessageBoxButtons.OK, MessageBoxIcon.Information);

            if (result == "Account created. You can now sign in.")
            {
                this.Close();
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
