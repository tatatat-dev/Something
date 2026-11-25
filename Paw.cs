using Raylib_cs;
using System.Numerics;
using System.Security.Cryptography;
using static Raylib_cs.Raylib;


namespace somethin
{
    internal class Paw
    {
        private Vector2 position;
        private Vector2 desiredPosition;
        const int legLength = 20;
        private int pawRadius;
        private Color color;
        private int sides;

        public Paw(Vector2 newPos, Color newColor, int newSides, int newradius)
        {
            position = newPos;
            desiredPosition = newPos;
            color = newColor;
            sides = newSides;
            pawRadius = newradius / 4;
        }
        public void DrawMe()
        {
            DrawPoly(position, sides, pawRadius, 0, Color.White);
        }
    }
}
