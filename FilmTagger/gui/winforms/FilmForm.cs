using System;
using System.Globalization;
using System.Windows.Forms;

namespace FilmTagger.gui.winforms
{
    /// <summary>
    /// Dialog to create a lens definition
    /// </summary>
    public sealed partial class FilmForm : Form
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="LensForm"/> class.
        /// </summary>
        public FilmForm()
        {
            InitializeComponent();
            SetFilmDefinition(null);
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="LensForm"/> class.
        /// </summary>
        /// <param name="lens">The lens definition.</param>
        public FilmForm(Film film)
            : this()
        {
            Film = film;
        }

        /// <summary>
        /// Sets the lens definition.
        /// </summary>
        /// <param name="lens">The lens.</param>
        private void SetFilmDefinition(Film film)
        {
            if (film != null)
            {
                checkBoxNameAsTag.Checked = lens.UseLensNameAsTag;
                checkBoxPrimeLens.Checked = lens.IsPrime;
                textBoxName.Text = lens.Name;
                textBoxFilmSpeedASA.Text = lens.MinFocalLength.ToString(CultureInfo.InvariantCulture);
                textBoxMaxFocalLength.Text = lens.MaxFocalLength.ToString(CultureInfo.InvariantCulture);
                textBoxMinMaxAperture.Text = lens.MinApertureValue.ToString("0.0", CultureInfo.InvariantCulture);
                textBoxMaxMaxAperture.Text = lens.MaxApertureValue.ToString("0.0", CultureInfo.InvariantCulture);
            }
            else
            {
                checkBoxNameAsTag.Checked = false;
                checkBoxPrimeLens.Checked = false;
                textBoxFilmSpeedASA.Text = "18";
                textBoxMaxFocalLength.Text = "70";
                textBoxMinMaxAperture.Text = "3.5";
                textBoxMaxMaxAperture.Text = "5.6";

                textBoxName.Text = "New Lens";
                textBoxName.Focus();
                textBoxName.SelectAll();
            }
        }

        /// <summary>
        /// Composes the lens definition from GUI.
        /// </summary>
        /// <returns></returns>
        private Film ComposeFilmDefinitionFromGUI()
        {
            int minFocalLength, maxFocalLength = 0;
            float maxAperture, minAperture = 0;

            string filmName = textBoxName.Text.Trim();

            // Check name
            if (String.IsNullOrEmpty(filmName))
            {
                if (MessageBox.Show(this, "Name must not be empty.", "Lens name", MessageBoxButtons.OKCancel, MessageBoxIcon.Error) == DialogResult.OK)
                {
                    textBoxName.Focus();
                    textBoxName.SelectAll();
                }
                return null;
            }

            // Parse minimum focal length
            if(!Int32.TryParse(textBoxFilmSpeedASA.Text, out minFocalLength))
            {
                if( MessageBox.Show(this, "Minimum focal length has an invalid format.", "Focal length", MessageBoxButtons.OKCancel, MessageBoxIcon.Error) == DialogResult.OK)
                {
                    textBoxFilmSpeedASA.Focus();
                    textBoxFilmSpeedASA.SelectAll();
                }
                return null;
            }

            // Parse smallest aperture value
            if (!Single.TryParse(textBoxMinMaxAperture.Text, NumberStyles.Any, CultureInfo.InvariantCulture, out maxAperture))
            {
                if (MessageBox.Show(this, "Aperture number is in an invalid format.", "Aperture", MessageBoxButtons.OKCancel, MessageBoxIcon.Error) == DialogResult.OK)
                {
                    textBoxMinMaxAperture.Focus();
                    textBoxMinMaxAperture.SelectAll();
                }
                return null;
            }

            // Get the tags
            string[] tags = tagTextBox.Keywords;

            // Compose
            Film film = new film(filmName, minFocalLength, maxFocalLength, (float) Math.Round(maxAperture, 1), (float) Math.Round(minAperture, 1));

            // Set common values and tags
            lens.AddTags(tags);
            return lens;
        }

        /// <summary>
        /// The lens definition.
        /// </summary>
        private Film _film;

        /// <summary>
        /// Gets or sets the lens definition.
        /// </summary>
        /// <value>The lens.</value>
        public Film Film
        {
            get { return _film; }
            set
            {
                if (_film == value) return;
                _film = value;
                SetFilmDefinition(value);
            }
        }

        /// <summary>
        /// Handles the Click event of the buttonOK control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="System.EventArgs"/> instance containing the event data.</param>
        private void buttonOK_Click(object sender, EventArgs e)
        {
            Film film = ComposeFilmDefinitionFromGUI();
            if (film != null)
            {
                // TODO: Check if there already is a lens with that name and prepend a number

                Film = film;
                Close();
            }
        }

        /// <summary>
        /// Handles the Click event of the buttonCancel control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="System.EventArgs"/> instance containing the event data.</param>
        private void buttonCancel_Click(object sender, EventArgs e)
        {
            // TODO: Add message box
            Close();
        }

        /// <summary>
        /// Handles the KeyPress event of the textBoxMinFocalLength control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="System.Windows.Forms.KeyPressEventArgs"/> instance containing the event data.</param>
        private void textBoxMinFocalLength_KeyPress(object sender, KeyPressEventArgs e)
        {
            if(e.KeyChar == '.' || e.KeyChar == ',') e.Handled = true;
        }
    }
}
