using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace StudyTests
{
    internal class KarateKid : Fighter
    {
        public KarateKid()
        {
            MyStyle = new FightStyle()
            {
                healthMultiplier = 1,
                damageMultiplier = 1.2f,
                listOfStrikes = new string[] { "Punch", "Kick", "Elbow Strike" },
                fightStyleName = "Karate"
            };
        }
    }
}
