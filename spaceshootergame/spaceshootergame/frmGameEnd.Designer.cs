namespace spaceshootergame
{
    partial class frmGameEnd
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
            lblSummary = new Label();
            cmdExit = new Button();
            cmdRestart = new Button();
            SuspendLayout();
            //
            // lblSummary
            //
            lblSummary.BackColor = Color.FromArgb(190, 10, 15, 30);
            lblSummary.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSummary.ForeColor = Color.Gold;
            lblSummary.Location = new Point(100, 285);
            lblSummary.Name = "lblSummary";
            lblSummary.Size = new Size(400, 34);
            lblSummary.TabIndex = 0;
            lblSummary.Text = "Final Score: 0    |    Best Score: 0";
            lblSummary.TextAlign = ContentAlignment.MiddleCenter;
            //
            // cmdExit
            //
            cmdExit.BackColor = Color.Crimson;
            cmdExit.FlatStyle = FlatStyle.Flat;
            cmdExit.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            cmdExit.ForeColor = Color.White;
            cmdExit.Location = new Point(100, 334);
            cmdExit.Name = "cmdExit";
            cmdExit.Size = new Size(160, 44);
            cmdExit.TabIndex = 1;
            cmdExit.Text = "Exit";
            cmdExit.UseVisualStyleBackColor = false;
            cmdExit.Click += cmdExit_Click;
            //
            // cmdRestart
            //
            cmdRestart.BackColor = Color.DodgerBlue;
            cmdRestart.FlatStyle = FlatStyle.Flat;
            cmdRestart.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            cmdRestart.ForeColor = Color.White;
            cmdRestart.Location = new Point(340, 334);
            cmdRestart.Name = "cmdRestart";
            cmdRestart.Size = new Size(160, 44);
            cmdRestart.TabIndex = 2;
            cmdRestart.Text = "Restart";
            cmdRestart.UseVisualStyleBackColor = false;
            cmdRestart.Click += cmdRestart_Click;
            //
            // frmGameEnd
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(600, 400);
            Controls.Add(cmdRestart);
            Controls.Add(cmdExit);
            Controls.Add(lblSummary);
            DoubleBuffered = true;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "frmGameEnd";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Game Over";
            ResumeLayout(false);
        }

        #endregion

        private Label lblSummary;
        private Button cmdExit;
        private Button cmdRestart;
    }
}
