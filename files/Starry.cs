using SplashKitSDK;

namespace RobotDodge
{
    public class Starry : Robot
    {
        public Starry(Window gameWindow, Player player) : base(gameWindow, player) { }

        public override void Draw()
        {
            double leftX, midX, rightX;
            double topY, midY, bottomY, eyeY, mouthY;

            leftX = X;
            midX = X + 25;
            rightX = X + 50;

            topY = Y;
            midY = Y + 25;
            bottomY = Y + 50;
            eyeY = Y + 22;
            mouthY = Y + 32;

            SplashKit.FillTriangle(MainColor, midX, topY, X + 15, midY, X + 35, midY);
            SplashKit.FillTriangle(MainColor, midX, bottomY, X + 15, midY, X + 35, midY);
            SplashKit.FillTriangle(MainColor, leftX, midY, midX - 10, Y + 15, midX - 10, Y + 35);
            SplashKit.FillTriangle(MainColor, rightX, midY, midX + 10, Y + 15, midX + 10, Y + 35);

            SplashKit.FillCircle(Color.Gray, midX, midY, 12);

            SplashKit.FillCircle(Color.White, X + 21, eyeY, 3);
            SplashKit.FillCircle(Color.White, X + 29, eyeY, 3);

            SplashKit.DrawLine(Color.White, X + 20, mouthY, X + 30, mouthY);
        }
    }
}