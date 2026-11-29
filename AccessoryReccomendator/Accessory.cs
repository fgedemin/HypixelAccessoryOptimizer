using System;
using System.Linq;
using CountByForgeType = System.Collections.Generic.Dictionary<AccessoryReccomendator.ForgeType, int>;

namespace AccessoryReccomendator
{
    public struct Accessory
    {
        private readonly CountByForgeType count;

        public Accessory(CountByForgeType count, RarityType rarityType)
        {
            Stat = default;
            foreach (ForgeType forgeType in (ForgeType[])Enum.GetValues(typeof(ForgeType)))
                Stat += count[forgeType] * Globals.Forges[forgeType][rarityType];

            this.count = count;
            RarityType = rarityType;
        }

        public Stat Stat { get; private set; }

        public RarityType RarityType { get; private set; }

        public override string ToString()
        {
            Globals.sb.Clear();

            foreach (var (Key, Value) in Globals.Forges.Zip(count, (a, b) => (a.Key, b.Value)))
                Globals.sb.Append(Value != 0 ? $"{Value} {((int)RarityType < 2 && Key == ForgeType.Godly ? $"Godly/Zealous" : Key.ToString())} {RarityType.ToString()}{(Value > 1 ? "s" : null)}, " : null);

            return string.IsNullOrWhiteSpace(Globals.sb.ToString()) ? null : Globals.sb.ToString().Remove(Globals.sb.ToString().Length - 1);
        }
    }
}
