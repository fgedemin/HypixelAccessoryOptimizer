namespace WindowsUI
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.grpWeapon = new System.Windows.Forms.GroupBox();
            this.grpEnchantment = new System.Windows.Forms.GroupBox();
            this.pnlEnchantment = new System.Windows.Forms.Panel();
            this.lblDamage = new System.Windows.Forms.Label();
            this.rbRange = new System.Windows.Forms.RadioButton();
            this.rbMelee = new System.Windows.Forms.RadioButton();
            this.grpStat = new System.Windows.Forms.GroupBox();
            this.nudCombat = new System.Windows.Forms.NumericUpDown();
            this.lblStat = new System.Windows.Forms.Label();
            this.lblCombat = new System.Windows.Forms.Label();
            this.lblCritDamage = new System.Windows.Forms.Label();
            this.lblCritChance = new System.Windows.Forms.Label();
            this.lblStrength = new System.Windows.Forms.Label();
            this.grpAccessory = new System.Windows.Forms.GroupBox();
            this.cbCrystals = new System.Windows.Forms.CheckBox();
            this.cmbRedClaw = new System.Windows.Forms.ComboBox();
            this.lblRedClaw = new System.Windows.Forms.Label();
            this.lblLegendary = new System.Windows.Forms.Label();
            this.lblEpic = new System.Windows.Forms.Label();
            this.lblRare = new System.Windows.Forms.Label();
            this.lblUncommon = new System.Windows.Forms.Label();
            this.lblCommon = new System.Windows.Forms.Label();
            this.grpMisc = new System.Windows.Forms.GroupBox();
            this.cbTarantula = new System.Windows.Forms.CheckBox();
            this.nudCritGoal = new System.Windows.Forms.NumericUpDown();
            this.lblCritGoal = new System.Windows.Forms.Label();
            this.btnGenerate = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.Progress = new System.Windows.Forms.ProgressBar();
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.helpToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.efMastiff = new WindowsUI.EnchantField();
            this.ntbLegendary = new WindowsUI.NumericTextBox();
            this.ntbEpic = new WindowsUI.NumericTextBox();
            this.ntbRare = new WindowsUI.NumericTextBox();
            this.ntbUncommon = new WindowsUI.NumericTextBox();
            this.ntbCommon = new WindowsUI.NumericTextBox();
            this.ntbCritDamage = new WindowsUI.NumericTextBox();
            this.ntbCritChance = new WindowsUI.NumericTextBox();
            this.ntbStrength = new WindowsUI.NumericTextBox();
            this.ntbWeapon = new WindowsUI.NumericTextBox();
            this.grpWeapon.SuspendLayout();
            this.grpEnchantment.SuspendLayout();
            this.grpStat.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudCombat)).BeginInit();
            this.grpAccessory.SuspendLayout();
            this.grpMisc.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudCritGoal)).BeginInit();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpWeapon
            // 
            this.grpWeapon.Controls.Add(this.ntbWeapon);
            this.grpWeapon.Controls.Add(this.grpEnchantment);
            this.grpWeapon.Controls.Add(this.lblDamage);
            this.grpWeapon.Controls.Add(this.rbRange);
            this.grpWeapon.Controls.Add(this.rbMelee);
            this.grpWeapon.Location = new System.Drawing.Point(12, 30);
            this.grpWeapon.Name = "grpWeapon";
            this.grpWeapon.Size = new System.Drawing.Size(259, 229);
            this.grpWeapon.TabIndex = 0;
            this.grpWeapon.TabStop = false;
            this.grpWeapon.Text = "Weapon";
            // 
            // grpEnchantment
            // 
            this.grpEnchantment.Controls.Add(this.pnlEnchantment);
            this.grpEnchantment.Location = new System.Drawing.Point(6, 81);
            this.grpEnchantment.Name = "grpEnchantment";
            this.grpEnchantment.Size = new System.Drawing.Size(246, 142);
            this.grpEnchantment.TabIndex = 3;
            this.grpEnchantment.TabStop = false;
            this.grpEnchantment.Text = "Damage Amplifiers";
            // 
            // pnlEnchantment
            // 
            this.pnlEnchantment.AutoScroll = true;
            this.pnlEnchantment.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlEnchantment.Location = new System.Drawing.Point(3, 16);
            this.pnlEnchantment.Name = "pnlEnchantment";
            this.pnlEnchantment.Size = new System.Drawing.Size(240, 123);
            this.pnlEnchantment.TabIndex = 0;
            // 
            // lblDamage
            // 
            this.lblDamage.AutoSize = true;
            this.lblDamage.Location = new System.Drawing.Point(22, 58);
            this.lblDamage.Name = "lblDamage";
            this.lblDamage.Size = new System.Drawing.Size(47, 13);
            this.lblDamage.TabIndex = 1;
            this.lblDamage.Text = "Damage";
            // 
            // rbRange
            // 
            this.rbRange.AutoSize = true;
            this.rbRange.Checked = true;
            this.rbRange.Location = new System.Drawing.Point(140, 25);
            this.rbRange.Name = "rbRange";
            this.rbRange.Size = new System.Drawing.Size(57, 17);
            this.rbRange.TabIndex = 0;
            this.rbRange.TabStop = true;
            this.rbRange.Text = "Range";
            this.rbRange.UseVisualStyleBackColor = true;
            // 
            // rbMelee
            // 
            this.rbMelee.AutoSize = true;
            this.rbMelee.Location = new System.Drawing.Point(70, 25);
            this.rbMelee.Name = "rbMelee";
            this.rbMelee.Size = new System.Drawing.Size(54, 17);
            this.rbMelee.TabIndex = 0;
            this.rbMelee.Text = "Melee";
            this.rbMelee.UseVisualStyleBackColor = true;
            this.rbMelee.CheckedChanged += new System.EventHandler(this.RbMelee_CheckedChanged);
            // 
            // grpStat
            // 
            this.grpStat.Controls.Add(this.ntbCritDamage);
            this.grpStat.Controls.Add(this.ntbCritChance);
            this.grpStat.Controls.Add(this.ntbStrength);
            this.grpStat.Controls.Add(this.nudCombat);
            this.grpStat.Controls.Add(this.lblStat);
            this.grpStat.Controls.Add(this.lblCombat);
            this.grpStat.Controls.Add(this.lblCritDamage);
            this.grpStat.Controls.Add(this.lblCritChance);
            this.grpStat.Controls.Add(this.lblStrength);
            this.grpStat.Location = new System.Drawing.Point(12, 265);
            this.grpStat.Name = "grpStat";
            this.grpStat.Size = new System.Drawing.Size(259, 182);
            this.grpStat.TabIndex = 1;
            this.grpStat.TabStop = false;
            this.grpStat.Text = "Base Stats";
            // 
            // nudCombat
            // 
            this.nudCombat.Location = new System.Drawing.Point(118, 154);
            this.nudCombat.Maximum = new decimal(new int[] {
            50,
            0,
            0,
            0});
            this.nudCombat.Name = "nudCombat";
            this.nudCombat.ReadOnly = true;
            this.nudCombat.Size = new System.Drawing.Size(110, 20);
            this.nudCombat.TabIndex = 3;
            // 
            // lblStat
            // 
            this.lblStat.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblStat.Location = new System.Drawing.Point(3, 16);
            this.lblStat.Name = "lblStat";
            this.lblStat.Size = new System.Drawing.Size(253, 50);
            this.lblStat.TabIndex = 0;
            this.lblStat.Text = "Be sure that you aren\'t keeping any accessories in your accessory bag or inventor" +
    "y!\r\n( that includes piggy bank as well! )";
            this.lblStat.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblCombat
            // 
            this.lblCombat.AutoSize = true;
            this.lblCombat.Location = new System.Drawing.Point(31, 156);
            this.lblCombat.Name = "lblCombat";
            this.lblCombat.Size = new System.Drawing.Size(72, 13);
            this.lblCombat.TabIndex = 1;
            this.lblCombat.Text = "Combat Level";
            // 
            // lblCritDamage
            // 
            this.lblCritDamage.AutoSize = true;
            this.lblCritDamage.Location = new System.Drawing.Point(31, 128);
            this.lblCritDamage.Name = "lblCritDamage";
            this.lblCritDamage.Size = new System.Drawing.Size(81, 13);
            this.lblCritDamage.TabIndex = 1;
            this.lblCritDamage.Text = "Critical Damage";
            // 
            // lblCritChance
            // 
            this.lblCritChance.AutoSize = true;
            this.lblCritChance.Location = new System.Drawing.Point(31, 102);
            this.lblCritChance.Name = "lblCritChance";
            this.lblCritChance.Size = new System.Drawing.Size(78, 13);
            this.lblCritChance.TabIndex = 1;
            this.lblCritChance.Text = "Critical Chance";
            // 
            // lblStrength
            // 
            this.lblStrength.AutoSize = true;
            this.lblStrength.Location = new System.Drawing.Point(31, 76);
            this.lblStrength.Name = "lblStrength";
            this.lblStrength.Size = new System.Drawing.Size(47, 13);
            this.lblStrength.TabIndex = 1;
            this.lblStrength.Text = "Strength";
            // 
            // grpAccessory
            // 
            this.grpAccessory.Controls.Add(this.ntbLegendary);
            this.grpAccessory.Controls.Add(this.ntbEpic);
            this.grpAccessory.Controls.Add(this.ntbRare);
            this.grpAccessory.Controls.Add(this.ntbUncommon);
            this.grpAccessory.Controls.Add(this.ntbCommon);
            this.grpAccessory.Controls.Add(this.cbCrystals);
            this.grpAccessory.Controls.Add(this.cmbRedClaw);
            this.grpAccessory.Controls.Add(this.lblRedClaw);
            this.grpAccessory.Controls.Add(this.lblLegendary);
            this.grpAccessory.Controls.Add(this.lblEpic);
            this.grpAccessory.Controls.Add(this.lblRare);
            this.grpAccessory.Controls.Add(this.lblUncommon);
            this.grpAccessory.Controls.Add(this.lblCommon);
            this.grpAccessory.Location = new System.Drawing.Point(278, 30);
            this.grpAccessory.Name = "grpAccessory";
            this.grpAccessory.Size = new System.Drawing.Size(259, 213);
            this.grpAccessory.TabIndex = 1;
            this.grpAccessory.TabStop = false;
            this.grpAccessory.Text = "Accessory Count";
            // 
            // cbCrystals
            // 
            this.cbCrystals.Location = new System.Drawing.Point(42, 180);
            this.cbCrystals.Name = "cbCrystals";
            this.cbCrystals.Size = new System.Drawing.Size(199, 27);
            this.cbCrystals.TabIndex = 8;
            this.cbCrystals.Text = "Has Both Night and Day Crystals";
            this.cbCrystals.UseVisualStyleBackColor = true;
            // 
            // cmbRedClaw
            // 
            this.cmbRedClaw.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRedClaw.FormattingEnabled = true;
            this.cmbRedClaw.Location = new System.Drawing.Point(129, 153);
            this.cmbRedClaw.Name = "cmbRedClaw";
            this.cmbRedClaw.Size = new System.Drawing.Size(124, 21);
            this.cmbRedClaw.TabIndex = 7;
            // 
            // lblRedClaw
            // 
            this.lblRedClaw.AutoSize = true;
            this.lblRedClaw.Location = new System.Drawing.Point(14, 156);
            this.lblRedClaw.Name = "lblRedClaw";
            this.lblRedClaw.Size = new System.Drawing.Size(85, 13);
            this.lblRedClaw.TabIndex = 5;
            this.lblRedClaw.Text = "Red Claw Family";
            // 
            // lblLegendary
            // 
            this.lblLegendary.AutoSize = true;
            this.lblLegendary.Location = new System.Drawing.Point(14, 126);
            this.lblLegendary.Name = "lblLegendary";
            this.lblLegendary.Size = new System.Drawing.Size(57, 13);
            this.lblLegendary.TabIndex = 5;
            this.lblLegendary.Text = "Legendary";
            // 
            // lblEpic
            // 
            this.lblEpic.AutoSize = true;
            this.lblEpic.Location = new System.Drawing.Point(14, 100);
            this.lblEpic.Name = "lblEpic";
            this.lblEpic.Size = new System.Drawing.Size(28, 13);
            this.lblEpic.TabIndex = 5;
            this.lblEpic.Text = "Epic";
            // 
            // lblRare
            // 
            this.lblRare.AutoSize = true;
            this.lblRare.Location = new System.Drawing.Point(14, 74);
            this.lblRare.Name = "lblRare";
            this.lblRare.Size = new System.Drawing.Size(30, 13);
            this.lblRare.TabIndex = 5;
            this.lblRare.Text = "Rare";
            // 
            // lblUncommon
            // 
            this.lblUncommon.AutoSize = true;
            this.lblUncommon.Location = new System.Drawing.Point(14, 48);
            this.lblUncommon.Name = "lblUncommon";
            this.lblUncommon.Size = new System.Drawing.Size(61, 13);
            this.lblUncommon.TabIndex = 5;
            this.lblUncommon.Text = "Uncommon";
            // 
            // lblCommon
            // 
            this.lblCommon.AutoSize = true;
            this.lblCommon.Location = new System.Drawing.Point(14, 22);
            this.lblCommon.Name = "lblCommon";
            this.lblCommon.Size = new System.Drawing.Size(48, 13);
            this.lblCommon.TabIndex = 5;
            this.lblCommon.Text = "Common";
            // 
            // grpMisc
            // 
            this.grpMisc.Controls.Add(this.efMastiff);
            this.grpMisc.Controls.Add(this.cbTarantula);
            this.grpMisc.Controls.Add(this.nudCritGoal);
            this.grpMisc.Controls.Add(this.lblCritGoal);
            this.grpMisc.Location = new System.Drawing.Point(278, 249);
            this.grpMisc.Name = "grpMisc";
            this.grpMisc.Size = new System.Drawing.Size(259, 123);
            this.grpMisc.TabIndex = 2;
            this.grpMisc.TabStop = false;
            this.grpMisc.Text = "Miscellaneous";
            // 
            // cbTarantula
            // 
            this.cbTarantula.AutoSize = true;
            this.cbTarantula.Location = new System.Drawing.Point(21, 60);
            this.cbTarantula.Name = "cbTarantula";
            this.cbTarantula.Size = new System.Drawing.Size(155, 17);
            this.cbTarantula.TabIndex = 6;
            this.cbTarantula.Text = "Tarantula Helmet Equipped";
            this.cbTarantula.UseVisualStyleBackColor = true;
            // 
            // nudCritGoal
            // 
            this.nudCritGoal.Increment = new decimal(new int[] {
            5,
            0,
            0,
            0});
            this.nudCritGoal.Location = new System.Drawing.Point(160, 22);
            this.nudCritGoal.Minimum = new decimal(new int[] {
            80,
            0,
            0,
            0});
            this.nudCritGoal.Name = "nudCritGoal";
            this.nudCritGoal.ReadOnly = true;
            this.nudCritGoal.Size = new System.Drawing.Size(76, 20);
            this.nudCritGoal.TabIndex = 5;
            this.nudCritGoal.Value = new decimal(new int[] {
            80,
            0,
            0,
            0});
            // 
            // lblCritGoal
            // 
            this.lblCritGoal.AutoSize = true;
            this.lblCritGoal.Location = new System.Drawing.Point(15, 24);
            this.lblCritGoal.Name = "lblCritGoal";
            this.lblCritGoal.Size = new System.Drawing.Size(103, 13);
            this.lblCritGoal.TabIndex = 4;
            this.lblCritGoal.Text = "Critical Chance Goal";
            // 
            // btnGenerate
            // 
            this.btnGenerate.Location = new System.Drawing.Point(278, 378);
            this.btnGenerate.Name = "btnGenerate";
            this.btnGenerate.Size = new System.Drawing.Size(174, 69);
            this.btnGenerate.TabIndex = 3;
            this.btnGenerate.Text = "Generate";
            this.btnGenerate.UseVisualStyleBackColor = true;
            this.btnGenerate.Click += new System.EventHandler(this.BtnGenerate_Click);
            // 
            // btnReset
            // 
            this.btnReset.Location = new System.Drawing.Point(458, 378);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(79, 69);
            this.btnReset.TabIndex = 3;
            this.btnReset.Text = "Reset";
            this.btnReset.UseVisualStyleBackColor = true;
            this.btnReset.Click += new System.EventHandler(this.BtnReset_Click);
            // 
            // Progress
            // 
            this.Progress.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.Progress.Location = new System.Drawing.Point(0, 458);
            this.Progress.Name = "Progress";
            this.Progress.Size = new System.Drawing.Size(549, 23);
            this.Progress.TabIndex = 4;
            // 
            // backgroundWorker1
            // 
            this.backgroundWorker1.WorkerReportsProgress = true;
            this.backgroundWorker1.WorkerSupportsCancellation = true;
            this.backgroundWorker1.DoWork += new System.ComponentModel.DoWorkEventHandler(this.BackgroundWorker1_DoWork);
            this.backgroundWorker1.ProgressChanged += new System.ComponentModel.ProgressChangedEventHandler(this.BackgroundWorker1_ProgressChanged);
            this.backgroundWorker1.RunWorkerCompleted += new System.ComponentModel.RunWorkerCompletedEventHandler(this.BackgroundWorker1_RunWorkerCompleted);
            // 
            // menuStrip1
            // 
            this.menuStrip1.BackColor = System.Drawing.Color.White;
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.helpToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.RenderMode = System.Windows.Forms.ToolStripRenderMode.Professional;
            this.menuStrip1.Size = new System.Drawing.Size(549, 24);
            this.menuStrip1.TabIndex = 5;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // helpToolStripMenuItem
            // 
            this.helpToolStripMenuItem.Name = "helpToolStripMenuItem";
            this.helpToolStripMenuItem.Size = new System.Drawing.Size(44, 20);
            this.helpToolStripMenuItem.Text = "Help";
            this.helpToolStripMenuItem.Click += new System.EventHandler(this.HelpToolStripMenuItem_Click);
            // 
            // efMastiff
            // 
            this.efMastiff.Checked = true;
            this.efMastiff.Enchant = ((System.Collections.Generic.KeyValuePair<string, double>)(resources.GetObject("efMastiff.Enchant")));
            this.efMastiff.FieldText = "Mastiff Health";
            this.efMastiff.Group = null;
            this.efMastiff.IsUnique = false;
            this.efMastiff.Location = new System.Drawing.Point(17, 83);
            this.efMastiff.MinimumSize = new System.Drawing.Size(200, 25);
            this.efMastiff.Name = "efMastiff";
            this.efMastiff.Size = new System.Drawing.Size(219, 26);
            this.efMastiff.TabIndex = 7;
            // 
            // ntbLegendary
            // 
            this.ntbLegendary.IsBounded = false;
            this.ntbLegendary.IsInteger = true;
            this.ntbLegendary.Location = new System.Drawing.Point(129, 123);
            this.ntbLegendary.MaxValue = 100D;
            this.ntbLegendary.Name = "ntbLegendary";
            this.ntbLegendary.Size = new System.Drawing.Size(124, 20);
            this.ntbLegendary.TabIndex = 10;
            this.ntbLegendary.Text = "0";
            this.ntbLegendary.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // ntbEpic
            // 
            this.ntbEpic.IsBounded = false;
            this.ntbEpic.IsInteger = true;
            this.ntbEpic.Location = new System.Drawing.Point(129, 97);
            this.ntbEpic.MaxValue = 100D;
            this.ntbEpic.Name = "ntbEpic";
            this.ntbEpic.Size = new System.Drawing.Size(124, 20);
            this.ntbEpic.TabIndex = 10;
            this.ntbEpic.Text = "0";
            this.ntbEpic.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // ntbRare
            // 
            this.ntbRare.IsBounded = false;
            this.ntbRare.IsInteger = true;
            this.ntbRare.Location = new System.Drawing.Point(129, 71);
            this.ntbRare.MaxValue = 100D;
            this.ntbRare.Name = "ntbRare";
            this.ntbRare.Size = new System.Drawing.Size(124, 20);
            this.ntbRare.TabIndex = 10;
            this.ntbRare.Text = "0";
            this.ntbRare.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // ntbUncommon
            // 
            this.ntbUncommon.IsBounded = false;
            this.ntbUncommon.IsInteger = true;
            this.ntbUncommon.Location = new System.Drawing.Point(129, 45);
            this.ntbUncommon.MaxValue = 100D;
            this.ntbUncommon.Name = "ntbUncommon";
            this.ntbUncommon.Size = new System.Drawing.Size(124, 20);
            this.ntbUncommon.TabIndex = 10;
            this.ntbUncommon.Text = "0";
            this.ntbUncommon.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // ntbCommon
            // 
            this.ntbCommon.IsBounded = false;
            this.ntbCommon.IsInteger = true;
            this.ntbCommon.Location = new System.Drawing.Point(129, 19);
            this.ntbCommon.MaxValue = 100D;
            this.ntbCommon.Name = "ntbCommon";
            this.ntbCommon.Size = new System.Drawing.Size(124, 20);
            this.ntbCommon.TabIndex = 9;
            this.ntbCommon.Text = "0";
            this.ntbCommon.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // ntbCritDamage
            // 
            this.ntbCritDamage.IsBounded = false;
            this.ntbCritDamage.IsInteger = false;
            this.ntbCritDamage.Location = new System.Drawing.Point(118, 125);
            this.ntbCritDamage.MaxValue = 100D;
            this.ntbCritDamage.Name = "ntbCritDamage";
            this.ntbCritDamage.Size = new System.Drawing.Size(110, 20);
            this.ntbCritDamage.TabIndex = 6;
            this.ntbCritDamage.Text = "0";
            this.ntbCritDamage.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // ntbCritChance
            // 
            this.ntbCritChance.IsBounded = true;
            this.ntbCritChance.IsInteger = false;
            this.ntbCritChance.Location = new System.Drawing.Point(118, 99);
            this.ntbCritChance.MaxValue = 100D;
            this.ntbCritChance.Name = "ntbCritChance";
            this.ntbCritChance.Size = new System.Drawing.Size(110, 20);
            this.ntbCritChance.TabIndex = 5;
            this.ntbCritChance.Text = "0";
            this.ntbCritChance.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // ntbStrength
            // 
            this.ntbStrength.IsBounded = false;
            this.ntbStrength.IsInteger = false;
            this.ntbStrength.Location = new System.Drawing.Point(118, 73);
            this.ntbStrength.MaxValue = 100D;
            this.ntbStrength.Name = "ntbStrength";
            this.ntbStrength.Size = new System.Drawing.Size(110, 20);
            this.ntbStrength.TabIndex = 4;
            this.ntbStrength.Text = "0";
            this.ntbStrength.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // ntbWeapon
            // 
            this.ntbWeapon.IsBounded = false;
            this.ntbWeapon.IsInteger = false;
            this.ntbWeapon.Location = new System.Drawing.Point(77, 55);
            this.ntbWeapon.MaxValue = 100D;
            this.ntbWeapon.Name = "ntbWeapon";
            this.ntbWeapon.Size = new System.Drawing.Size(158, 20);
            this.ntbWeapon.TabIndex = 4;
            this.ntbWeapon.Text = "0";
            this.ntbWeapon.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(549, 481);
            this.Controls.Add(this.grpMisc);
            this.Controls.Add(this.grpAccessory);
            this.Controls.Add(this.Progress);
            this.Controls.Add(this.btnReset);
            this.Controls.Add(this.btnGenerate);
            this.Controls.Add(this.grpStat);
            this.Controls.Add(this.grpWeapon);
            this.Controls.Add(this.menuStrip1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MainMenuStrip = this.menuStrip1;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Hypixel Accessory Optimizer";
            this.grpWeapon.ResumeLayout(false);
            this.grpWeapon.PerformLayout();
            this.grpEnchantment.ResumeLayout(false);
            this.grpStat.ResumeLayout(false);
            this.grpStat.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudCombat)).EndInit();
            this.grpAccessory.ResumeLayout(false);
            this.grpAccessory.PerformLayout();
            this.grpMisc.ResumeLayout(false);
            this.grpMisc.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudCritGoal)).EndInit();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox grpWeapon;
        private System.Windows.Forms.GroupBox grpEnchantment;
        private System.Windows.Forms.Label lblDamage;
        private System.Windows.Forms.RadioButton rbRange;
        private System.Windows.Forms.RadioButton rbMelee;
        private System.Windows.Forms.GroupBox grpStat;
        private System.Windows.Forms.NumericUpDown nudCombat;
        private System.Windows.Forms.Label lblStat;
        private System.Windows.Forms.Label lblCombat;
        private System.Windows.Forms.Label lblCritDamage;
        private System.Windows.Forms.Label lblCritChance;
        private System.Windows.Forms.Label lblStrength;
        private System.Windows.Forms.GroupBox grpAccessory;
        private System.Windows.Forms.CheckBox cbCrystals;
        private System.Windows.Forms.ComboBox cmbRedClaw;
        private System.Windows.Forms.Label lblRedClaw;
        private System.Windows.Forms.Label lblLegendary;
        private System.Windows.Forms.Label lblEpic;
        private System.Windows.Forms.Label lblRare;
        private System.Windows.Forms.Label lblUncommon;
        private System.Windows.Forms.Label lblCommon;
        private System.Windows.Forms.GroupBox grpMisc;
        private System.Windows.Forms.CheckBox cbTarantula;
        private System.Windows.Forms.NumericUpDown nudCritGoal;
        private System.Windows.Forms.Label lblCritGoal;
        private System.Windows.Forms.Button btnGenerate;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.ProgressBar Progress;
        private System.Windows.Forms.Panel pnlEnchantment;
        private NumericTextBox ntbWeapon;
        private NumericTextBox ntbCritDamage;
        private NumericTextBox ntbCritChance;
        private NumericTextBox ntbStrength;
        private NumericTextBox ntbLegendary;
        private NumericTextBox ntbEpic;
        private NumericTextBox ntbRare;
        private NumericTextBox ntbUncommon;
        private NumericTextBox ntbCommon;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem helpToolStripMenuItem;
        private EnchantField efMastiff;
    }
}

