using Raylib_cs;
using System.Numerics;
using static Raylib_cs.Raylib;

namespace somethin
{
    public class TimeScale
    {
        const float timeScale = 1f;
        static public float dt()
        {
            return timeScale * GetFrameTime();
        }
    }
}
