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
    public partial class PatientForm : Form
    {
       
        private MUser currentUser;

        public PatientForm()
        {
            InitializeComponent();
        }

        public PatientForm(MUser user)
        {
            InitializeComponent();
            currentUser = user;
        }

        private void PatientForm_Load(object sender, EventArgs e)
        {
            Patient p = PatientService.findById(currentUser.patientId);
            if (p == null)
            {
                MessageBox.Show("Patient record not found.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }

            txtId.Text = p.id.ToString();
            txtName.Text = p.name;
            txtAge.Text = p.age.ToString();
            txtDisease.Text = p.disease;
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtAge.Text.Trim(), out int age))
            {
                MessageBox.Show("Please enter a valid numeric Age.", "Invalid Age",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string result = PatientService.selfUpdate(currentUser.patientId, txtName.Text.Trim(), age);
            MessageBox.Show(result, "Update Profile", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
