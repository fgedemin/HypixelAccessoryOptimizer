using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using AccessoryReccomendator;

namespace WindowsUI
{
    public partial class Form2 : Form
    {
        private readonly OutputArguments args;
        private Stat? bonus_stat;
        private Stat total_stat;

        public Form2()
        {
            InitializeComponent();
        }

        public Form2(OutputArguments output) : this()
        {
            args = output;
            bonus_stat = output.Accessories.Select(x => x.Stat).Aggregate((a, b) => a + b);
            total_stat = bonus_stat.GetValueOrDefault() + args.Arguments.Stat;
            label4.Text = total_stat.Strength.ToString();
            label6.Text = total_stat.CriticalChance.ToString();
            label7.Text = total_stat.CriticalDamage.ToString();

            SetDamage();

            foreach(var accessory in output.Accessories.Reverse())
            {
                if (accessory.ToString() == null) continue;
                #pragma warning disable IDE0068 // Use recommended dispose pattern
                panel1.Controls.Add(new Label { Text = accessory.ToString(), Dock = DockStyle.Top, BorderStyle = BorderStyle.Fixed3D, TextAlign = ContentAlignment.MiddleCenter, BackColor = accessory.RarityType switch { RarityType.Common => SystemColors.ControlLight, RarityType.Uncommon => Color.PaleGreen, RarityType.Rare => Color.SkyBlue, RarityType.Epic => Color.MediumSlateBlue, RarityType.Legendary => Color.Gold, _ => Color.Empty } });
                #pragma warning restore IDE0068 // Use recommended dispose pattern
            }
        }

        private void CheckBox1_CheckedChanged(object sender, EventArgs e)
        {

            SetDamage();
        }

        private void SetDamage()
        {
            var ench = (args.Arguments.CombatLevel * 4) + args.Arguments.EnchantModifier;
            label3.Text = AccessoryRecommendator.Damage(args.Arguments.WeaponDamage, args.Arguments.Stat, ench, checkBox1.Checked ? bonus_stat : null, checkBox1.Checked ? args.Arguments.RedClaw : 0, checkBox1.Checked ? args.Arguments.HasCrystals ? 5 : 0 : 0, args.Arguments.IsWearingTarantula, IsCrit: false, HasMastiff: args.Arguments.MastiffHealth.Key, Health: args.Arguments.MastiffHealth.Value).ToString("N0");
            label5.Text = AccessoryRecommendator.Damage(args.Arguments.WeaponDamage, args.Arguments.Stat, ench, checkBox1.Checked ? bonus_stat : null, checkBox1.Checked ? args.Arguments.RedClaw : 0, checkBox1.Checked ? args.Arguments.HasCrystals ? 5 : 0 : 0, args.Arguments.IsWearingTarantula, HasMastiff: args.Arguments.MastiffHealth.Key, Health: args.Arguments.MastiffHealth.Value).ToString("N0");
        }
    }
}
