using SplashKitSDK;

namespace RobotDodge
{
    public class Program
    {
        public static void Main()
        {
            Window window = new Window("Robot Dodge", 800, 600);
            RobotDodge robotDodge = new RobotDodge(window);

            while (!window.CloseRequested && robotDodge.Quit != true)
            {
                SplashKit.ProcessEvents();
                robotDodge.HandleInput();
                robotDodge.Update();
                robotDodge.Draw();
            }
        }
    }
}
