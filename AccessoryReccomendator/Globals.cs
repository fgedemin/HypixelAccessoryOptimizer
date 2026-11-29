using System.Collections.Generic;
using System.Text;

namespace AccessoryReccomendator
{
    public class Globals
    {
        internal static Dictionary<ForgeType, Dictionary<RarityType, Stat?>> Forges = new Dictionary<ForgeType, Dictionary<RarityType, Stat?>>()
        {
            {
                ForgeType.Forceful, new Dictionary<RarityType, Stat?>()
                {
                    { RarityType.Common,    new Stat(  2,  0,  0 ) },
                    { RarityType.Uncommon,  new Stat(  4,  0,  0 ) },
                    { RarityType.Rare,      new Stat(  7,  0,  0 ) },
                    { RarityType.Epic,      new Stat( 10,  0,  0 ) },
                    { RarityType.Legendary, new Stat( 15,  0,  0 ) }
                }
            },
            {
                ForgeType.Itchy, new Dictionary<RarityType, Stat?>()
                {
                    { RarityType.Common,    new Stat(  1,  0,  3 ) },
                    { RarityType.Uncommon,  new Stat(  2,  0,  5 ) },
                    { RarityType.Rare,      new Stat(  2,  0,  8 ) },
                    { RarityType.Epic,      new Stat(  3,  0, 12 ) },
                    { RarityType.Legendary, new Stat(  5,  0, 15 ) },
                }
            },
            {
                ForgeType.Godly, new Dictionary<RarityType, Stat?>()
                {
                    { RarityType.Common,    new Stat(  1,  1,  1 ) },
                    { RarityType.Uncommon,  new Stat(  2,  2,  2 ) },
                    { RarityType.Rare,      new Stat(  4,  2,  3 ) },
                    { RarityType.Epic,      new Stat(  7,  3,  6 ) },
                    { RarityType.Legendary, new Stat( 10,  5,  8 ) },
                }
            },
            {
                ForgeType.Strong, new Dictionary<RarityType, Stat?>()
                {
                    { RarityType.Common,    new Stat(  1,  0,  1 ) },
                    { RarityType.Uncommon,  new Stat(  2,  0,  2 ) },
                    { RarityType.Rare,      new Stat(  4,  0,  4 ) },
                    { RarityType.Epic,      new Stat(  7,  0,  7 ) },
                    { RarityType.Legendary, new Stat( 10,  0, 10 ) },
                }
            }
        };

        public static Dictionary<string, KeyValuePair<string, double>[]> DropDownValues = new Dictionary<string, KeyValuePair<string, double>[]>()
        {
            { 
                "VANILLA_MELEE", new KeyValuePair<string, double>[]
                {
                    new KeyValuePair<string, double>("Sharpness", 5),
                    new KeyValuePair<string, double>("Smite", 8),
                    new KeyValuePair<string, double>("Bane of Arthropods",8)
                }
            },
            { 
                "VANILLA_RANGE", new KeyValuePair<string, double>[]
                {
                    new KeyValuePair<string, double>("Power", 8)
                }
            },
            { 
                "CUSTOM_MELEE", new KeyValuePair<string, double>[]
                {
                    new KeyValuePair<string, double>("Cubism", 10),
                    new KeyValuePair<string, double>("Impaling", 12.5),
                    new KeyValuePair<string, double>("Ender Slayer", 12)
                }
            },
            { 
                "CUSTOM_RANGE", new KeyValuePair<string, double>[]
                {
                    new KeyValuePair<string, double>("Cubism", 10),
                    new KeyValuePair<string, double>("Impaling", 12.5),
                    new KeyValuePair<string, double>("Dragon Hunter", 8)
                }
            },
            { 
                "EXTRAS_MELEE", new KeyValuePair<string, double>[]
                {
                    new KeyValuePair<string, double>("First Strike", 25),
                    new KeyValuePair<string, double>("Execute", 0.2)
                }
            },
            { 
                "EXTRAS_RANGE", new KeyValuePair<string, double>[]
                { 
                    new KeyValuePair<string, double>("Aiming", 1)
                }
            },
            { 
                "REDCLAW", new KeyValuePair<string, double>[]
                {
                    new KeyValuePair<string, double>("None", 0),
                    new KeyValuePair<string, double>("Talisman", 1),
                    new KeyValuePair<string, double>("Ring", 3),
                    new KeyValuePair<string, double>("Artifact", 5)
                }
            }
        };

        public static StringBuilder sb = new StringBuilder();
    }
}
