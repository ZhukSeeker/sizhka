using System;
using System.Collections.Generic;
using System.Text;

namespace StudyTests
{
    internal class Boxer : Fighter
    {
        public Boxer()
        {
            MyStyle = new FightStyle()
            {
                healthMultiplier = 1,
                damageMultiplier = 2f,
                listOfStrikes = new string[] { "Jab", "Cross", "Hook", "Uppercut" },
                fightStyleName = "Boxing"
            };
        }
    }
}
