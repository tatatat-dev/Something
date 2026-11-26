using Raylib_cs;
using somethin;
using System.Numerics;
using static Raylib_cs.Raylib;

int windowWidth = 1600;
int windowHeight = 900;

Salopaj slavik = new Salopaj(new Vector2(windowWidth/2 , windowHeight / 2), 5, 50, 8,Color.White);

InitWindow(windowWidth, windowHeight, "something");

while(!WindowShouldClose())
{
    if (IsKeyDown(KeyboardKey.L))
    {
        slavik.pos.X += 5;
    }
    BeginDrawing();;
    ClearBackground(Color.Black);
    slavik.Update();
    slavik.DrawMe();
    EndDrawing();
}

CloseWindow();