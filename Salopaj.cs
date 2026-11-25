using Raylib_cs;
using System.ComponentModel;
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

        public Salopaj(Vector2 newVector2, int newSides, int newRadius, Color newColor)
        {
            pos = newVector2;
            sides = newSides;
            radius = newRadius;
            color = newColor;
            for (int i = 0; i < newSides; i++)
            {
                float currentAngle = ((360f / sides) * i) * MathF.PI/180;
                Vector2 pawPos = new Vector2(pos.X + (radius+10) * MathF.Cos(currentAngle),pos.Y + (radius+10) * MathF.Sin(currentAngle));
                paws.Add(new Paw( pawPos, color,sides,radius));
            }
        }

        public void DrawMe()
        {
            for (int i = 0;i < paws.Count;i++)
            {
                paws[i].DrawMe();
            }
            DrawPoly(pos, (int)sides, radius, 0 ,color);
            
        }
    }
}
