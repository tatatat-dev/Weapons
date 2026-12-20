using Raylib_cs;
using static Raylib_cs.Raylib;
using System.Numerics;

namespace WeaponSystem
{
    
    static class Player
    {
        private static Vector2 position = new Vector2(800, 450);
        private static Vector2 velocity = new Vector2(0, 0);
        private static float angleImFacingAtDeg = 0;
        private static int speed = 500;
        private static List<Weapon> weapons = new List<Weapon>()
        {
            new Gun(),
            new Shotgun(),
            new Minigun()
        };
        private static int currentWeapon = 0;
        public static void Move()
        {
            if (velocity.Length() == 0) return;
            Vector2 direction = Vector2.Normalize(velocity);
            position = new Vector2(position.X + speed * GetFrameTime() * direction.X, position.Y + speed * GetFrameTime() * direction.Y);
        }

        public static void Update(Vector2 cursorPos)
        {
            AngleFacingAt(cursorPos);
            velocity = new Vector2(0, 0);

            for(int i = 0; i < weapons.Count; i++)
            {
                weapons[i].Update(position,angleImFacingAtDeg);
            }

        }

        public static void DrawMe()
        {
            DrawPoly(position,5, 30,angleImFacingAtDeg, Color.Black);
            weapons[currentWeapon].DrawMe(position, angleImFacingAtDeg);
        }
        public static void UpdateVelocity(int horiz, int verti)
        {
            velocity.X += horiz;
            velocity.Y += verti;
        }

        private static void AngleFacingAt(Vector2 cursorPos)
        {
            float dx = cursorPos.X - position.X;
            float dy = cursorPos.Y - position.Y;
            angleImFacingAtDeg = MathF.Atan2(dy, dx) * 180/MathF.PI;
        }
        public static void ChangeWeapon()
        {
            if (currentWeapon == weapons.Count - 1) currentWeapon = 0;
            else currentWeapon += 1;
        }
        public static void Fire()
        {
            weapons[currentWeapon].Shoot(position,angleImFacingAtDeg);
        }
    }
}
