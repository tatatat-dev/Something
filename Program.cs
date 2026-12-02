using Raylib_cs;
using somethin;
using System.Numerics;
using static Raylib_cs.Raylib;

int windowWidth = 1600;
int windowHeight = 900;

Salopaj slavik = new Salopaj
    (
    new Vector2(windowWidth/2 , windowHeight / 2), 
    5, 
    30, 
    Color.White
    );

InitWindow(windowWidth, windowHeight, "something");

SetTargetFPS(60);
while (!WindowShouldClose())
{
    Vector2 cursor = new Vector2(GetMouseX(), GetMouseY());
    BeginDrawing();
    ClearBackground(Color.Black);
    slavik.Update(cursor);
    EndDrawing();
}

CloseWindow();