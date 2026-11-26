using Raylib_cs;
using System.Numerics;
using System.Security.Cryptography;
using static Raylib_cs.Raylib;


namespace somethin
{
    internal class Paw
    {
        private Vector2 position;
        private Vector2 creaturePosition;
        private Vector2 desiredPositionAgainstBody;

        private Vector2 desiredPosition;
        const int legLength = 50;
        private int pawRadius;
        private Color color;
        private int sides;

        public bool isGoing = false;

        public Paw(Vector2 newPos, Color newColor, int newSides, int newradius, Vector2 newCreaturePosition)
        {
            creaturePosition = newCreaturePosition;
            desiredPositionAgainstBody = newPos;
            position = desiredPositionAgainstBody+newCreaturePosition;
            color = newColor;
            sides = newSides;
            pawRadius = newradius / 4;
        }
        public void Going(bool canIGo)
        {
            int distanceX = (int)Math.Abs(desiredPosition.X - position.X);
            int distanceY = (int)Math.Abs(desiredPosition.Y - position.Y);
            int far = (int)Math.Sqrt(distanceX*distanceX+distanceY*distanceY);
            if (far > legLength && canIGo)
            {
                isGoing = true;
            }
            if (isGoing)
            {
                position.X += 0.75f;
                if (position.X >= desiredPosition.X)
                {
                    isGoing = false;
                }
            }
        }
        public void UpdateCreaturePosition(Vector2 creaturePos)
        {
            creaturePosition = creaturePos;
            desiredPosition = desiredPositionAgainstBody + creaturePos;
        }
        public void DrawMe()
        {
            DrawCircleV(desiredPosition, pawRadius, Color.Red);
            DrawPoly(position, sides, pawRadius, 0, Color.White);
        }
    }
}
