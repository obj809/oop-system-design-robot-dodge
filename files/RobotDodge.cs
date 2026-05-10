using SplashKitSDK;

namespace RobotDodge
{
    public class RobotDodge
    {
        private Player _Player;
        private Window _GameWindow;
        private List<Robot> _Robots;
        private List<Bullet> _Bullets;

        public bool Quit
        {
            get
            {
                return _Player.Quit;
            }
        }

        public RobotDodge(Window gameWindow)
        {
            _GameWindow = gameWindow;
            _Player = new Player(_GameWindow);
            _Robots = new List<Robot>();
            _Bullets = new List<Bullet>();
        }

        public void HandleInput()
        {
            _Player.HandleInput();
            _Player.StayOnWindow(_GameWindow);

            if (SplashKit.MouseClicked(MouseButton.LeftButton))
            {
                _Bullets.Add(_Player.Shoot(SplashKit.MouseX(), SplashKit.MouseY()));
            }
        }

        public void Draw()
        {
            _GameWindow.Clear(Color.White);
            foreach (Robot robot in _Robots)
            {
                robot.Draw();
            }
            foreach (Bullet bullet in _Bullets)
            {
                bullet.Draw();
            }
            _Player.Draw();
            _Player.DrawHearts();
            _Player.DisplayScore();
            _GameWindow.Refresh(60);
        }

        public void Update()
        {
            foreach (Robot robot in _Robots)
            {
                robot.Update();
            }

            foreach (Bullet bullet in _Bullets)
            {                                                                                                                                                                                                               
                bullet.Update();
            }

            _Player.UpdateScore();
            CheckCollisions();
            RemoveOffScreenEntities();
            if (SplashKit.Rnd() < 0.02)
            {
                _Robots.Add(RandomRobot(_Player));
            }
        }

        private void CheckCollisions()
        {
            List<Robot> robotsToRemove = new List<Robot>();
            List<Bullet> bulletsToRemove = new List<Bullet>();

            foreach (Robot robot in _Robots)
            {
                if (_Player.CollidedWith(robot))
                {
                    _Player.ModifyLives();
                    robotsToRemove.Add(robot);
                }
            }

            foreach (Bullet bullet in _Bullets)
            {
                foreach (Robot robot in _Robots)
                {
                    if (SplashKit.CirclesIntersect(bullet.CollisionCircle, robot.CollisionCircle))
                    {
                        bulletsToRemove.Add(bullet);
                        robotsToRemove.Add(robot);
                        break;
                    }
                }
            }

            foreach (Robot robot in robotsToRemove)
            {
                _Robots.Remove(robot);
            }
            foreach (Bullet bullet in bulletsToRemove)
            {
                _Bullets.Remove(bullet);
            }
        }

        private void RemoveOffScreenEntities()                                                                                                                                                                                         
        {                                                                                                                                                                                                                              
            List<Robot> robotsToRemove = new List<Robot>();
            foreach (Robot robot in _Robots)                                                                                                                                                                                           
            {                                                                                                                                                                                                                          
                if (robot.IsOffScreen(_GameWindow))
                {                                                                                                                                                                                                                      
                    robotsToRemove.Add(robot);
                }
            }
            foreach (Robot robot in robotsToRemove)
            {                                                                                                                                                                                                                          
                _Robots.Remove(robot);
            }                                                                                                                                                                                                                          
                        
            List<Bullet> bulletsToRemove = new List<Bullet>();
            foreach (Bullet bullet in _Bullets)
            {                                                                                                                                                                                                                          
                if (bullet.IsOffScreen(_GameWindow))
                {                                                                                                                                                                                                                      
                    bulletsToRemove.Add(bullet);
                }
            }                                                                                                                                                                                                                          
            foreach (Bullet bullet in bulletsToRemove)
            {                                                                                                                                                                                                                          
                _Bullets.Remove(bullet);
            }
        }

        public Robot RandomRobot(Player _Player)                                                                                                                                                                       
        {
            double roll = SplashKit.Rnd();                                                                                                                                                                             
                                                                                                                                                                                                                        
            if (roll < 1.0 / 3.0)
            {                                                                                                                                                                                                          
                return new Boxy(_GameWindow, _Player);
            }
            else if (roll < 2.0 / 3.0)
            {                                                                                                                                                                                                          
                return new Roundy(_GameWindow, _Player);
            }                                                                                                                                                                                                          
            else        
            {
                return new Starry(_GameWindow, _Player);
            }
        }   
    }
}