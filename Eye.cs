using Raylib_cs;
using System.Numerics;
using static Raylib_cs.Raylib;

namespace somethin
{
    internal class Eye
    {
        private Vector2 eyePosAgainstBody;
        private Vector2 eyePosAgainstBodyConst;
        private float eyelengthFromCenter;
        private float eyeAngleRad;
        private Color eyeColor;
        private int eyeRadius;

        public Eye(Vector2 newEyePosAgainstBody, Color newEyeColor, int newEyeRadius)
        {
            eyePosAgainstBodyConst = newEyePosAgainstBody;
            eyePosAgainstBody = eyePosAgainstBodyConst;
            eyelengthFromCenter = eyePosAgainstBodyConst.Length();
            eyeAngleRad = MathF.Atan2(eyePosAgainstBodyConst.Y, eyePosAgainstBodyConst.X);
            eyeColor = newEyeColor;
            eyeRadius = newEyeRadius;
        }

        public void DrawEye(Vector2 bodyPos, float bodyAngleLookingAtRad)
        {
            eyePosAgainstBody.X = eyelengthFromCenter * MathF.Cos(eyeAngleRad + bodyAngleLookingAtRad);
            eyePosAgainstBody.Y = eyelengthFromCenter * MathF.Sin(eyeAngleRad + bodyAngleLookingAtRad);
            Vector2 eyePos = new Vector2(bodyPos.X + eyePosAgainstBody.X, bodyPos.Y + eyePosAgainstBody.Y);

            DrawCircleV(eyePos,eyeRadius,eyeColor);
        }
    }
}
