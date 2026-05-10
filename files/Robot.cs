using SplashKitSDK;

namespace RobotDodge
{
    public abstract class Robot
    {
        protected double X { get; set; }
        protected double Y { get; set; }
        protected Vector2D Velocity { get; set; }
        protected Color MainColor { get; set; }

        public int Width
        {
            get { return 50; }
        }
        public int Height
        {
            get { return 50; }
        }

        public Circle CollisionCircle
        {
            get
            {
                double centreX = X + (Width / 2);
                double centreY = Y + (Height / 2);
                return SplashKit.CircleAt(centreX, centreY, 20);
            }
        }

        public Robot(Window gameWindow, Player player)
        {
            MainColor = SplashKit.RandomColor();
            if (SplashKit.Rnd() < 0.5)
            {
                X = SplashKit.Rnd(gameWindow.Width);
                if (SplashKit.Rnd() < 0.5)
                {
                    Y = -Height;
                }
                else
                {
                    Y = gameWindow.Height;
                }
            }
            else
            {
                Y = SplashKit.Rnd(gameWindow.Height);
                if (SplashKit.Rnd() < 0.5)
                {
                    X = -Width;
                }
                else
                {
                    X = gameWindow.Width;
                }
            }

            const int SPEED = 4;

            Point2D fromPt = new Point2D()
            {
                X = X,
                Y = Y
            };

            Point2D toPt = new Point2D()
            {
                X = player.X,
                Y = player.Y
            };
            Vector2D dir;
            dir = SplashKit.UnitVector(SplashKit.VectorPointToPoint(fromPt, toPt));
            Velocity = SplashKit.VectorMultiply(dir, SPEED);
        }

        public void Update()
        {
            X += Velocity.X;
            Y += Velocity.Y;
        }

        public bool IsOffScreen(Window screen)
        {
            return X < -Width || X > screen.Width || Y < -Height || Y > screen.Height;
        }

        public abstract void Draw();
    }
}
