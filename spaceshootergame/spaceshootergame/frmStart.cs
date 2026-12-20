using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

using spaceshootergame.Services;

namespace spaceshootergame
{
    public partial class frmStart : Form
    {
        public frmStart()
        {
            InitializeComponent();
        }

        private void frmStart_Load(object sender, EventArgs e)
        {
            string bgPath = Path.Combine(Application.StartupPath, "Assets", "Background", "background-with-stars.jpg");
            if (File.Exists(bgPath))
            {
                this.BackgroundImage = Image.FromFile(bgPath);
            }
            ScoreService scores = new ScoreService();
            lblBestScore.Text = $"Best Score: {scores.HighScore}";
        }

        private void btnStart_Click(object? sender, EventArgs e)
        {
            this.Hide();
            Form1 game = new Form1();
            game.ShowDialog();
            this.Close();
        }

        private void btnExit_Click(object? sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
