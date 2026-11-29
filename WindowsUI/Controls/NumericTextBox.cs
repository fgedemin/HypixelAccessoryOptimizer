using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsUI
{
    class NumericTextBox : TextBox
    {
        public NumericTextBox() : base()
        {
            Text = 0.ToString();
            KeyPress += NumericTextBox_KeyPress;
            Leave += NumericTextBox_Leave;
        }

        private void NumericTextBox_Leave(object sender, EventArgs e)
        {
            Text = string.IsNullOrWhiteSpace(Text) ? 0.ToString() : IsBounded && Convert.ToDouble(Text) > MaxValue ? (IsInteger ? (int)MaxValue : MaxValue).ToString() : Text;
        }

        private void NumericTextBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (IsInteger)
            {
                if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                    e.Handled = true;
            }
            else
            {
                if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
                    e.Handled = true;

                if ((e.KeyChar == '.') && ((sender as TextBox).Text.IndexOf('.') > -1))
                    e.Handled = true;
            }
        }

        [Category("Behavior")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public bool IsInteger { get; set; }

        [Category("Behavior"), Description("Makes the Input Bounded by Maximum Value.")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public bool IsBounded { get; set; }

        [Category("Behavior"), Description("Sets the Maximum Value. Converts the MaxValue to Integer if IsInteger is set to true.")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public double MaxValue { get; set; } = 100;

        public void DefaultValue(int val = 0)
        {
            Text = val.ToString();
        }
    }
}
