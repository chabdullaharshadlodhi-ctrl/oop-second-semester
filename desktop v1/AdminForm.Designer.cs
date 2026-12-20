namespace desktop_v1
{
    partial class AdminForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblTitle = new Label();
            btnLogout = new Button();
            lblId = new Label();
            txtId = new TextBox();
            lblName = new Label();
            txtName = new TextBox();
            lblAge = new Label();
            txtAge = new TextBox();
            lblDisease = new Label();
            txtDisease = new TextBox();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnClear = new Button();
            lblSearch = new Label();
            txtSearch = new TextBox();
            btnSearch = new Button();
            btnShowAll = new Button();
            btnHistory = new Button();
            dgvPatients = new DataGridView();
            colId = new DataGridViewTextBoxColumn();
            colName = new DataGridViewTextBoxColumn();
            colAge = new DataGridViewTextBoxColumn();
            colDisease = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dgvPatients).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitle.Location = new Point(20, 15);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(306, 25);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "ADMIN DASHBOARD - PATIENTS";
            // 
            // btnLogout
            // 
            btnLogout.Location = new Point(741, 14);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(95, 32);
            btnLogout.TabIndex = 1;
            btnLogout.Text = "Logout";
            btnLogout.UseVisualStyleBackColor = true;
            btnLogout.Click += btnLogout_Click;
            // 
            // lblId
            // 
            lblId.AutoSize = true;
            lblId.Location = new Point(20, 75);
            lblId.Name = "lblId";
            lblId.Size = new Size(73, 19);
            lblId.TabIndex = 2;
            lblId.Text = "Patient ID:";
            // 
            // txtId
            // 
            txtId.Location = new Point(110, 72);
            txtId.Name = "txtId";
            txtId.Size = new Size(180, 25);
            txtId.TabIndex = 3;
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Location = new Point(20, 118);
            lblName.Name = "lblName";
            lblName.Size = new Size(48, 19);
            lblName.TabIndex = 4;
            lblName.Text = "Name:";
            // 
            // txtName
            // 
            txtName.Location = new Point(110, 115);
            txtName.Name = "txtName";
            txtName.Size = new Size(180, 25);
            txtName.TabIndex = 5;
            // 
            // lblAge
            // 
            lblAge.AutoSize = true;
            lblAge.Location = new Point(20, 161);
            lblAge.Name = "lblAge";
            lblAge.Size = new Size(36, 19);
            lblAge.TabIndex = 6;
            lblAge.Text = "Age:";
            // 
            // txtAge
            // 
            txtAge.Location = new Point(110, 158);
            txtAge.Name = "txtAge";
            txtAge.Size = new Size(180, 25);
            txtAge.TabIndex = 7;
            // 
            // lblDisease
            // 
            lblDisease.AutoSize = true;
            lblDisease.Location = new Point(20, 204);
            lblDisease.Name = "lblDisease";
            lblDisease.Size = new Size(58, 19);
            lblDisease.TabIndex = 8;
            lblDisease.Text = "Disease:";
            // 
            // txtDisease
            // 
            txtDisease.Location = new Point(110, 201);
            txtDisease.Name = "txtDisease";
            txtDisease.Size = new Size(180, 25);
            txtDisease.TabIndex = 9;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(20, 255);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(128, 36);
            btnAdd.TabIndex = 10;
            btnAdd.Text = "Add Patient";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(162, 255);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(128, 36);
            btnUpdate.TabIndex = 11;
            btnUpdate.Text = "Update Patient";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(20, 305);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(128, 36);
            btnDelete.TabIndex = 12;
            btnDelete.Text = "Delete Patient";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(162, 305);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(128, 36);
            btnClear.TabIndex = 13;
            btnClear.Text = "Clear Fields";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // lblSearch
            // 
            lblSearch.AutoSize = true;
            lblSearch.Location = new Point(320, 75);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(92, 19);
            lblSearch.TabIndex = 14;
            lblSearch.Text = "Search Name:";
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(415, 72);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(180, 25);
            txtSearch.TabIndex = 15;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(605, 70);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(75, 29);
            btnSearch.TabIndex = 16;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // btnShowAll
            // 
            btnShowAll.Location = new Point(686, 70);
            btnShowAll.Name = "btnShowAll";
            btnShowAll.Size = new Size(74, 29);
            btnShowAll.TabIndex = 17;
            btnShowAll.Text = "Show All";
            btnShowAll.UseVisualStyleBackColor = true;
            btnShowAll.Click += btnShowAll_Click_1;
            // 
            // btnHistory
            // 
            btnHistory.Location = new Point(766, 70);
            btnHistory.Name = "btnHistory";
            btnHistory.Size = new Size(70, 29);
            btnHistory.TabIndex = 18;
            btnHistory.Text = "History";
            btnHistory.UseVisualStyleBackColor = true;
            btnHistory.Click += btnHistory_Click;
            // 
            // dgvPatients
            // 
            dgvPatients.AllowUserToAddRows = false;
            dgvPatients.AllowUserToDeleteRows = false;
            dgvPatients.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPatients.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPatients.Columns.AddRange(new DataGridViewColumn[] { colId, colName, colAge, colDisease });
            dgvPatients.Location = new Point(320, 115);
            dgvPatients.MultiSelect = false;
            dgvPatients.Name = "dgvPatients";
            dgvPatients.ReadOnly = true;
            dgvPatients.RowHeadersVisible = false;
            dgvPatients.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPatients.Size = new Size(516, 375);
            dgvPatients.TabIndex = 19;
            dgvPatients.CellClick += dgvPatients_CellClick;
            // 
            // colId
            // 
            colId.FillWeight = 50F;
            colId.HeaderText = "ID";
            colId.Name = "colId";
            colId.ReadOnly = true;
            // 
            // colName
            // 
            colName.FillWeight = 120F;
            colName.HeaderText = "Name";
            colName.Name = "colName";
            colName.ReadOnly = true;
            // 
            // colAge
            // 
            colAge.FillWeight = 50F;
            colAge.HeaderText = "Age";
            colAge.Name = "colAge";
            colAge.ReadOnly = true;
            // 
            // colDisease
            // 
            colDisease.FillWeight = 130F;
            colDisease.HeaderText = "Disease";
            colDisease.Name = "colDisease";
            colDisease.ReadOnly = true;
            // 
            // AdminForm
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(860, 520);
            Controls.Add(dgvPatients);
            Controls.Add(btnHistory);
            Controls.Add(btnShowAll);
            Controls.Add(btnSearch);
            Controls.Add(txtSearch);
            Controls.Add(lblSearch);
            Controls.Add(btnClear);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnAdd);
            Controls.Add(txtDisease);
            Controls.Add(lblDisease);
            Controls.Add(txtAge);
            Controls.Add(lblAge);
            Controls.Add(txtName);
            Controls.Add(lblName);
            Controls.Add(txtId);
            Controls.Add(lblId);
            Controls.Add(btnLogout);
            Controls.Add(lblTitle);
            Font = new Font("Segoe UI", 10F);
            Name = "AdminForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Hospital Management - Admin Dashboard";
            Load += AdminForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvPatients).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Label lblId;
        private System.Windows.Forms.TextBox txtId;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label lblAge;
        private System.Windows.Forms.TextBox txtAge;
        private System.Windows.Forms.Label lblDisease;
        private System.Windows.Forms.TextBox txtDisease;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Button btnShowAll;
        private System.Windows.Forms.Button btnHistory;
        private System.Windows.Forms.DataGridView dgvPatients;
        private System.Windows.Forms.DataGridViewTextBoxColumn colId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAge;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDisease;
    }
}
