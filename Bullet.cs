using Raylib_cs;
using static Raylib_cs.Raylib;
using System.Numerics;

namespace WeaponSystem
{
    public class Bullet
    {
        public bool isDead = false;
        private float lifeTime = 2;
        private float speedPerSec = 800;
        private Vector2 position;
        private float lookingAtDeg;

        public Bullet(Vector2 position, float lookingAtDeg)
        {
            this.position = position;
            this.lookingAtDeg = lookingAtDeg;
        }

        public void UpdateAll()
        {
            Update();
            DrawMe();
        }

        private void Update()
        {
            float dx = speedPerSec * GetFrameTime() * MathF.Cos(lookingAtDeg * MathF.PI / 180);
            float dy = speedPerSec * GetFrameTime() * MathF.Sin(lookingAtDeg * MathF.PI / 180);
            position = new Vector2(position.X + dx, position.Y + dy);
            lifeTime -= GetFrameTime();
            if (lifeTime <= 0) isDead = true;
        }
        private void DrawMe()
        {
            DrawCircleV(position, 3, Color.Red);
        }
    }
   
}
