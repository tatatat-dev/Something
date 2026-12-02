using Raylib_cs;
using System.Numerics;
using static Raylib_cs.Raylib;

namespace somethin
{
    internal class Salopaj
    {
        private Vector2 position;
        private int sides;
        private int radius;
        private Color color;

        private List<Paw> paws = new List<Paw>();
        private List<Eye> eyes = new List<Eye>();

        const float speed = 100f;
        private float speedPerFrame;

        private int eyesRadius;
        private int maxDistanceEyeFromCenter;
        private int eyesQuantity = 2;
        private Color eyesColor;

        private int pawsSides;
        private Color pawsColor;
        private int pawsRadius;

        public Salopaj(
            Vector2 position,
            int sides,
            int radius,
            Color color,

            int pawsSides = 3,
            Color? pawsColor = null,
            int? pawsRadius = null,

            int eyesQuantity = 2,
            Color? eyesColor = null,
            int? eyesRadius = null

            )
        {
            this.position = position;
            this.sides = sides;
            this.radius = radius;
            this.color = color;

            this.pawsSides = pawsSides;
            this.pawsColor = pawsColor ?? color;
            this.pawsRadius = pawsRadius ?? radius/4;

            this.eyesQuantity = eyesQuantity;
            this.eyesColor = eyesColor ?? Color.Black;
            this.eyesRadius = eyesRadius ?? radius / 6;
            maxDistanceEyeFromCenter = radius / 5 * 3;

            for (int i = 1; i < sides; i++)
            {
                float currentAngleRad = ((360f / sides) * i) * MathUtils.degToRad;
                Vector2 pawPos = new Vector2((radius+10) * MathF.Cos(currentAngleRad),(radius+10) * MathF.Sin(currentAngleRad));
                paws.Add(new Paw(position, pawPos, this.pawsColor,this.pawsSides,this.pawsRadius));
            }
            for (int i = 0; i < eyesQuantity; i++)
            {

                eyes.Add(new Eye(СreateEyePos(i), this.eyesColor, this.eyesRadius));
            }
        }
        public void Update(Vector2 cursorPos)
        {
            speedPerFrame = speed * TimeScale.dt();
            float dx = cursorPos.X - position.X;
            float dy = cursorPos.Y - position.Y;
            float lookAt = MathF.Atan2(dy, dx) * MathUtils.radToDeg;
            float distanceBetweenCreatureAndCursor = MathF.Sqrt(dx*dx + dy*dy);
            if (distanceBetweenCreatureAndCursor > 40)
            {
                Go(lookAt);
            } 
            for (int i = 0;i<paws.Count;i++)
            {
                paws[i].Update(position, lookAt);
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
            DrawPoly(position, (int)sides, radius, lookingAtDeg ,color);
            for (int i = 0; i < eyes.Count; i++)
            {
                eyes[i].DrawEye(position, lookingAtRad);
            }

        }

        public void Go(float Angle)
        {
            float angleInRad = Angle * MathUtils.degToRad;
            float moveX = (speedPerFrame * MathF.Cos(angleInRad));
            float moveY = (speedPerFrame * MathF.Sin(angleInRad));
            position = new Vector2(position.X + moveX, position.Y + moveY);
        }

        public Vector2 СreateEyePos(int numberEye)
        {
            int shiftConst = eyesRadius*5;
            int shift = -shiftConst * (eyesQuantity - 1);
            float dx = maxDistanceEyeFromCenter * MathF.Cos((shift+shiftConst*numberEye*2)* MathUtils.degToRad);
            float dy = maxDistanceEyeFromCenter * MathF.Sin((shift + shiftConst * numberEye*2) * MathUtils.degToRad);
            return new Vector2(dx, dy);
        }
    }
}
