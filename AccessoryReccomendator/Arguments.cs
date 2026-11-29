using System.Collections.Generic;
using System.Linq;

namespace AccessoryReccomendator
{
    public class InputArguments
    {
        public double WeaponDamage { get; set; }
        public Stat Stat { get; set; } = new Stat();
        public int RedClaw { get; set; }
        public int CritGoal { get; set; }
        public int CombatLevel { get; set; }
        public Dictionary<RarityType, int> Count { get; set; } = new Dictionary<RarityType, int>()
            {
                { RarityType.Common, 0 },
                { RarityType.Uncommon, 0 },
                { RarityType.Rare, 0 },
                { RarityType.Epic, 0 },
                { RarityType.Legendary, 0 }
            };
        public List<(KeyValuePair<string, double>, int)> SelectedEnchantments { get; set; }
        public bool HasCrystals { get; set; }
        public bool IsWearingTarantula { get; set; }
        public KeyValuePair<bool, int> MastiffHealth { get; set; }

        public double EnchantModifier => SelectedEnchantments.Sum(x => (x.Item1.Value * x.Item2 * (x.Item1.Key == "Execute" ? 50 : x.Item1.Key == "Aiming" ? 2 : 1)) + (x.Item1.Key == "First Strike" ? 25 : 0));

    }
    public class OutputArguments
    {
        public Accessory[] Accessories { get; private set; }
        public InputArguments Arguments { get; private set; }

        public OutputArguments(Accessory[] accessories, InputArguments arguments)
        {
            Accessories = accessories;
            Arguments = arguments;
        }
    }
}
