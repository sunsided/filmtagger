using System;
using System.Diagnostics;
using System.Globalization;
using System.Windows.Forms;
using FilmTagger.elements;
using FilmTagger.elements.@base;
using FilmTagger.Properties;

namespace FilmTagger.gui.winforms
{
    /// <summary>
    /// Dialog to create a lens definition
    /// </summary>
    public sealed partial class LensForm : Form
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="LensForm"/> class.
        /// </summary>
        public LensForm()
        {
            InitializeComponent();
            textBoxMaxMaxAperture.AllowFloatingPoint = true;
            textBoxMinMaxAperture.AllowFloatingPoint = true;
            SetLensDefinition(null);
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="LensForm"/> class.
        /// </summary>
        /// <param name="lens">The lens definition.</param>
        public LensForm(Lens lens)
            : this()
        {
            Lens = lens;
            EditMode = true;
        }

        /// <summary>
        /// Gets or sets a value indicating whether the form is in edit mode
        /// </summary>
        /// <value><c>true</c> if the form is in edit mode; otherwise, <c>false</c>.</value>
        public bool EditMode { get; private set; }

        /// <summary>
        /// Sets the lens definition.
        /// </summary>
        /// <param name="lens">The lens.</param>
        private void SetLensDefinition(Lens lens)
        {
            if (lens != null)
            {
                checkBoxNameAsTag.Checked = lens.UseNameAsTag;
                checkBoxPrimeLens.Checked = lens.IsPrime;
                textBoxLensName.Text = lens.Name;
                textBoxLensName.Focus();
                textBoxLensName.SelectAll();

                textBoxMinFocalLength.Text = lens.MinFocalLength.ToString(CultureInfo.InvariantCulture);
                textBoxMaxFocalLength.Text = lens.MaxFocalLength.ToString(CultureInfo.InvariantCulture);
                textBoxMinMaxAperture.Text = lens.MinApertureValue.ToString("0.0", CultureInfo.InvariantCulture);
                textBoxMaxMaxAperture.Text = lens.MaxApertureValue.ToString("0.0", CultureInfo.InvariantCulture);
                tagTextBox.SetKeywords(lens);
            }
            else
            {
                checkBoxNameAsTag.Checked = false;
                checkBoxPrimeLens.Checked = false;
                textBoxMinFocalLength.Text = Resources.NewLensMinFocalLength;
                textBoxMaxFocalLength.Text = Resources.NewLensMaxFocalLength;
                textBoxMinMaxAperture.Text = Resources.NewLensMinAperture;
                textBoxMaxMaxAperture.Text = Resources.NewLensMaxAperture;

                textBoxLensName.Text = Resources.NewLensName;
                textBoxLensName.Focus();
                textBoxLensName.SelectAll();

                tagTextBox.Clear();
            }
        }

        /// <summary>
        /// Composes the lens definition from GUI.
        /// </summary>
        /// <returns></returns>
        private Lens ComposeLensDefinitionFromGUI()
        {
            string lensName = textBoxLensName.Text.Trim();
            bool isPrime = checkBoxPrimeLens.Checked;

            // Check name
            if(String.IsNullOrEmpty(lensName))
            {
                if (MessageBox.Show(this, Resources.ErrorNameMustNotBeEmpty, Resources.MessageBoxLensNameTitle, MessageBoxButtons.OKCancel, MessageBoxIcon.Error) == DialogResult.OK)
                {
                    textBoxLensName.Focus();
                    textBoxLensName.SelectAll();
                }
                return null;
            }

            // Parse minimum focal length
            int minFocalLength = textBoxMinFocalLength.GetAsInt32();
            if (minFocalLength == 0)
            {
                if( MessageBox.Show(this, Resources.ErrorMinFocalLengthInvalid, Resources.MessageBoxFocalLengthTitle, MessageBoxButtons.OKCancel, MessageBoxIcon.Error) == DialogResult.OK)
                {
                    textBoxMinFocalLength.Focus();
                    textBoxMinFocalLength.SelectAll();
                }
                return null;
            }

            // Parse maximum focal length
            int maxFocalLength = textBoxMaxFocalLength.GetAsInt32();
            if (!isPrime && maxFocalLength == 0)
            {
                if (MessageBox.Show(this, Resources.ErrorMaxFocalLengthInvalid, Resources.MessageBoxFocalLengthTitle, MessageBoxButtons.OKCancel, MessageBoxIcon.Error) == DialogResult.OK)
                {
                    textBoxMaxFocalLength.Focus();
                    textBoxMaxFocalLength.SelectAll();
                }
                return null;
            }

            // Parse smallest aperture value
            float maxAperture = textBoxMinMaxAperture.GetAsFloat();
            if (maxAperture == 0.0F)
            {
                if (MessageBox.Show(this, Resources.ErrorApertureFormatInvalid, Resources.MessageBoxApertureTitle, MessageBoxButtons.OKCancel, MessageBoxIcon.Error) == DialogResult.OK)
                {
                    textBoxMinMaxAperture.Focus();
                    textBoxMinMaxAperture.SelectAll();
                }
                return null;
            }

            // Parse largest aperture value
            float minAperture = textBoxMaxMaxAperture.GetAsFloat();
            if (!isPrime && minAperture == 0.0F)
            {
                if (MessageBox.Show(this, Resources.ErrorApertureFormatInvalid, Resources.MessageBoxApertureTitle, MessageBoxButtons.OKCancel, MessageBoxIcon.Error) == DialogResult.OK)
                {
                    textBoxMaxMaxAperture.Focus();
                    textBoxMaxMaxAperture.SelectAll();
                }
                return null;
            }

            // Get the tags
            string[] tags = tagTextBox.Keywords;

            // Compose
            Lens lens;
            if (isPrime) lens = new Lens(lensName, minFocalLength, (float) Math.Round(maxAperture, 1));
            else lens = new Lens(lensName, minFocalLength, maxFocalLength, (float) Math.Round(maxAperture, 1), (float) Math.Round(minAperture, 1));

            // Set common values and tags
            lens.UseNameAsTag = checkBoxNameAsTag.Checked;
            lens.AddTags(tags);
            return lens;
        }

        /// <summary>
        /// The lens definition.
        /// </summary>
        private Lens _lens;

        /// <summary>
        /// Gets or sets the lens definition.
        /// </summary>
        /// <value>The lens.</value>
        public Lens Lens
        {
            get { return _lens; }
            set
            {
                if(_lens == value) return;
                _lens = value;
                SetLensDefinition(value);
            }
        }

        /// <summary>
        /// Handles the CheckedChanged event of the checkBoxPrimeLens control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="System.EventArgs"/> instance containing the event data.</param>
        private void CheckBoxPrimeLensCheckedChanged(object sender, EventArgs e)
        {
            if(checkBoxPrimeLens.Checked)
            {
                labelFocalLengthDash.Text = Resources.LensFormPrimeUnit;
                textBoxMaxFocalLength.Visible = false;
                labelFocalLengthUnit.Visible = false;
                textBoxMaxMaxAperture.Visible = false;
                labelApertureDash.Visible = false;
            }
            else
            {
                labelFocalLengthDash.Text = Resources.LensFormPrimeDash;
                textBoxMaxFocalLength.Visible = true;
                labelFocalLengthUnit.Visible = true;
                textBoxMaxMaxAperture.Visible = true;
                labelApertureDash.Visible = true;
            }
        }

        /// <summary>
        /// Handles the Click event of the buttonOK control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="System.EventArgs"/> instance containing the event data.</param>
        private void ButtonOkClick(object sender, EventArgs e)
        {
            Lens lens = ComposeLensDefinitionFromGUI();
            if (lens != null)
            {
                // TODO: Check if there already is a lens with that name and prepend a number
                if (!EditMode && Lens.Manager.NameExists(lens.Name))
                {
                    string newName = NamedElementWithTags.SuggestNewName(Lens.Manager, lens.Name);
                    Debugger.Break();
                }

                Lens = lens;
                DialogResult = DialogResult.Cancel;
                Close();
            }
        }

        /// <summary>
        /// Handles the Click event of the buttonCancel control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="System.EventArgs"/> instance containing the event data.</param>
        private void ButtonCancelClick(object sender, EventArgs e)
        {
            // TODO: Add message box (cancel after changing values)
            DialogResult = DialogResult.Cancel;
            Close();
        }

        /// <summary>
        /// Handles the KeyPress event of the textBoxMinMaxAperture control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="System.Windows.Forms.KeyPressEventArgs"/> instance containing the event data.</param>
        private void TextBoxMinMaxApertureKeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == ',') e.KeyChar = '.';
        }

        /// <summary>
        /// Handles the KeyPress event of the textBoxMinMaxAperture control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="System.Windows.Forms.KeyPressEventArgs"/> instance containing the event data.</param>
        private void TextBoxMaxMaxApertureKeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == ',') e.KeyChar = '.';
        }

        /// <summary>
        /// Handles the KeyPress event of the textBoxMinFocalLength control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="System.Windows.Forms.KeyPressEventArgs"/> instance containing the event data.</param>
        private void TextBoxMinFocalLengthKeyPress(object sender, KeyPressEventArgs e)
        {
            if(e.KeyChar == '.' || e.KeyChar == ',') e.Handled = true;
        }

        /// <summary>
        /// Handles the KeyPress event of the textBoxMaxFocalLength control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="System.Windows.Forms.KeyPressEventArgs"/> instance containing the event data.</param>
        private void TextBoxMaxFocalLengthKeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == '.' || e.KeyChar == ',') e.Handled = true;
        }
    }
}
