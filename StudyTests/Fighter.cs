using System;
using System.Collections.Generic;
using System.Text;

namespace StudyTests
{
    internal class Fighter
    {
        public FightStyle MyStyle;
        public int Damage = 3;
        public float AttackPower
        {
            get
            {
                return (float)(Damage * MyStyle.damageMultiplier);
            }

        }
        public int Health
        {
            get
            {
                return MyStyle.healthMultiplier * 100;
            }
        } 

    }
}
