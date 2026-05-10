  using SplashKitSDK;                                                                                                                                                                                                 
                  
  namespace RobotDodge
  {
      public class Bullet
      {
          private double X { get; set; }
          private double Y { get; set; }
          private Vector2D Velocity { get; set; }                                                                                                                                                                     
  
          public int Width  { get { return 10; } }                                                                                                                                                                    
          public int Height { get { return 10; } }

        public Circle CollisionCircle
        {
            get
            {
                return SplashKit.CircleAt(X, Y, 5);
            }
        }

          public Bullet(double startX, double startY, Vector2D velocity)                                                                                                                                              
          {
              X = startX;                                                                                                                                                                                             
              Y = startY;
              Velocity = velocity;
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
  
          public void Draw()                                                                                                                                                                                          
          {       
              SplashKit.FillCircle(Color.Yellow, X, Y, 5);
          }
      }
  }
