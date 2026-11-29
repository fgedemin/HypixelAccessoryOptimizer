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
    public partial class Form1 : Form
    {
        private readonly InputArguments args;
        private TimeSpan ts;

        public Form1()
        {
            InitializeComponent();

            rbMelee.Checked = true;
            rbRange.Checked = false;
            cmbRedClaw.DataSource = Globals.DropDownValues["REDCLAW"];
            cmbRedClaw.DisplayMember = "Key";
            cmbRedClaw.ValueMember = "Value";

            args = new InputArguments();
        }

        private void RbMelee_CheckedChanged(object sender, EventArgs e)
        {
            pnlEnchantment.Controls.Clear();

            foreach (var ench in Globals.DropDownValues[$"EXTRAS_{(rbMelee.Checked ? "MELEE" : "RANGE")}"].Reverse())
                pnlEnchantment.Controls.Add(new EnchantField(ench, true, "EXTRAS"));

            foreach (var ench in Globals.DropDownValues[$"CUSTOM_{(rbMelee.Checked ? "MELEE" : "RANGE")}"].Reverse())
                pnlEnchantment.Controls.Add(new EnchantField(ench, true, "CUSTOM"));

            foreach (var ench in Globals.DropDownValues[$"VANILLA_{(rbMelee.Checked ? "MELEE" : "RANGE")}"].Reverse())
                pnlEnchantment.Controls.Add(new EnchantField(ench, true, "VANILLA"));
        }

        private void BtnReset_Click(object sender, EventArgs e)
        {
            ntbWeapon.DefaultValue();
            ntbStrength.DefaultValue();
            ntbCritChance.DefaultValue();
            ntbCritDamage.DefaultValue();
            ntbCommon.DefaultValue();
            ntbUncommon.DefaultValue();
            ntbRare.DefaultValue();
            ntbEpic.DefaultValue();
            ntbLegendary.DefaultValue();
            cbCrystals.Checked = false;
            cbTarantula.Checked = false;
           
            nudCombat.Value = nudCombat.Minimum;
            nudCritGoal.Value = nudCritGoal.Minimum;

            foreach(Control c in pnlEnchantment.Controls)
                if (c is EnchantField)
                    (c as EnchantField).Checked = false;

            rbMelee.Checked = true;
            rbRange.Checked = false;

            cmbRedClaw.SelectedIndex = 0;
        }

        private void BtnGenerate_Click(object sender, EventArgs e)
        {

            if(backgroundWorker1.IsBusy)
            {
                backgroundWorker1.CancelAsync();
            }
            else
            {
                args.CombatLevel = (int)nudCombat.Value;
                args.Count[RarityType.Common] = int.Parse(ntbCommon.Text);
                args.Count[RarityType.Uncommon] = int.Parse(ntbUncommon.Text);
                args.Count[RarityType.Rare] = int.Parse(ntbRare.Text);
                args.Count[RarityType.Epic] = int.Parse(ntbEpic.Text);
                args.Count[RarityType.Legendary] = int.Parse(ntbLegendary.Text);
                args.SelectedEnchantments = pnlEnchantment.Controls.OfType<EnchantField>().Where(x => x.Checked).Select(x => x.Value).ToList();
                args.CritGoal = (int)nudCritGoal.Value;
                args.HasCrystals = cbCrystals.Checked;
                args.IsWearingTarantula = cbTarantula.Checked;
                args.RedClaw = Convert.ToInt32(cmbRedClaw.SelectedValue);
                args.Stat = new Stat(double.Parse(ntbStrength.Text), double.Parse(ntbCritChance.Text), double.Parse(ntbCritDamage.Text));
                args.WeaponDamage = double.Parse(ntbWeapon.Text);
                args.MastiffHealth = new KeyValuePair<bool, int>(efMastiff.Checked, efMastiff.TextValue);

                btnGenerate.Text = "Cancel";
                EnableControls(false);
                backgroundWorker1.RunWorkerAsync(args);
            }
        }

        private void BackgroundWorker1_DoWork(object sender, DoWorkEventArgs e)
        {
            e.Result = AccessoryRecommendator.Generate(sender, e);
        }

        private void BackgroundWorker1_ProgressChanged(object sender, ProgressChangedEventArgs e)
        {
            Progress.Value = e.ProgressPercentage;
            ts = (TimeSpan)e.UserState;

            Text = $"Hypixel Accessory Optimizer {(ts.TotalSeconds >= 1 ? $"[{(ts.Days != 0 ? $"{ts.Days}d " : null)}{(ts.Hours != 0 ? $"{ts.Hours}h " : null)}{(ts.Minutes != 0 ? $"{ts.Minutes}m " : null)}{(ts.Seconds != 0 ? $"{ts.Seconds}s " : null)}left]" : null)}";
        }

        private void BackgroundWorker1_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            try
            {
                if (!e.Cancelled && e.Error != null) MessageBox.Show(e.Error.Message);
                else if (!e.Cancelled && e.Error == null)
                {
                    if (e.Result == null)
                    {
                        MessageBox.Show("No Talismans Found!");
                    }
                    else
                    {
                        using Form2 f2 = new Form2((OutputArguments)e.Result);
                        f2.ShowDialog();
                    }
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show(e.Error.Message);
            }

            EnableControls(true);
            btnGenerate.Text = "Generate";
            Text = "Hypixel Accessory Optimizer";
            Progress.Value = 0;
            GC.Collect();
        }

        private void EnableControls(bool state)
        {
            grpWeapon.Enabled = state;
            grpStat.Enabled = state;
            grpAccessory.Enabled = state;
            grpMisc.Enabled = state;
            btnReset.Enabled = state;
        }

        private void HelpToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using Form3 _ = new Form3();
            _.ShowDialog();
        }
    }
}
