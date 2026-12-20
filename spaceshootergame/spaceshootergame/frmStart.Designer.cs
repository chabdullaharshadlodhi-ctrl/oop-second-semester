namespace spaceshootergame
{
    partial class frmStart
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
            lblControls = new Label();
            btnStart = new Button();
            btnExit = new Button();
            lblBestScore = new Label();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.BackColor = Color.Transparent;
            lblTitle.Font = new Font("Segoe UI", 27.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(296, 64);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(312, 50);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "SPACE SHOOTER";
            // 
            // lblControls
            // 
            lblControls.AutoSize = true;
            lblControls.BackColor = Color.Transparent;
            lblControls.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblControls.ForeColor = Color.LightGray;
            lblControls.Location = new Point(296, 156);
            lblControls.Name = "lblControls";
            lblControls.Size = new Size(312, 21);
            lblControls.TabIndex = 1;
            lblControls.Text = "Left / Right Arrows: Move   |   Spacebar: Fire";
            // 
            // btnStart
            // 
            btnStart.BackColor = Color.DodgerBlue;
            btnStart.FlatStyle = FlatStyle.Flat;
            btnStart.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnStart.ForeColor = Color.White;
            btnStart.Location = new Point(101, 266);
            btnStart.Name = "btnStart";
            btnStart.Size = new Size(220, 50);
            btnStart.TabIndex = 2;
            btnStart.Text = "START GAME";
            btnStart.UseVisualStyleBackColor = false;
            btnStart.Click += btnStart_Click;
            // 
            // btnExit
            // 
            btnExit.BackColor = Color.Crimson;
            btnExit.FlatStyle = FlatStyle.Flat;
            btnExit.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnExit.ForeColor = Color.White;
            btnExit.Location = new Point(582, 266);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(220, 50);
            btnExit.TabIndex = 3;
            btnExit.Text = "EXIT";
            btnExit.UseVisualStyleBackColor = false;
            btnExit.Click += btnExit_Click;
            // 
            // lblBestScore
            // 
            lblBestScore.BackColor = Color.Transparent;
            lblBestScore.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblBestScore.ForeColor = Color.Gold;
            lblBestScore.Location = new Point(296, 200);
            lblBestScore.Name = "lblBestScore";
            lblBestScore.Size = new Size(312, 28);
            lblBestScore.TabIndex = 4;
            lblBestScore.Text = "Best Score: 0";
            lblBestScore.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // frmStart
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(884, 611);
            Controls.Add(lblBestScore);
            Controls.Add(btnExit);
            Controls.Add(btnStart);
            Controls.Add(lblControls);
            Controls.Add(lblTitle);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "frmStart";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Space Shooter";
            Load += frmStart_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label lblControls;
        private Button btnStart;
        private Button btnExit;
        private Label lblBestScore;
    }
}