namespace AccessoryReccomendator
{
    public struct Stat
    {
        public double Strength { get; private set; }
        public double CriticalChance { get; private set; }
        public double CriticalDamage { get; private set; }

        public Stat(double str, double cc, double cd)
        {
            Strength = str;
            CriticalChance = cc;
            CriticalDamage = cd;
        }

        public static Stat operator *(int val, Stat stat)
        {
            return new Stat(val * stat.Strength, val * stat.CriticalChance, val * stat.CriticalDamage);
        }

        public static Stat operator *(int val, Stat? stat)
        {
            return new Stat(val * stat.GetValueOrDefault().Strength, val * stat.GetValueOrDefault().CriticalChance, val * stat.GetValueOrDefault().CriticalDamage);
        }

        public static Stat operator +(Stat s1, Stat s2)
        {
            return new Stat(s1.Strength + s2.Strength, s1.CriticalChance + s2.CriticalChance, s1.CriticalDamage + s2.CriticalDamage);
        }
    }
}
