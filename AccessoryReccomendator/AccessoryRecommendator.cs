using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using ETR = ETRCalculator.ETRCalculator;

namespace AccessoryReccomendator
{
    public class AccessoryRecommendator
    {
        private static readonly ETR etr = new ETR();

        public static OutputArguments Generate(object sender, DoWorkEventArgs e)
        {
            var args = (InputArguments)e.Argument;
            Accessory[][] AccessorySet = ((RarityType[])Enum.GetValues(typeof(RarityType))).Select(x => AllAccessories(args.Count[x], (ForgeType[])Enum.GetValues(typeof(ForgeType)), x).ToArray()).ToArray();
            BigInteger maxval = AccessorySet.Select(x => (BigInteger)x.Length).Aggregate((a, b) => a * b);
            BigInteger idx = 0;

            double damage = 0;
            double maxDamage = 0;
            Accessory[] accessories = null;
            bool HasCombination = false;
            etr.Reset();

            double critGoal = args.CritGoal - args.Stat.CriticalChance;
            double ench = (args.CombatLevel * 4) + args.EnchantModifier;
            foreach(var c0 in AccessorySet[0])
            {
                foreach(var c1 in AccessorySet[1])
                {
                    foreach(var c2 in AccessorySet[2])
                    {
                        foreach(var c3 in AccessorySet[3])
                        {
                            foreach(var c4 in AccessorySet[4])
                            {
                                if((sender as BackgroundWorker).CancellationPending)
                                {
                                    e.Cancel = true;
                                    return null;
                                }

                                ++idx;

                                if (idx % 1000000 == 0)
                                {
                                    etr.Update((float)((double)idx / (double)maxval));
                                }

                                if (idx % 1000 == 0)
                                {
                                    (sender as BackgroundWorker).ReportProgress(Math.Min((int)BigInteger.DivRem(idx * 100, maxval, out _), 100), etr.Now);
                                }


                                if ((args.CritGoal - args.Stat.CriticalChance) > 0 && (c0.Stat + c1.Stat + c2.Stat + c3.Stat + c4.Stat).CriticalChance != critGoal)
                                {
                                    continue;
                                }

                                damage = Damage(args.WeaponDamage, args.Stat, ench, c0.Stat + c1.Stat + c2.Stat + c3.Stat + c4.Stat,args.RedClaw, args.HasCrystals ? 5 : 0, isWearingTarantulaHelm: args.IsWearingTarantula, HasMastiff: args.MastiffHealth.Key, Health: args.MastiffHealth.Value);

                                if (maxDamage < damage)
                                {
                                    maxDamage = damage;
                                    accessories = new[] { c0, c1, c2, c3, c4};
                                }

                                if((args.CritGoal - args.Stat.CriticalChance) > 0 && !HasCombination)
                                {
                                    HasCombination = true;
                                }
                            }
                        }
                    }
                }
            }

            return (args.CritGoal - args.Stat.CriticalChance) <= 0 || HasCombination ? new OutputArguments(accessories, args) : null; 
        }

        public static double Damage(double wdmg, Stat stat, double ench, Stat? bstat, double redclaw, double crystals, bool isWearingTarantulaHelm, bool IsCrit = true, bool HasMastiff = false, int Health = 0)
        {
            var CritDamage = bstat.GetValueOrDefault().CriticalDamage + stat.CriticalDamage + redclaw + (isWearingTarantulaHelm ? 2 * ((bstat.GetValueOrDefault().Strength + stat.Strength + crystals) / 10) : 0);
            var raw = (5 + wdmg + (HasMastiff ? (Health + (CritDamage * 50)) / 50 : 0) + (int)((bstat.GetValueOrDefault().Strength + stat.Strength + crystals) / 5)) * (1 + ((bstat.GetValueOrDefault().Strength + stat.Strength + crystals) / 100));
            var enc = raw * (1 + (ench / 100));
            var crt = IsCrit ? enc * (1 + (CritDamage / (100 * (HasMastiff ? 2 : 1)))) : enc;
            return crt;
        }

        private static IEnumerable<Accessory> AllAccessories(int accessoryCountByRarity, ICollection forgeTypes, RarityType rarityType)
        {
            Stack<(int accessoryCount, Queue forgeType, Dictionary<ForgeType, int> collection)> snapshot = new Stack<(int, Queue, Dictionary<ForgeType, int>)>();
            (int accessoryCount, Queue forgeType, Dictionary<ForgeType, int> collection) val;

            snapshot.Push((accessoryCountByRarity, new Queue(forgeTypes), Enumerable.Repeat(0, forgeTypes.Count).Zip((ForgeType[])Enum.GetValues(typeof(ForgeType)), (a, b) => (b, a)).ToDictionary(v => v.b, v => v.a)));
            
            while(snapshot.Count > 0)
            {
                val = snapshot.Pop();

                if (val.accessoryCount == 0)
                {
                    yield return new Accessory(val.collection, rarityType);
                }
                else if (val.forgeType.Count == 1)
                {
                    yield return new Accessory(Bump(val.collection, (ForgeType)val.forgeType.Peek(), val.accessoryCount), rarityType);
                }
                else
                {
                    if (Globals.Forges[(ForgeType)val.forgeType.Peek()][rarityType].HasValue)
                        snapshot.Push((val.accessoryCount - 1, (Queue)val.forgeType.Clone(), Bump(val.collection, (ForgeType)val.forgeType.Peek(), 1)));

                    val.forgeType.Dequeue();
                    snapshot.Push((val.accessoryCount, (Queue)val.forgeType.Clone(), val.collection));
                }
            }

            Dictionary<ForgeType, int> Bump(Dictionary<ForgeType, int> collection, ForgeType forgeType, int value)
            {
                collection = collection.ToDictionary(v => v.Key, v => v.Value);
                collection[forgeType] = collection[forgeType] + value;

                return collection;
            }
        }
    }
}
