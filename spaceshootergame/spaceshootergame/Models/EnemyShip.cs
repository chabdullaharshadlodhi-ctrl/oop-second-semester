namespace spaceshootergame.Models
{
    public class EnemyShip
    {
        public PictureBox Box { get; set; }
        public string Direction { get; set; } = "MovingRight";
        public int Speed { get; set; } = 6;
        public int Health { get; set; } = 1;
        public int MaxHealth { get; set; } = 1;
        public int FireInterval { get; set; } = 45;
        public int FireTimer { get; set; } = 0;
        public int ScoreValue { get; set; } = 20;
        public bool IsBoss { get; set; } = false;
        public Image LaserImage { get; set; }

        public EnemyShip(PictureBox box, Image laserImage)
        {
            Box = box;
            LaserImage = laserImage;
        }
    }
}
