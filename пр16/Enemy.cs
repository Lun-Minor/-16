using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace пр16
{
    public class Enemy
    { //инкапсуляция 
        public string Name { get; set; }
        public string Race { get; set; }
        public int HP { get; set; }
        public int MaxHP { get; set; }
        public int Attack { get; set; }
        public int Defense { get; set; }
        public double CritChance { get; set; }
        public double FreezeChance { get; set; }
        public bool IgnoresArmor { get; set; }

        public Enemy(string name, string race, int hp, int attack, int defense, double critChance = 0, double freezeChance = 0, bool ignoresArmor = false)
        {
            Name = name;
            Race = race;
            MaxHP = hp;
            HP = hp;
            Attack = attack;
            Defense = defense;
            CritChance = critChance;
            FreezeChance = freezeChance;
            IgnoresArmor = ignoresArmor;
        }
        //абстракция (существенная характеристика)
        public bool IsAlive => HP > 0;
    }
}
