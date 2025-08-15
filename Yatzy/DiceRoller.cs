using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Yatzy
{
    public class DiceRoller
    {
        public List<int> RollSet { get; }
        public List<int> Keepers { get; set; }
        private Random Random { get; set; }
        public DiceRoller()
        {
            RollSet = new List<int>();
            Keepers = new List<int>();
            Random = new Random();
        }

        public void AddToKeepers(int keeper)
        {
            RollSet.Remove(keeper);
            Keepers.Add(keeper);
        }

        public List<int> Roll(int amount)
        {
            if (RollSet.Count != 0)
            {
                RollSet.Clear();
            }

            for (int i = 0; i < amount; i++)
            {
                RollSet.Add(Random.Next(1, 7));
            }

            return RollSet;
        }

        public List<int> Reroll()
        {
            Roll(5 - Keepers.Count);

            foreach (int i in Keepers)
            {
                RollSet.Add(i);
            }
            Keepers.Clear();

            return RollSet;
        }
    }
}
