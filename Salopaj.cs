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
        const float speed = 0.02f;

        public Salopaj(Vector2 newVector2, int newSides, int newRadius, Color newColor)
        {
            pos = newVector2;
            sides = newSides;
            radius = newRadius;
            color = newColor;
            for (int i = 1; i < newSides; i++)
            {
                float currentAngle = ((360f / sides) * i) * MathF.PI/180;
                Vector2 pawPos = new Vector2((radius+10) * MathF.Cos(currentAngle),(radius+10) * MathF.Sin(currentAngle));
                paws.Add(new Paw(pos, pawPos, color,sides,radius));
            }
        }
        public void Update(Vector2 cursorPos)
        {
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
            for (int i = 0;i < paws.Count;i++)
            {
                int steppingPaws = 0;
                bool canIStep = true;
                for (int j = 0; j < paws.Count; j++)
                {
                    if (paws[j].isStepping == true) steppingPaws++;
                }
                if (steppingPaws > 2) canIStep = false; 
                paws[i].Step(canIStep);
                paws[i].DrawMe();
            }
            DrawPoly(pos, (int)sides, radius, lookingAt ,color);
            DrawPoly(new Vector2(pos.X + 20 * MathF.Cos(lookingAt*MathF.PI/180), pos.Y + 20 * MathF.Sin(lookingAt * MathF.PI / 180)), sides, 8, lookingAt, Color.Black);
        

        }

        public void Go(float Angle)
        {
            float angleInRad = Angle * MathF.PI / 180;
            float moveX = (speed * MathF.Cos(angleInRad));
            float moveY = (speed * MathF.Sin(angleInRad));
            pos = new Vector2(pos.X + moveX, pos.Y + moveY);
        }
    }
}
