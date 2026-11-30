using Raylib_cs;
using System.Numerics;
using static Raylib_cs.Raylib;

namespace somethin
{
    internal class Salopaj
    {
        private Vector2 pos;
        private int sides;
        private int radius;
        private Color color;
        private List<Paw> paws = new List<Paw>();
        const float speed = 100f;
        private float speedPerFrame;
        private Vector2 leftEye;
        private Vector2 rightEye;

        public Salopaj(Vector2 newVector2, int newSides, int newRadius, Color newColor, int PawSides)
        {
            pos = newVector2;
            sides = newSides;
            radius = newRadius;
            color = newColor;
            leftEye = new Vector2((float)radius/3*2-5,(float)-radius/4);
            rightEye = new Vector2((float)radius/3*2-5,(float)radius/4);
            for (int i = 1; i < newSides; i++)
            {
                float currentAngle = ((360f / sides) * i) * MathF.PI/180;
                Vector2 pawPos = new Vector2((radius+10) * MathF.Cos(currentAngle),(radius+10) * MathF.Sin(currentAngle));
                paws.Add(new Paw(pos, pawPos, color,PawSides,radius));
            }
        }
        public void Update(Vector2 cursorPos)
        {
            speedPerFrame = speed * TimeScale.dt();
            float dx = cursorPos.X - pos.X;
            float dy = cursorPos.Y - pos.Y;
            float lookAt = MathF.Atan2(dy, dx) * 180 / MathF.PI;
            float distanceBetweenCreatureAndCursor = MathF.Sqrt(dx*dx + dy*dy);
            if (distanceBetweenCreatureAndCursor > 40)
            {
                Go(lookAt);
            } 
            for (int i = 0;i<paws.Count;i++)
            {
                paws[i].Update(pos, lookAt);
            }
            DrawMe(lookAt);
        }
        public void DrawMe(float lookingAt)
        {
            float lookingAtRad = lookingAt * MathF.PI / 180;
            for (int i = 0;i < paws.Count;i++)
            {
                int steppingPaws = 0;
                bool canIStep = true;
                for (int j = 0; j < paws.Count; j++)
                {
                    if (paws[j].isStepping == true) steppingPaws++;
                }
                if (steppingPaws >= paws.Count/2) canIStep = false; 
                paws[i].Step(canIStep);
                paws[i].DrawMe();
            }
            DrawPoly(pos, (int)sides, radius, lookingAt ,color);


            float leftEyeLength = leftEye.Length();
            float rightEyeLength = rightEye.Length();
            float angleLeftEyeRad = MathF.Atan2(leftEye.Y, leftEye.X );
            float angleRightEyeRad = MathF.Atan2(rightEye.Y,rightEye.X);
            Vector2 currentPosForLeftEye = new Vector2(pos.X + leftEyeLength*MathF.Cos(lookingAtRad+angleLeftEyeRad), pos.Y + leftEyeLength*MathF.Sin(lookingAtRad+angleLeftEyeRad));
            Vector2 currentPosForRightEye = new Vector2(pos.X + rightEyeLength * MathF.Cos(lookingAtRad + angleRightEyeRad), pos.Y + rightEyeLength * MathF.Sin(lookingAtRad + angleRightEyeRad));

            DrawPoly(currentPosForLeftEye, 100, 5, lookingAt, Color.Black);
            DrawPoly(currentPosForRightEye, 100, 5, lookingAt, Color.Black);


        }

        public void Go(float Angle)
        {
            float angleInRad = Angle * MathF.PI / 180;
            float moveX = (speedPerFrame * MathF.Cos(angleInRad));
            float moveY = (speedPerFrame * MathF.Sin(angleInRad));
            pos = new Vector2(pos.X + moveX, pos.Y + moveY);
        }
    }
}
