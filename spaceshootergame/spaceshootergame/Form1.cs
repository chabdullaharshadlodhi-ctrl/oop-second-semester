using EZInput;
using spaceshootergame.Models;
using spaceshootergame.Services;
using Point = System.Drawing.Point;

namespace spaceshootergame
{
    public partial class Form1 : Form
    {
        private AssetService? _assets;
        private readonly ScoreService _scores = new();
        private readonly LevelService _levels = new();
        private readonly Random _rand = new();

        private PictureBox? _pbPlayerShip;
        private ProgressBar? _pbPlayerHealth;
        private Label? _lblBoss;
        private ProgressBar? _pbBossHealth;

        private readonly List<PictureBox> _playerFires = new();
        private readonly List<PictureBox> _enemyFires = new();
        private readonly List<PictureBox> _meteorsList = new();
        private readonly List<EnemyShip> _enemies = new();
        private readonly List<HitAnimation> _animations = new();

        private LevelConfig _levelConfig = null!;
        private int _currentLevel = 1;
        private int _playerSpeed = 12;
        private int _playerBulletSpeed = 18;
        private int _fireCooldown = 0;
        private int _lastMeteorGenerationTime = 0;
        private int _bannerTicksRemaining = 0;

        private bool _isEnding = false;
        private bool _pendingIsWin = false;
        private int _pendingEndDelay = 0;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object? sender, EventArgs e)
        {
            _assets = new AssetService();
            this.BackgroundImage = _assets.GetImage("Background", "Background-2-Stars.png");
            Restart();
        }

        private void Form1_FormClosing(object? sender, FormClosingEventArgs e)
        {
            timeGameLoop.Enabled = false;
            _assets?.Dispose();
            _assets = null;
        }

        private void Restart()
        {
            timeGameLoop.Enabled = false;
            _isEnding = false;
            _pendingEndDelay = 0;
            _fireCooldown = 0;
            _lastMeteorGenerationTime = 0;

            ClearPlayfield();
            _scores.Reset();
            createPlayer();

            _currentLevel = 1;
            LoadLevel(_currentLevel);
            UpdateHud();

            timeGameLoop.Enabled = true;
        }

        private void ClearPlayfield()
        {
            RemoveControlList(_playerFires);
            RemoveControlList(_enemyFires);
            RemoveControlList(_meteorsList);

            foreach (EnemyShip enemy in _enemies)
            {
                this.Controls.Remove(enemy.Box);
                enemy.Box.Dispose();
            }
            _enemies.Clear();

            foreach (HitAnimation anim in _animations)
            {
                this.Controls.Remove(anim.Box);
                anim.Box.Dispose();
            }
            _animations.Clear();

            RemoveSingleControl(ref _pbPlayerShip);
            RemoveSingleControl(ref _pbPlayerHealth);
            RemoveSingleControl(ref _pbBossHealth);
            RemoveSingleControl(ref _lblBoss);
        }

        private void RemoveControlList(List<PictureBox> list)
        {
            foreach (PictureBox pb in list)
            {
                this.Controls.Remove(pb);
                pb.Dispose();
            }
            list.Clear();
        }

        private void RemoveSingleControl<T>(ref T? control) where T : Control
        {
            if (control != null)
            {
                this.Controls.Remove(control);
                control.Dispose();
                control = null;
            }
        }

        private void createPlayer()
        {
            if (_assets == null) return;

            Image imgPlayer = _assets.GetPlayerShipImage(100);

            _pbPlayerShip = new PictureBox
            {
                Image = imgPlayer,
                Size = new Size(imgPlayer.Width, imgPlayer.Height),
                SizeMode = PictureBoxSizeMode.StretchImage,
                BackColor = Color.Transparent,
                Left = (this.ClientSize.Width - imgPlayer.Width) / 2,
                Top = this.ClientSize.Height - imgPlayer.Height - 35
            };

            _pbPlayerHealth = new ProgressBar
            {
                Minimum = 0,
                Maximum = 100,
                Value = 100,
                Step = 10,
                Size = new Size(_pbPlayerShip.Width, 10),
                Left = _pbPlayerShip.Left,
                Top = _pbPlayerShip.Bottom + 4
            };

            this.Controls.Add(_pbPlayerShip);
            this.Controls.Add(_pbPlayerHealth);
        }

        private void LoadLevel(int level)
        {
            if (_assets == null) return;

            RemoveControlList(_playerFires);
            RemoveControlList(_enemyFires);
            RemoveControlList(_meteorsList);
            RemoveSingleControl(ref _pbBossHealth);
            RemoveSingleControl(ref _lblBoss);

            _lastMeteorGenerationTime = 0;
            _levelConfig = _levels.GetConfig(level);

            List<EnemyShip> wave = _levels.SpawnWave(level, this, _assets, _rand);
            _enemies.AddRange(wave);

            EnemyShip? boss = _enemies.FirstOrDefault(x => x.IsBoss);
            if (boss != null)
            {
                CreateBossHud(boss.MaxHealth);
            }

            ShowBanner($"LEVEL {level} - {_levelConfig.Title.ToUpperInvariant()}");
            UpdateHud();
        }

        private void CreateBossHud(int maxHealth)
        {
            _lblBoss = new Label
            {
                AutoSize = true,
                BackColor = Color.Transparent,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.OrangeRed,
                Text = "BOSS HP",
                Location = new Point(this.ClientSize.Width - 215, 14)
            };

            _pbBossHealth = new ProgressBar
            {
                Minimum = 0,
                Maximum = maxHealth,
                Value = maxHealth,
                Size = new Size(195, 14),
                Location = new Point(this.ClientSize.Width - 215, 36)
            };

            this.Controls.Add(_lblBoss);
            this.Controls.Add(_pbBossHealth);
            _lblBoss.BringToFront();
            _pbBossHealth.BringToFront();
        }

        private void ShowBanner(string text)
        {
            lblBanner.Text = text;
            lblBanner.Visible = true;
            lblBanner.BringToFront();
            _bannerTicksRemaining = 45;
        }

        private void UpdateHud()
        {
            lblScore.Text = $"Score: {_scores.CurrentScore}   |   Best: {_scores.HighScore}";
            lblLevel.Text = $"Level: {_currentLevel}/{LevelService.MaxLevels} - {_levelConfig.Title}";
        }

        private PictureBox createFire(Image fireImage, PictureBox source, bool fromBottom = false)
        {
            return new PictureBox
            {
                Image = fireImage,
                Size = new Size(fireImage.Width, fireImage.Height),
                BackColor = Color.Transparent,
                Left = source.Left + (source.Width - fireImage.Width) / 2,
                Top = fromBottom ? source.Bottom - 8 : source.Top
            };
        }

        private void moveEnemy(EnemyShip enemy)
        {
            if (enemy.Direction == "MovingRight")
            {
                enemy.Box.Left += enemy.Speed;
            }
            else
            {
                enemy.Box.Left -= enemy.Speed;
            }

            if (enemy.Box.Right >= this.ClientSize.Width - 10)
            {
                enemy.Direction = "MovingLeft";
            }
            else if (enemy.Box.Left <= 10)
            {
                enemy.Direction = "MovingRight";
            }
        }

        private PictureBox createMeteor(Image img)
        {
            int maxLeft = Math.Max(25, this.ClientSize.Width - img.Width - 15);
            PictureBox pbMeteor = new PictureBox
            {
                Image = img,
                Size = new Size(img.Width, img.Height),
                BackColor = Color.Transparent,
                Left = _rand.Next(15, maxLeft),
                Top = -img.Height
            };
            this.Controls.Add(pbMeteor);
            return pbMeteor;
        }

        private void SpawnAnimation(Point center, Image[] frames, int ticksPerFrame = 2)
        {
            if (frames.Length == 0) return;

            int size = 56;
            PictureBox pbAnim = new PictureBox
            {
                Size = new Size(size, size),
                SizeMode = PictureBoxSizeMode.StretchImage,
                BackColor = Color.Transparent,
                Left = center.X - size / 2,
                Top = center.Y - size / 2
            };
            this.Controls.Add(pbAnim);
            pbAnim.BringToFront();

            _animations.Add(new HitAnimation(pbAnim, frames, ticksPerFrame));
        }

        private static Point GetCenter(Control c) => new(c.Left + c.Width / 2, c.Top + c.Height / 2);

        private void timeGameLoop_Tick(object? sender, EventArgs e)
        {
            if (_assets == null) return;

            UpdateBanner();
            UpdateAnimations();

            if (_isEnding)
            {
                _pendingEndDelay--;
                if (_pendingEndDelay <= 0)
                {
                    ShowGameEnd(_pendingIsWin);
                }
                return;
            }

            if (_pbPlayerShip == null || _pbPlayerHealth == null) return;

            HandlePlayerInput();
            UpdatePlayerBullets();
            UpdateEnemiesAndEnemyFire();
            UpdateEnemyBullets();
            UpdateMeteors();
            HandleCollisions();
        }

        private void UpdateBanner()
        {
            if (_bannerTicksRemaining > 0)
            {
                _bannerTicksRemaining--;
                if (_bannerTicksRemaining == 0)
                {
                    lblBanner.Visible = false;
                }
            }
        }

        private void UpdateAnimations()
        {
            for (int i = _animations.Count - 1; i >= 0; i--)
            {
                if (_animations[i].Advance())
                {
                    this.Controls.Remove(_animations[i].Box);
                    _animations[i].Box.Dispose();
                    _animations.RemoveAt(i);
                }
            }
        }

        private void HandlePlayerInput()
        {
            if (_pbPlayerShip == null || _pbPlayerHealth == null || _assets == null) return;

            if (Keyboard.IsKeyPressed(Key.LeftArrow) && _pbPlayerShip.Left > 10)
            {
                _pbPlayerShip.Left -= _playerSpeed;
            }
            if (Keyboard.IsKeyPressed(Key.RightArrow) && _pbPlayerShip.Right < this.ClientSize.Width - 10)
            {
                _pbPlayerShip.Left += _playerSpeed;
            }
            _pbPlayerHealth.Left = _pbPlayerShip.Left;

            if (_fireCooldown > 0) _fireCooldown--;

            if (Keyboard.IsKeyPressed(Key.Space) && _fireCooldown == 0)
            {
                Image laserImg = _assets.GetImage("Lasers", "laserBlue01.png");
                PictureBox pbFire = createFire(laserImg, _pbPlayerShip);
                _playerFires.Add(pbFire);
                this.Controls.Add(pbFire);
                _assets.PlaySound("player_fire");
                _fireCooldown = 7;
            }
        }

        private void UpdatePlayerBullets()
        {
            for (int i = _playerFires.Count - 1; i >= 0; i--)
            {
                PictureBox bullet = _playerFires[i];
                bullet.Top -= _playerBulletSpeed;

                if (bullet.Bottom < 0)
                {
                    _playerFires.RemoveAt(i);
                    this.Controls.Remove(bullet);
                    bullet.Dispose();
                }
            }
        }

        private void UpdateEnemiesAndEnemyFire()
        {
            if (_assets == null) return;

            foreach (EnemyShip enemy in _enemies)
            {
                moveEnemy(enemy);
                enemy.FireTimer++;

                if (enemy.FireTimer >= enemy.FireInterval)
                {
                    PictureBox eFire = createFire(enemy.LaserImage, enemy.Box, fromBottom: true);
                    _enemyFires.Add(eFire);
                    this.Controls.Add(eFire);
                    _assets.PlaySound("enemy_fire");
                    enemy.FireTimer = 0;
                }
            }
        }

        private void UpdateEnemyBullets()
        {
            for (int i = _enemyFires.Count - 1; i >= 0; i--)
            {
                PictureBox eBullet = _enemyFires[i];
                eBullet.Top += _levelConfig.EnemyBulletSpeed;

                if (eBullet.Top > this.ClientSize.Height)
                {
                    _enemyFires.RemoveAt(i);
                    this.Controls.Remove(eBullet);
                    eBullet.Dispose();
                }
            }
        }

        private void UpdateMeteors()
        {
            if (_assets == null) return;

            _lastMeteorGenerationTime++;
            if (_lastMeteorGenerationTime >= _levelConfig.MeteorIntervalTicks)
            {
                string meteorFile = (_rand.Next(2) == 0) ? "meteorBrown_med1.png" : "meteorGrey_med1.png";
                _meteorsList.Add(createMeteor(_assets.GetImage("Meteors", meteorFile)));
                _lastMeteorGenerationTime = 0;
            }

            for (int i = _meteorsList.Count - 1; i >= 0; i--)
            {
                PictureBox meteor = _meteorsList[i];
                meteor.Top += _levelConfig.MeteorSpeed;

                if (meteor.Top > this.ClientSize.Height)
                {
                    _meteorsList.RemoveAt(i);
                    this.Controls.Remove(meteor);
                    meteor.Dispose();
                }
            }
        }

        private void HandleCollisions()
        {
            if (_pbPlayerShip == null || _assets == null) return;

            // 1. Player bullets vs Meteors & Enemies
            for (int b = _playerFires.Count - 1; b >= 0; b--)
            {
                PictureBox bullet = _playerFires[b];
                bool bulletRemoved = false;

                for (int m = _meteorsList.Count - 1; m >= 0; m--)
                {
                    PictureBox meteor = _meteorsList[m];
                    if (bullet.Bounds.IntersectsWith(meteor.Bounds))
                    {
                        _scores.AddScore(5);
                        UpdateHud();
                        SpawnAnimation(GetCenter(meteor), _assets.GetExplosionFrames(), 2);
                        _assets.PlaySound("hit");

                        _meteorsList.RemoveAt(m);
                        this.Controls.Remove(meteor);
                        meteor.Dispose();

                        bulletRemoved = true;
                        break;
                    }
                }

                if (!bulletRemoved)
                {
                    for (int eIdx = _enemies.Count - 1; eIdx >= 0; eIdx--)
                    {
                        EnemyShip enemy = _enemies[eIdx];
                        if (bullet.Bounds.IntersectsWith(enemy.Box.Bounds))
                        {
                            enemy.Health--;
                            bulletRemoved = true;

                            if (enemy.IsBoss && _pbBossHealth != null)
                            {
                                _pbBossHealth.Value = Math.Max(0, enemy.Health);
                            }

                            if (enemy.Health <= 0)
                            {
                                _scores.AddScore(enemy.ScoreValue);
                                UpdateHud();
                                SpawnAnimation(GetCenter(enemy.Box), _assets.GetExplosionFrames(), 3);
                                _assets.PlaySound("explosion");

                                if (enemy.IsBoss)
                                {
                                    RemoveSingleControl(ref _pbBossHealth);
                                    RemoveSingleControl(ref _lblBoss);
                                }

                                _enemies.RemoveAt(eIdx);
                                this.Controls.Remove(enemy.Box);
                                enemy.Box.Dispose();
                            }
                            else
                            {
                                SpawnAnimation(GetCenter(bullet), _assets.GetHitSparkFrames(), 2);
                                _assets.PlaySound("hit");
                            }
                            break;
                        }
                    }
                }

                if (bulletRemoved)
                {
                    _playerFires.RemoveAt(b);
                    this.Controls.Remove(bullet);
                    bullet.Dispose();
                }
            }

            // Check wave cleared -> advance level or win game
            if (_enemies.Count == 0 && !_isEnding)
            {
                if (_currentLevel < LevelService.MaxLevels)
                {
                    _currentLevel++;
                    _assets.PlaySound("level_up");
                    LoadLevel(_currentLevel);
                }
                else
                {
                    _assets.PlaySound("game_win");
                    _isEnding = true;
                    _pendingIsWin = true;
                    _pendingEndDelay = 20;
                }
                return;
            }

            // 2. Enemy bullets vs Player
            for (int i = _enemyFires.Count - 1; i >= 0; i--)
            {
                PictureBox eBullet = _enemyFires[i];
                if (eBullet.Bounds.IntersectsWith(_pbPlayerShip.Bounds))
                {
                    Point hitPos = GetCenter(eBullet);
                    _enemyFires.RemoveAt(i);
                    this.Controls.Remove(eBullet);
                    eBullet.Dispose();

                    DamagePlayer(10, hitPos);
                    if (_isEnding) return;
                }
            }

            // 3. Meteors vs Player
            for (int i = _meteorsList.Count - 1; i >= 0; i--)
            {
                PictureBox meteor = _meteorsList[i];
                if (meteor.Bounds.IntersectsWith(_pbPlayerShip.Bounds))
                {
                    Point hitPos = GetCenter(meteor);
                    _meteorsList.RemoveAt(i);
                    this.Controls.Remove(meteor);
                    meteor.Dispose();

                    DamagePlayer(15, hitPos);
                    if (_isEnding) return;
                }
            }
        }

        private void DamagePlayer(int amount, Point hitPosition)
        {
            if (_pbPlayerHealth == null || _pbPlayerShip == null || _assets == null || _isEnding) return;

            _pbPlayerHealth.Value = Math.Max(0, _pbPlayerHealth.Value - amount);
            _pbPlayerShip.Image = _assets.GetPlayerShipImage(_pbPlayerHealth.Value);

            if (_pbPlayerHealth.Value <= 0)
            {
                SpawnAnimation(GetCenter(_pbPlayerShip), _assets.GetExplosionFrames(), 3);
                _pbPlayerShip.Visible = false;
                _pbPlayerHealth.Visible = false;
                _assets.PlaySound("game_over");

                _isEnding = true;
                _pendingIsWin = false;
                _pendingEndDelay = 20;
            }
            else
            {
                SpawnAnimation(hitPosition, _assets.GetHitSparkFrames(), 2);
                _assets.PlaySound("player_hit");
            }
        }

        private void ShowGameEnd(bool isWin)
        {
            if (_assets == null) return;

            timeGameLoop.Enabled = false;
            Image endBg = _assets.GetImage("Background", isWin ? "GameWin.jpg" : "GameOver.PNG");

            using frmGameEnd gameOver = new frmGameEnd(endBg, _scores.CurrentScore, _scores.HighScore, isWin);
            DialogResult result = gameOver.ShowDialog(this);

            if (result == DialogResult.Yes)
            {
                this.Close();
            }
            else
            {
                Restart();
            }
        }
    }
}
