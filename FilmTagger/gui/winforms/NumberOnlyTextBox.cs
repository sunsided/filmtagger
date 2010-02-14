using System;
using System.ComponentModel;
using System.Globalization;
using System.Windows.Forms;

namespace FilmTagger.gui.winforms
{
    /// <summary>
    /// TextBox that only allows input of numbers
    /// </summary>
    [Browsable(true), DesignTimeVisible(true)]
    public sealed class NumberOnlyTextBox : TextBox
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NumberOnlyTextBox"/> class.
        /// </summary>
        public NumberOnlyTextBox() {}

        /// <summary>
        /// Initializes a new instance of the <see cref="NumberOnlyTextBox"/> class.
        /// </summary>
        /// <param name="allowFloatingPoint">if set to <c>true</c> floating point input is allowed.</param>
        public NumberOnlyTextBox(bool allowFloatingPoint)
        {
            AllowFloatingPoint = allowFloatingPoint;
        }

        /// <summary>
        /// Gets or sets a value indicating whether [allow float].
        /// </summary>
        /// <value><c>true</c> if floating point input is allowed; otherwise, <c>false</c>.</value>
        public bool AllowFloatingPoint { get; set; }

        /// <summary>
        /// Raises the <see cref="E:System.Windows.Forms.Control.KeyPress"/> event.
        /// </summary>
        /// <param name="e">A <see cref="T:System.Windows.Forms.KeyPressEventArgs"/> that contains the event data.</param>
        protected override void OnKeyPress(KeyPressEventArgs e)
        {
            if (!Char.IsControl(e.KeyChar) && !Char.IsDigit(e.KeyChar))
            {
                e.Handled = true;

                // Check for floating point mode
                if(AllowFloatingPoint)
                {
                    if(e.KeyChar == ',' || e.KeyChar == '.')
                    {
                        e.KeyChar = '.';
                        e.Handled = Text.Contains(".");
                    }
                }
            }
            if(!e.Handled) base.OnKeyPress(e);
        }

        /// <summary>
        /// Gets the Text as Int32.
        /// </summary>
        /// <returns></returns>
        public int GetAsInt32()
        {
            return (int) Math.Floor(GetAsFloat());
        }

        /// <summary>
        /// Gets the Text as float.
        /// </summary>
        /// <returns></returns>
        public float GetAsFloat()
        {
            float value;
            if (Single.TryParse(Text, NumberStyles.Any, CultureInfo.InvariantCulture, out value)) return value;
            return 0.0F;
        }
    }
}
