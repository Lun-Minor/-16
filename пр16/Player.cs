using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace пр16
{
    public class Player
    {
        public int MaxHealth { get; private set; }
        public int CurrentHealth { get; set; }
        public Weapon CurrentWeapon { get; set; }
        public Armor CurrentArmor { get; set; }
        public int Floor { get; set; }

        public Player()
        {
            MaxHealth = 300;
            CurrentHealth = 300;
            Floor = 1;
            CurrentWeapon = null;
            CurrentArmor = null;
        }

        public void HealFull()
        {
            CurrentHealth = MaxHealth;
        }

        public bool IsAlive => CurrentHealth > 0;
    }
}