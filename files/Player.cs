using SplashKitSDK;

namespace RobotDodge
{
    public class Player
    {
        private Bitmap _PlayerBitmap;
        private Bitmap _PlayerLivesRemaining;
        private Bitmap _PlayerLivesLost;

        private const int _MaxLives = 5;
        private int _PlayerLives = _MaxLives;

        private SplashKitSDK.Timer _GameTimer;
        private int _Score;

        public double X { get; private set; }
        public double Y { get; private set; }
        public bool Quit { get; private set; } = false;

        public int Width
        {
            get
            {
                return _PlayerBitmap.Width;
            }
        }
        public int Height
        {
            get
            {
                return _PlayerBitmap.Height;
            }
        }

        public int Lives
        {
            get
            {
                return _PlayerLives;
            }
        }

        public SplashKitSDK.Timer Timer
        {
            get
            {
                return _GameTimer;
            }
        }

        public Player(Window gameWindow)
        {
            _PlayerBitmap = new Bitmap("player", "Player.png");
            _PlayerLivesRemaining = new Bitmap("heartfilled", "HeartFilled.png");
            _PlayerLivesLost = new Bitmap("heartempty", "HeartEmpty.png");
            _GameTimer = new SplashKitSDK.Timer("Game Timer");

            _GameTimer.Start();

            X = (gameWindow.Width - Width) / 2;
            Y = (gameWindow.Height - Height) / 2;

        }

        public void Draw()
        {
            _PlayerBitmap.Draw(X, Y);
        }

        public void DrawHearts()
        {
            int startX = 10;
            int startY = 10;
            int heartSize = 32;
            int gap = 4;

            for (int i = 0; i < _MaxLives; i++)
            {
                int x = startX + i * (heartSize + gap);

                if (i < _PlayerLives)
                {
                    _PlayerLivesRemaining.Draw(x, startY);
                }
                else
                {
                    _PlayerLivesLost.Draw(x, startY);
                }
            }
        }

        public void ModifyLives()
        {
            _PlayerLives = _PlayerLives - 1;
            if (_PlayerLives <= 0)
            {
                Quit = true;
            }
        }

        public Bullet Shoot(double targetX, double targetY)                                                                                                                                                                 
        {
            const int SPEED = 4;                                                                                                                                                                                            
            Point2D fromPt = new Point2D() { X = X, Y = Y };
            Point2D toPt = new Point2D() { X = targetX, Y = targetY };                                                                                                                                                    
            Vector2D dir = SplashKit.UnitVector(SplashKit.VectorPointToPoint(fromPt, toPt));
            Vector2D velocity = SplashKit.VectorMultiply(dir, SPEED);                                                                                                                                                       
            return new Bullet(X, Y, velocity);
        } 

        public void UpdateScore()
        {
            _Score = (int)(_GameTimer.Ticks / 1000);
        }

        public void DisplayScore()
        {
            SplashKit.DrawText($"Score: {_Score}", Color.Black, 10, 50); 
        }

        public void HandleInput()
        {
            if (SplashKit.KeyDown(KeyCode.UpKey))
            {
                Y -= 5;
            }
            if (SplashKit.KeyDown(KeyCode.DownKey))
            {
                Y += 5;
            }
            if (SplashKit.KeyDown(KeyCode.LeftKey))
            {
                X -= 5;
            }
            if (SplashKit.KeyDown(KeyCode.RightKey))
            {
                X += 5;
            }
            if (SplashKit.KeyDown(KeyCode.EscapeKey))
            {
                Quit = true;
            }
        }

        public void StayOnWindow(Window limit)
        {
            const int GAP = 10;

            if (X < GAP)
            {
                X = GAP;
            }
            if (X > limit.Width - _PlayerBitmap.Width - GAP)
            {
                X = limit.Width - _PlayerBitmap.Width - GAP;
            }
            if (Y < GAP)
            {
                Y = GAP;
            }
            if (Y > limit.Height - _PlayerBitmap.Height - GAP)
            {
                Y = limit.Height - _PlayerBitmap.Height - GAP;
            }
        }

        public bool CollidedWith(Robot other)
        {
            return _PlayerBitmap.CircleCollision(X, Y, other.CollisionCircle);
        }
    }
}
