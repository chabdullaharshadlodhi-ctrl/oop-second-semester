namespace spaceshootergame.Models
{
    public class LevelConfig
    {
        public int LevelNumber { get; }
        public string Title { get; }
        public int MeteorIntervalTicks { get; }
        public int MeteorSpeed { get; }
        public int EnemyBulletSpeed { get; }

        public LevelConfig(int levelNumber, string title, int meteorIntervalTicks, int meteorSpeed, int enemyBulletSpeed)
        {
            LevelNumber = levelNumber;
            Title = title;
            MeteorIntervalTicks = meteorIntervalTicks;
            MeteorSpeed = meteorSpeed;
            EnemyBulletSpeed = enemyBulletSpeed;
        }
    }
}
