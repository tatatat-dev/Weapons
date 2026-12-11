using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WeaponSystem
{
    public static class Projectiles
    {
        static public List<Bullet> bullets = new List<Bullet>();

        public static void Update()
        {
            for (int i = bullets.Count - 1; i >= 0; i--)
            {
                bullets[i].UpdateAll();
                if (bullets[i].isDead == true) bullets.Remove(bullets[i]);
            }
        }

    }
}
