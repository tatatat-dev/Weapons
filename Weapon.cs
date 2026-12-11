using Raylib_cs;
using static Raylib_cs.Raylib;
using System.Numerics;
using WeaponSystem;
using System.Security.Cryptography;
public abstract class Weapon
{
    protected Random rng = new Random();
    protected Vector2 position;
    protected Color color;
    protected int radius;

    protected float shootsPerSecond;

    protected float sheetDeg;

    protected float timer = 0f;
    protected bool canFire = true;

    public abstract void Shoot(Vector2 playerPos, float LookingAtDeg);
    public void DrawMe(Vector2 playerPos, float lookingAtDeg)
    {
        float dx = 30 * MathF.Cos(lookingAtDeg * MathF.PI / 180);
        float dy = 30 * MathF.Sin(lookingAtDeg * MathF.PI / 180);
        position = new Vector2(playerPos.X + dx, playerPos.Y + dy);
        DrawCircleV(position, radius, color);
    }
    public void Update(Vector2 playerPos, float lookingAtDeg)
    {
        timer += GetFrameTime();
    }
}

public class Gun : Weapon
{
    public Gun()
    {
        color = Color.Gray;
        radius = 10;
        shootsPerSecond = 4.0f;
        sheetDeg = 5.0f;
    }
    public override void Shoot(Vector2 playerPos, float lookingAtDeg)
    {
        if (timer < 1 / shootsPerSecond) return;
        float currentSheet = sheetDeg/2 - rng.NextSingle() * sheetDeg;
        Projectiles.bullets.Add(new Bullet(playerPos, lookingAtDeg+currentSheet));
        timer = 0;
    }
}
public class Shotgun : Weapon
{
    private int bulletsPerShoot = 10;
    public Shotgun()
    {
        color = Color.Brown;
        radius = 15;
        shootsPerSecond = 0.5f;
        sheetDeg = 10.0f;
    }
    public override void Shoot(Vector2 playerPos, float lookingAtDeg)
    {
        if (timer < 1 / shootsPerSecond) return;
        for (int i = 0; i < bulletsPerShoot; i ++)
        {
            float currentSheet = sheetDeg / 2 - rng.NextSingle() * sheetDeg;
            Projectiles.bullets.Add(new Bullet(playerPos, lookingAtDeg + currentSheet));
        }
        timer = 0;
    }
}
public class Minigun : Weapon
{
    public Minigun()
    {
        color = Color.Gray;
        radius = 20;
        shootsPerSecond = 20.0f;
        sheetDeg = 10.0f;
    }
    public override void Shoot(Vector2 playerPos, float lookingAtDeg)
    {
        if (timer < 1 / shootsPerSecond) return;
        float currentSheet = sheetDeg / 2 - rng.NextSingle() * sheetDeg;
        Projectiles.bullets.Add(new Bullet(playerPos, lookingAtDeg + currentSheet));
        timer = 0;
    }
}