using Raylib_cs;
using static Raylib_cs.Raylib;
using System.Numerics;
using WeaponSystem;



int windowWidth = 1600;
int windowHeight = 900;
string windowName = "WeaponSystem";

InitWindow(windowWidth,windowHeight,windowName);

SetTargetFPS(60);

while (!WindowShouldClose())
{
    Projectiles.Update();

    Vector2 cursorPos = new Vector2(GetMouseX(), GetMouseY());
    Player.Update(cursorPos);
    PlayerControls();


    BeginDrawing();

    ClearBackground(Color.White);
    Player.DrawMe();

    EndDrawing();
}

CloseWindow();

void MovePlayer()
{
    if (IsKeyDown(KeyboardKey.W)) Player.UpdateVelocity(0, -1);
    if (IsKeyDown(KeyboardKey.S)) Player.UpdateVelocity(0, 1);
    if (IsKeyDown(KeyboardKey.A)) Player.UpdateVelocity(-1, 0);
    if (IsKeyDown(KeyboardKey.D)) Player.UpdateVelocity(1, 0);
    Player.Move();
}  

void PlayerControls() 
{
    MovePlayer();
    WeaponControls();
}

void WeaponControls()
{
    if (IsMouseButtonPressed(MouseButton.Right)) Player.ChangeWeapon();
    if (IsMouseButtonDown(MouseButton.Left)) Player.Fire();
}