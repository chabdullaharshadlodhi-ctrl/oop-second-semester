namespace spaceshootergame.Services
{
    public class ScoreService
    {
        private readonly string _highScoreFilePath;

        public int CurrentScore { get; private set; }
        public int HighScore { get; private set; }

        public ScoreService()
        {
            _highScoreFilePath = Path.Combine(Application.StartupPath, "highscore.txt");
            LoadHighScore();
        }

        public void AddScore(int points)
        {
            CurrentScore += points;
            if (CurrentScore > HighScore)
            {
                HighScore = CurrentScore;
                SaveHighScore();
            }
        }

        public void Reset()
        {
            CurrentScore = 0;
        }

        private void LoadHighScore()
        {
            try
            {
                if (File.Exists(_highScoreFilePath) &&
                    int.TryParse(File.ReadAllText(_highScoreFilePath).Trim(), out int saved))
                {
                    HighScore = saved;
                }
            }
            catch
            {
                HighScore = 0;
            }
        }

        private void SaveHighScore()
        {
            try
            {
                File.WriteAllText(_highScoreFilePath, HighScore.ToString());
            }
            catch
            {
                // Ignore non-fatal file write errors
            }
        }
    }
}
