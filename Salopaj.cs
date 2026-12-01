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
        private List<Eye> eyes = new List<Eye>();
        const float speed = 100f;
        private float speedPerFrame;

        public Salopaj(Vector2 newVector2, int newSides, int newRadius, Color newColor, int PawSides)
        {
            pos = newVector2;
            sides = newSides;
            radius = newRadius;
            color = newColor;

            for (int i = 1; i < newSides; i++)
            {
                float currentAngle = ((360f / sides) * i) * MathUtils.degToRad;
                Vector2 pawPos = new Vector2((radius+10) * MathF.Cos(currentAngle),(radius+10) * MathF.Sin(currentAngle));
                paws.Add(new Paw(pos, pawPos, color,PawSides,radius));
            }
            for (int i = 0; i < 2; i++)
            {
                eyes.Add(new Eye(new Vector2(15, 7 - i * 14), Color.Black, 5));
            }
        }
        public void Update(Vector2 cursorPos)
        {
            speedPerFrame = speed * TimeScale.dt();
            float dx = cursorPos.X - pos.X;
            float dy = cursorPos.Y - pos.Y;
            float lookAt = MathF.Atan2(dy, dx) * MathUtils.radToDeg;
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
        public void DrawMe(float lookingAtDeg)
        {
            float lookingAtRad = lookingAtDeg * MathUtils.degToRad;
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
            DrawPoly(pos, (int)sides, radius, lookingAtDeg ,color);
            for (int i = 0; i < eyes.Count; i++)
            {
                eyes[i].DrawEye(pos, lookingAtRad);
            }

        }

        public void Go(float Angle)
        {
            float angleInRad = Angle * MathUtils.degToRad;
            float moveX = (speedPerFrame * MathF.Cos(angleInRad));
            float moveY = (speedPerFrame * MathF.Sin(angleInRad));
            pos = new Vector2(pos.X + moveX, pos.Y + moveY);
        }
    }
}
