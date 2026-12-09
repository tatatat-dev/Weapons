using Raylib_cs;
using static Raylib_cs.Raylib;
using System.Numerics;
    public abstract class Weapon
    {
        protected Vector2 position;
        protected Color color;
        protected int radius;
        public abstract void Shoot();
        public void DrawMe()
        {
            DrawCircleV(position, radius, color);
        }
    }

    public class Gun : Weapon
    {
        
        public override void Shoot()
        {
            Console.WriteLine("стреляю пистолетом");
        }
    }
    public class Shotgun : Weapon
    {
        public override void Shoot()
        {
            Console.WriteLine("стреляю дробовиком");
        }
    }
    public class Minigun : Weapon
    {
        public override void Shoot()
        {
            Console.WriteLine("стреляю миниган");
        }
    }