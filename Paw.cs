using Raylib_cs;
using System.Numerics;
using System.Runtime.CompilerServices;
using static Raylib_cs.Raylib;


namespace somethin
{
    internal class Paw
    {
        private Vector2 position;
        private Vector2 desiredPositionAgainstBodyConst;
        private Vector2 desiredPositionAgainstBody;
        private Vector2 desiredPosition;
        const int legLength = 40;
        private int pawRadius;
        private int pawRadiusWhenMaxUp = 5;
        private Color color;
        private int sides;
        private Vector2 bodyPos;
        public bool isStepping;
        const float pawSpeed = 300;
        private float pawSpeedPerFrame;
        private Vector2 posFromIStartedStep;

        public Paw(Vector2 newBodyPos, Vector2 newPos, Color newColor, int newSides, int newradius)
        {
            position = newBodyPos + newPos;
            desiredPositionAgainstBodyConst = newPos;
            color = newColor;
            sides = newSides;
            pawRadius = newradius / 4;
        }
        //публичное
        public void Update(Vector2 bodyPosition, float angleDeg)
        {
            updateLocalVariables(angleDeg, bodyPosition);

        }
        public void Step(bool canIStep)
        {
            
            TryStartStep(canIStep);
            
            TryEndStep();
            
            MovePaw();
            

            
        }
        //внутренее
        private void updateLocalVariables(float angleDeg, Vector2 bodyPosition)
        {

            float legDistance = desiredPositionAgainstBodyConst.Length();
            float pawAngleRad = MathF.Atan2(desiredPositionAgainstBodyConst.Y, desiredPositionAgainstBodyConst.X);
            float angleInRad = (angleDeg * MathUtils.degToRad + pawAngleRad);
            pawSpeedPerFrame = pawSpeed * TimeScale.dt();
            desiredPositionAgainstBody = new Vector2(legDistance * MathF.Cos(angleInRad), legDistance * MathF.Sin(angleInRad));
            bodyPos = bodyPosition;
            desiredPosition = bodyPos + desiredPositionAgainstBody;
        }
        private void TryStartStep(bool canIStep)
        {
            if (Vector2.Distance(desiredPosition, position) > legLength && canIStep && !isStepping)
            {
                isStepping = true;
                posFromIStartedStep = position;
            }
        }
        private void TryEndStep()
        {
            if (Vector2.Distance(desiredPosition, position) < pawSpeed * TimeScale.dt()*1.01f) isStepping = false;
        }
        private void MovePaw()
        {
            if (!isStepping) return;
            float dy = desiredPosition.Y - position.Y;
            float dx = desiredPosition.X - position.X;
            float angleForMoveRad = MathF.Atan2(dy, dx);
            float pawMoveX = pawSpeedPerFrame * MathF.Cos(angleForMoveRad);
            float pawMoveY = pawSpeedPerFrame * MathF.Sin(angleForMoveRad);
            position += new Vector2(pawMoveX, pawMoveY);

        }
        public void DrawMe()
        {
            //DrawCircleV(desiredPosition, pawRadius, Color.Red);
            DrawPoly(position, sides, pawRadius + pawRadiusWhenMaxUp * coef(), angleForPaw(), color);
        }
        private float angleForPaw()
        {
            return MathF.Atan2(position.Y - bodyPos.Y, position.X - bodyPos.X) * MathUtils.radToDeg;
        }
        private float coef()
        {
            if (!isStepping) return 0;
            float dyForDistance = posFromIStartedStep.Y - desiredPosition.Y;
            float dxForDistance = posFromIStartedStep.X - desiredPosition.X;
            float DistanceForDistance = new Vector2(dxForDistance, dyForDistance).Length();

            float dyNewestDirection = posFromIStartedStep.Y - position.Y;
            float dxNewestDirection = posFromIStartedStep.X - position.X;
            float DistanceBetweenStartAndCurrentPos = new Vector2(dxNewestDirection, dyNewestDirection).Length();

            return MathF.Sin((DistanceBetweenStartAndCurrentPos / DistanceForDistance * 2 * 90) * MathUtils.degToRad);
        }
    }
}
