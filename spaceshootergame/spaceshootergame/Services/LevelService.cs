using spaceshootergame.Models;

namespace spaceshootergame.Services
{
    public class LevelService
    {
        public const int MaxLevels = 3;

        public LevelConfig GetConfig(int level)
        {
            return level switch
            {
                1 => new LevelConfig(1, "Sector Alpha", meteorIntervalTicks: 42, meteorSpeed: 5, enemyBulletSpeed: 10),
                2 => new LevelConfig(2, "Asteroid Belt", meteorIntervalTicks: 26, meteorSpeed: 7, enemyBulletSpeed: 13),
                _ => new LevelConfig(3, "Mothership Boss", meteorIntervalTicks: 20, meteorSpeed: 8, enemyBulletSpeed: 15)
            };
        }

        public List<EnemyShip> SpawnWave(int level, Control container, AssetService assets, Random rand)
        {
            List<EnemyShip> wave = new();
            Image laser1 = assets.GetImage("Lasers", "enemyLaser01.png");
            Image laser2 = assets.GetImage("Lasers", "enemyLaser02.png");

            if (level == 1)
            {
                wave.Add(CreateEnemy(assets.GetImage("Enemies", "enemyBlack1.png"), laser1, 65, 6, 1, 45, 20, "MovingRight", false, container, rand));
                wave.Add(CreateEnemy(assets.GetImage("Enemies", "enemyBlue1.png"), laser2, 135, 7, 1, 58, 20, "MovingLeft", false, container, rand));
            }
            else if (level == 2)
            {
                wave.Add(CreateEnemy(assets.GetImage("Enemies", "enemyGreen2.png"), laser1, 55, 7, 2, 42, 30, "MovingRight", false, container, rand));
                wave.Add(CreateEnemy(assets.GetImage("Enemies", "enemyRed2.png"), laser2, 115, 8, 2, 38, 30, "MovingLeft", false, container, rand));
                wave.Add(CreateEnemy(assets.GetImage("Enemies", "enemyBlack3.png"), laser1, 175, 9, 2, 48, 30, "MovingRight", false, container, rand));
                wave.Add(CreateEnemy(assets.GetImage("Enemies", "enemyBlue3.png"), laser2, 230, 8, 2, 52, 30, "MovingLeft", false, container, rand));
            }
            else
            {
                Image bossLaser = assets.GetImage("Lasers", "laserRed01.png");
                wave.Add(CreateEnemy(assets.GetImage("Controller", "ufoRed.png"), bossLaser, 55, 10, 12, 24, 100, "MovingRight", true, container, rand));
                wave.Add(CreateEnemy(assets.GetImage("Enemies", "enemyRed4.png"), laser2, 165, 9, 2, 36, 35, "MovingLeft", false, container, rand));
                wave.Add(CreateEnemy(assets.GetImage("Enemies", "enemyGreen4.png"), laser1, 225, 9, 2, 40, 35, "MovingRight", false, container, rand));
            }

            return wave;
        }

        private EnemyShip CreateEnemy(
            Image shipImg,
            Image laserImg,
            int topY,
            int speed,
            int health,
            int fireInterval,
            int scoreValue,
            string startDir,
            bool isBoss,
            Control container,
            Random rand)
        {
            int maxLeft = Math.Max(30, container.ClientSize.Width - shipImg.Width - 20);
            PictureBox pbEnemy = new PictureBox
            {
                Image = shipImg,
                Size = new Size(shipImg.Width, shipImg.Height),
                SizeMode = PictureBoxSizeMode.StretchImage,
                BackColor = Color.Transparent,
                Left = rand.Next(20, maxLeft),
                Top = topY
            };
            container.Controls.Add(pbEnemy);

            return new EnemyShip(pbEnemy, laserImg)
            {
                Speed = speed,
                Health = health,
                MaxHealth = health,
                FireInterval = fireInterval,
                FireTimer = rand.Next(0, fireInterval / 2),
                ScoreValue = scoreValue,
                Direction = startDir,
                IsBoss = isBoss
            };
        }
    }
}
