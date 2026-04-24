using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace пр16
{
    //дочерний класс (наследование)
    public class Boss : Enemy
    {
        public string SpecialAbility { get; set; }

        public Boss(string name, string race, int hp, int attack, int defense,double critChance = 0, double freezeChance = 0, bool ignoresArmor = false,
                   string specialAbility = "") : base(name, race, hp, attack, defense, critChance, freezeChance, ignoresArmor)
        {
            SpecialAbility = specialAbility;
        }
    }
}
