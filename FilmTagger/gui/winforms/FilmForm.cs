using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Windows.Forms;
using FilmTagger.elements;
using FilmTagger.elements.@base;
using FilmTagger.elements.enums;
using FilmTagger.managers;
using FilmTagger.Properties;

namespace FilmTagger.gui.winforms
{
    /// <summary>
    /// Dialog to create a lens definition
    /// </summary>
    public sealed partial class FilmForm : Form
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="FilmForm"/> class.
        /// </summary>
        public FilmForm()
        {
            InitializeComponent();
            SetFilmTypeDropDownBoxes();
            SetFilmDefinition(null);
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="FilmForm"/> class.
        /// </summary>
        /// <param name="film">The film definition.</param>
        public FilmForm(Film film)
            : this()
        {
            Film = film;
            EditMode = true;
        }

        /// <summary>
        /// Gets or sets a value indicating whether the form is in edit mode
        /// </summary>
        /// <value><c>true</c> if the form is in edit mode; otherwise, <c>false</c>.</value>
        public bool EditMode { get; private set; }

        /// <summary>
        /// Sets the film type drop down box items.
        /// </summary>
        private void SetFilmTypeDropDownBoxes()
        {
            KeyValuePair<FilmType, string>[] ftpairs = FilmTypeManagement.GetFilmTypeValues();
            comboBoxFilmType.Items.Clear();
            comboBoxFilmType.DataSource = ftpairs;
            comboBoxFilmType.ValueMember = "Key";
            comboBoxFilmType.DisplayMember = "Value";

            KeyValuePair<FilmColorType, string>[] fctpairs = FilmTypeManagement.GetFilmColorTypeValues();
            comboBoxFilmColorType.Items.Clear();
            comboBoxFilmColorType.DataSource = fctpairs;
            comboBoxFilmColorType.ValueMember = "Key";
            comboBoxFilmColorType.DisplayMember = "Value";
        }

        /// <summary>
        /// Selects the film type value.
        /// </summary>
        /// <param name="value">The value.</param>
        private void SelectFilmTypeValue(FilmType value)
        {
            foreach (KeyValuePair<FilmType, string> item in comboBoxFilmType.Items)
            {
                if(item.Key == value)
                {
                    comboBoxFilmType.SelectedItem = item;
                    return;
                }
            }
        }

        /// <summary>
        /// Selects the film type value.
        /// </summary>
        /// <param name="value">The value.</param>
        private void SelectFilmTypeValue(FilmColorType value)
        {
            foreach (KeyValuePair<FilmColorType, string> item in comboBoxFilmColorType.Items)
            {
                if (item.Key == value)
                {
                    comboBoxFilmColorType.SelectedItem = item;
                    return;
                }
            }
        }

        /// <summary>
        /// Sets the film definition.
        /// </summary>
        /// <param name="film">The film.</param>
        private void SetFilmDefinition(Film film)
        {
            if (film != null)
            {
                textBoxName.Text = film.Name;
                textBoxName.Focus();
                textBoxName.SelectAll();

                textBoxFilmSpeedASA.Text = film.SensitivityASA.ToString(CultureInfo.InvariantCulture);
                SelectFilmTypeValue(film.Type);
                SelectFilmTypeValue(film.ColorType);
                tagTextBox.SetKeywords(film);
            }
            else
            {
                textBoxFilmSpeedASA.Text = Resources.NewFilmSpeed;
                SelectFilmTypeValue(FilmType.NotSet);
                SelectFilmTypeValue(FilmColorType.NotSet);

                textBoxName.Text = Resources.NewFilmName;
                textBoxName.Focus();
                textBoxName.SelectAll();

                tagTextBox.Clear();
            }
        }

        /// <summary>
        /// Composes the lens definition from GUI.
        /// </summary>
        /// <returns></returns>
        private Film ComposeFilmDefinitionFromGUI()
        {
            string filmName = textBoxName.Text.Trim();

            // Check name
            if (String.IsNullOrEmpty(filmName))
            {
                if (MessageBox.Show(this, Resources.ErrorNameMustNotBeEmpty, Resources.MessageBoxFilmNameTitle, MessageBoxButtons.OKCancel, MessageBoxIcon.Error) == DialogResult.OK)
                {
                    textBoxName.Focus();
                    textBoxName.SelectAll();
                }
                return null;
            }

            // Parse minimum focal length
            int filmSpeedASA = textBoxFilmSpeedASA.GetAsInt32();
            if (filmSpeedASA == 0)
            {
                if( MessageBox.Show(this, Resources.ErrorFilmSpeedInvalid, Resources.MessageBoxFilmSpeedTitle, MessageBoxButtons.OKCancel, MessageBoxIcon.Error) == DialogResult.OK)
                {
                    textBoxFilmSpeedASA.Focus();
                    textBoxFilmSpeedASA.SelectAll();
                }
                return null;
            }

            // Types
            FilmType type = (FilmType)comboBoxFilmType.SelectedValue;
            FilmColorType colorType = (FilmColorType) comboBoxFilmColorType.SelectedValue;

            // Get the tags
            string[] tags = tagTextBox.Keywords;

            // Compose
            Film film = new Film(filmName, filmSpeedASA, type, colorType);

            // Set common values and tags
            film.AddTags(tags);
            return film;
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
        private void ButtonOkClick(object sender, EventArgs e)
        {
            Film film = ComposeFilmDefinitionFromGUI();
            if (film != null)
            {
                // TODO: Check if there already is a lens with that name and prepend a number
                if (!EditMode && Film.Manager.NameExists(film.Name))
                {
                    // TODO: Show a message box!
                    string newName = NamedElementWithTags.SuggestNewName(Film.Manager, film.Name);
                    Debugger.Break();
                }

                Film = film;
                DialogResult = DialogResult.OK;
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
        /// Handles the KeyPress event of the textBoxMinFocalLength control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="System.Windows.Forms.KeyPressEventArgs"/> instance containing the event data.</param>
        private void TextBoxMinFocalLengthKeyPress(object sender, KeyPressEventArgs e)
        {
            if(e.KeyChar == '.' || e.KeyChar == ',') e.Handled = true;
        }
    }
}
