using System.Media;

namespace spaceshootergame.Services
{
    public class AssetService : IDisposable
    {
        private readonly Dictionary<string, Image> _imageCache = new();
        private readonly Dictionary<string, SoundPlayer> _soundCache = new();
        private readonly Image[] _playerDamageStages = new Image[4];

        public AssetService()
        {
            PreloadSounds();
            PreloadPlayerDamageSprites();
        }

        public Image GetImage(string folder, string fileName)
        {
            string key = Path.Combine(folder, fileName);
            if (_imageCache.TryGetValue(key, out Image? cached))
            {
                return cached;
            }

            string fullPath = Path.Combine(Application.StartupPath, "Assets", folder, fileName);
            Image img = Image.FromFile(fullPath);
            _imageCache[key] = img;
            return img;
        }

        public Image GetPlayerShipImage(int health)
        {
            if (health > 70) return _playerDamageStages[0];
            if (health > 40) return _playerDamageStages[1];
            if (health > 20) return _playerDamageStages[2];
            return _playerDamageStages[3];
        }

        public Image[] GetExplosionFrames() => new[]
        {
            GetImage("Lasers", "laserRed11.png"),
            GetImage("Lasers", "laserRed09.png"),
            GetImage("Lasers", "laserRed08.png"),
            GetImage("Lasers", "laserRed10.png"),
            GetImage("Effects", "star2.png")
        };

        public Image[] GetHitSparkFrames() => new[]
        {
            GetImage("Lasers", "laserBlue10.png"),
            GetImage("Lasers", "laserBlue08.png"),
            GetImage("Effects", "star1.png"),
            GetImage("Effects", "star3.png")
        };

        public void PlaySound(string soundKey)
        {
            if (_soundCache.TryGetValue(soundKey, out SoundPlayer? player))
            {
                player.Play();
            }
        }

        private void PreloadSounds()
        {
            string[] soundNames =
            {
                "player_fire",
                "enemy_fire",
                "hit",
                "explosion",
                "player_hit",
                "level_up",
                "game_over",
                "game_win"
            };

            foreach (string name in soundNames)
            {
                string path = Path.Combine(Application.StartupPath, "Assets", "Sounds", name + ".wav");
                if (File.Exists(path))
                {
                    SoundPlayer sp = new SoundPlayer(path);
                    sp.Load();
                    _soundCache[name] = sp;
                }
            }
        }

        private void PreloadPlayerDamageSprites()
        {
            Image baseShip = GetImage("playerShip", "playerShip1_blue.png");
            _playerDamageStages[0] = baseShip;

            string[] damageFiles =
            {
                "playerShip1_damage1.png",
                "playerShip1_damage2.png",
                "playerShip1_damage3.png"
            };

            for (int i = 0; i < damageFiles.Length; i++)
            {
                Image overlay = GetImage("Damage", damageFiles[i]);
                Bitmap composite = new Bitmap(baseShip.Width, baseShip.Height);
                using (Graphics g = Graphics.FromImage(composite))
                {
                    g.DrawImage(baseShip, 0, 0, baseShip.Width, baseShip.Height);
                    g.DrawImage(overlay, 0, 0, baseShip.Width, baseShip.Height);
                }
                _playerDamageStages[i + 1] = composite;
            }
        }

        public void Dispose()
        {
            foreach (SoundPlayer sp in _soundCache.Values)
            {
                sp.Dispose();
            }
            _soundCache.Clear();

            for (int i = 1; i < _playerDamageStages.Length; i++)
            {
                _playerDamageStages[i]?.Dispose();
            }

            foreach (Image img in _imageCache.Values)
            {
                img.Dispose();
            }
            _imageCache.Clear();
        }
    }
}
