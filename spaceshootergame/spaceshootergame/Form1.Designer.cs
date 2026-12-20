namespace spaceshootergame
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            timeGameLoop = new System.Windows.Forms.Timer(components);
            lblScore = new Label();
            lblLevel = new Label();
            lblBanner = new Label();
            SuspendLayout();
            // 
            // timeGameLoop
            // 
            timeGameLoop.Enabled = false;
            timeGameLoop.Interval = 30;
            timeGameLoop.Tick += timeGameLoop_Tick;
            // 
            // lblScore
            // 
            lblScore.AutoSize = true;
            lblScore.BackColor = Color.Transparent;
            lblScore.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblScore.ForeColor = Color.White;
            lblScore.Location = new Point(15, 15);
            lblScore.Name = "lblScore";
            lblScore.Size = new Size(71, 21);
            lblScore.TabIndex = 0;
            lblScore.Text = "Score: 0";
            // 
            // lblLevel
            // 
            lblLevel.AutoSize = true;
            lblLevel.BackColor = Color.Transparent;
            lblLevel.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblLevel.ForeColor = Color.Gold;
            lblLevel.Location = new Point(15, 42);
            lblLevel.Name = "lblLevel";
            lblLevel.Size = new Size(69, 21);
            lblLevel.TabIndex = 1;
            lblLevel.Text = "Level: 1";
            // 
            // lblBanner
            // 
            lblBanner.BackColor = Color.FromArgb(170, 10, 20, 45);
            lblBanner.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblBanner.ForeColor = Color.Gold;
            lblBanner.Location = new Point(220, 260);
            lblBanner.Name = "lblBanner";
            lblBanner.Size = new Size(444, 48);
            lblBanner.TabIndex = 2;
            lblBanner.Text = "LEVEL 1 - SECTOR ALPHA";
            lblBanner.TextAlign = ContentAlignment.MiddleCenter;
            lblBanner.Visible = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(884, 611);
            Controls.Add(lblBanner);
            Controls.Add(lblLevel);
            Controls.Add(lblScore);
            DoubleBuffered = true;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Space Shooter";
            FormClosing += Form1_FormClosing;
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Timer timeGameLoop;
        private Label lblScore;
        private Label lblLevel;
        private Label lblBanner;
    }
}
