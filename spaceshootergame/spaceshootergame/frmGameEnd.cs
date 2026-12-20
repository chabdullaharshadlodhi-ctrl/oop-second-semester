namespace spaceshootergame
{
    public partial class frmGameEnd : Form
    {
        public frmGameEnd()
        {
            InitializeComponent();
        }

        public frmGameEnd(Image backgroundScreen, int finalScore, int highScore, bool isWin) : this()
        {
            this.BackgroundImage = backgroundScreen;
            this.Text = isWin ? "Victory - Space Shooter" : "Game Over - Space Shooter";
            lblSummary.Text = $"Final Score: {finalScore}    |    Best Score: {highScore}";
        }

        private void cmdExit_Click(object? sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Yes;
        }

        private void cmdRestart_Click(object? sender, EventArgs e)
        {
            this.DialogResult = DialogResult.No;
        }
    }
}
