using Raylib_cs;
using System.ComponentModel;
using System.Numerics;
using static Raylib_cs.Raylib;

namespace somethin
{
    internal class Salopaj
    {
        public Vector2 pos;
        private int sides;
        private int radius;
        private Color color;
        private List<Paw> paws = new List<Paw>();
        private int pawSides;

        private int upLegs;
        private bool canUpLeg;

        public Salopaj(Vector2 newVector2, int newSides, int newRadius,int newPawSides, Color newColor)
        {
            pos = newVector2;
            sides = newSides;
            radius = newRadius;
            pawSides = newPawSides;
            color = newColor;
            for (int i = 0; i < newSides; i++)
            {
                float currentAngle = ((360f / sides) * i) * MathF.PI/180;
                Vector2 pawPos = new Vector2((radius+30) * MathF.Cos(currentAngle),(radius+30) * MathF.Sin(currentAngle));
                paws.Add(new Paw( pawPos, color, pawSides,radius, pos));
            }
        }

        public void Update()
        {

            for(int i = 0;i < paws.Count;i++)
            {
                paws[i].UpdateCreaturePosition(pos);
                upLegs = 0;
                for(int j = 0;  j < paws.Count;j++)
                {
                    if (paws[j].isGoing == true) upLegs += 1;
                    Console.WriteLine(upLegs);
                }
                if (upLegs < 2) canUpLeg = true;
                else canUpLeg = false;

                paws[i].Going(canUpLeg);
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
