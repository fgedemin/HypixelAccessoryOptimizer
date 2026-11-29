using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Forms;

namespace WindowsUI
{
    public partial class EnchantField : UserControl
    {
        private KeyValuePair<string, double> enchant;

        public EnchantField()
        {
            InitializeComponent();
        }

        public EnchantField(KeyValuePair<string, double> enchant, bool isUnique = false, string group = null) : this()
        {
            Enchant = enchant;
            FieldText = enchant.Key;
            Dock = DockStyle.Top;

            IsUnique = isUnique;
            Group = group;
        }

        [Category("Behavior")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public string FieldText
        {
            get => checkBox1.Text;
            set => checkBox1.Text = value;
        }

        [Category("Behavior")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public KeyValuePair<string, double> Enchant
        {
            get => enchant;
            set => enchant = value;
        }

        public int TextValue
        {
            get => Convert.ToInt32(numericTextBox1.Text);
        }
        private void CheckBox1_CheckedChanged(object sender, EventArgs e)
        {
            numericTextBox1.Visible = checkBox1.Checked;
            numericTextBox1.Text = (checkBox1.Checked ? 1 : 0).ToString();

            if (IsUnique)
                if (checkBox1.Checked)
                    foreach (Control ctrl in Parent.Controls)
                        if (ctrl is EnchantField && !ctrl.Equals(this))
                            if ((ctrl as EnchantField).Group == Group)
                                (ctrl as EnchantField).Checked = false;
        }

        private void NumericTextBox1_Leave(object sender, EventArgs e)
        {
            if (double.Parse(numericTextBox1.Text) == 0) checkBox1.Checked = false;
        }

        [Category("Behavior")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public bool Checked
        {
            get => checkBox1.Checked;
            set => checkBox1.Checked = value;
        }

        [Category("Behavior")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]

        public bool IsUnique { get; set; }
        [Category("Behavior")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public string Group { get; set; }

        [Browsable(false)]
        public (KeyValuePair<string, double> enchantment, int level) Value
            => (enchant, TextValue);
    }
}
