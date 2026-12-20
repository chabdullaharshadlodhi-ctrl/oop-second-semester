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
    public partial class AdminForm : Form
    {
        public AdminForm()
        {
            InitializeComponent();
        }

        private void LoadPatients(List<Patient> list)
        {
            dgvPatients.Rows.Clear();
            for (int i = 0; i < list.Count; i++)
            {
                Patient p = list[i];
                dgvPatients.Rows.Add(p.id, p.name, p.age, p.disease);
            }
        }

        private void AdminForm_Load(object sender, EventArgs e)
        {
            LoadPatients(PatientService.getAllPatients());
        }

        private void btnShowAll_Click(object sender, EventArgs e)
        {
            LoadPatients(PatientService.getAllPatients());
        }

        private void btnShowAll_Click_1(object sender, EventArgs e)
        {
            LoadPatients(PatientService.getAllPatients());
        }

        private void ClearFields()
        {
            txtId.Clear();
            txtName.Clear();
            txtAge.Clear();
            txtDisease.Clear();
            txtId.Focus();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtId.Text.Trim(), out int id))
            {
                MessageBox.Show("Please enter a valid numeric Patient ID.", "Invalid ID",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!int.TryParse(txtAge.Text.Trim(), out int age))
            {
                MessageBox.Show("Please enter a valid numeric Age.", "Invalid Age",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Patient p = new Patient(id, txtName.Text.Trim(), age, txtDisease.Text.Trim());
            string result = PatientService.addPatient(p);

            MessageBox.Show(result, "Add Patient", MessageBoxButtons.OK, MessageBoxIcon.Information);

            if (result == "Patient added and saved.")
            {
                LoadPatients(PatientService.getAllPatients());
                ClearFields();
            }
        }

        private void dgvPatients_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvPatients.Rows[e.RowIndex];
                txtId.Text = row.Cells[0].Value?.ToString();
                txtName.Text = row.Cells[1].Value?.ToString();
                txtAge.Text = row.Cells[2].Value?.ToString();
                txtDisease.Text = row.Cells[3].Value?.ToString();
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtId.Text.Trim(), out int id))
            {
                MessageBox.Show("Please enter or select a valid numeric Patient ID.", "Invalid ID",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!int.TryParse(txtAge.Text.Trim(), out int age))
            {
                MessageBox.Show("Please enter a valid numeric Age.", "Invalid Age",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Patient updated = new Patient(id, txtName.Text.Trim(), age, txtDisease.Text.Trim());
            string result = PatientService.updatePatient(updated);

            MessageBox.Show(result, "Update Patient", MessageBoxButtons.OK, MessageBoxIcon.Information);

            if (result == "Patient updated and saved.")
            {
                LoadPatients(PatientService.getAllPatients());
                ClearFields();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtId.Text.Trim(), out int id))
            {
                MessageBox.Show("Please enter or select a valid numeric Patient ID.", "Invalid ID",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirm = MessageBox.Show(
                "Delete patient ID " + id + " and their linked login account?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                string result = PatientService.deletePatient(id);
                MessageBox.Show(result, "Delete Patient", MessageBoxButtons.OK, MessageBoxIcon.Information);

                if (result == "Patient and linked account deleted.")
                {
                    LoadPatients(PatientService.getAllPatients());
                    ClearFields();
                }
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string name = txtSearch.Text.Trim();
            if (name == "")
            {
                MessageBox.Show("Please enter a patient name to search.", "Search",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            List<Patient> results = PatientService.searchByName(name);
            LoadPatients(results);

            if (results.Count == 0)
            {
                MessageBox.Show("No patients found with that name.", "Search",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnHistory_Click(object sender, EventArgs e)
        {
            LoadPatients(PatientService.getHistory());
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
