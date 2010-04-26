using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Windows.Forms;
using FilmTagger.elements;
using FilmTagger.elements.enums;
using FilmTagger.Properties;

namespace FilmTagger.gui.winforms
{
    /// <summary>
    /// Dialog to create a development recipe definition
    /// </summary>
    public sealed partial class DevelopmentRecipeForm : Form
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DeveloperForm"/> class.
        /// </summary>
        public DevelopmentRecipeForm()
        {
            InitializeComponent();
            textBoxTemperature.AllowFloatingPoint = true;
            FillComboBoxes();
            SetDefinition(null);
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DeveloperForm"/> class.
        /// </summary>
        /// <param name="recipe">The recipe definition.</param>
        public DevelopmentRecipeForm(DevelopmentRecipe recipe)
            : this()
        {
            Recipe = recipe;
            EditMode = true;
        }

        /// <summary>
        /// Gets or sets a value indicating whether the form is in edit mode
        /// </summary>
        /// <value><c>true</c> if the form is in edit mode; otherwise, <c>false</c>.</value>
        public bool EditMode { get; private set; }

        /// <summary>
        /// Fills the combo boxes.
        /// </summary>
        private void FillComboBoxes()
        {
            comboBoxFilm.Items.Clear();
            comboBoxFilm.Enabled = false;

            // Set the films
            Film[] films = Film.Manager.GetElements();
            if (films.Length > 0)
            {
                comboBoxFilm.Enabled = true;
                KeyValuePair<string, Film>[] list = new KeyValuePair<string, Film>[films.Length];
                for (int i = 0; i < films.Length; ++i)
                {
                    list[i] = new KeyValuePair<string, Film>(films[i].Name, films[i]);
                }
                comboBoxFilm.DisplayMember = "Key";
                comboBoxFilm.ValueMember = "Value";
                comboBoxFilm.DataSource = list;
            }

            comboBoxDeveloper.Items.Clear();
            comboBoxDeveloper.Enabled = false;

            // Set the developers
            Developer[] developers = Developer.Manager.GetElements();
            if (developers.Length > 0)
            {
                comboBoxDeveloper.Enabled = true;
                KeyValuePair<string, Developer>[] list = new KeyValuePair<string, Developer>[developers.Length];
                for (int i = 0; i < developers.Length; ++i)
                {
                    list[i] = new KeyValuePair<string, Developer>(developers[i].Name, developers[i]);
                }
                comboBoxDeveloper.DisplayMember = "Key";
                comboBoxDeveloper.ValueMember = "Value";
                comboBoxDeveloper.DataSource = list;
            }

            // Activate OK button
            EnableOkButton();

            // Set the temperature units
            TemperatureUnit[] temperatureUnits = (TemperatureUnit[])Enum.GetValues(typeof(TemperatureUnit));
            IList<KeyValuePair<string, TemperatureUnit>> temperatureUnitArray = new List<KeyValuePair<string, TemperatureUnit>>(temperatureUnits.Length);
            for(int i=0; i<temperatureUnits.Length; ++i)
            {
                TemperatureUnit value = temperatureUnits[i];
                string translationKey = TranslationHelper.GetTranslationKeyFromEnumValue(value);
                string translation = TranslationHelper.GetTranslation(translationKey);
                temperatureUnitArray.Add(new KeyValuePair<string, TemperatureUnit>(translation, value));
            }
            comboBoxTemperatureUnit.Items.Clear();
            comboBoxTemperatureUnit.Enabled = temperatureUnitArray.Count > 0;
            comboBoxTemperatureUnit.DataSource = temperatureUnitArray;
            comboBoxTemperatureUnit.DisplayMember = "Key";
            comboBoxTemperatureUnit.ValueMember = "Value";
        }

        /// <summary>
        /// Enables the OK button.
        /// </summary>
        private void EnableOkButton()
        {
            buttonOK.Enabled = comboBoxDeveloper.Items.Count > 0 && comboBoxFilm.Items.Count > 0;
        }

        /// <summary>
        /// Selects the value in combo box.
        /// </summary>
        /// <param name="box">The box.</param>
        /// <param name="value">The value.</param>
        private static void SelectValueInComboBox(ComboBox box, object value)
        {
            if (value != null) box.SelectedValue = value;
            else if (box.Items.Count > 0) box.SelectedIndex = 0;
            else box.SelectedValue = null;
        }

        /// <summary>
        /// Sets the developer definition.
        /// </summary>
        /// <param name="instance">The developer.</param>
        private void SetDefinition(DevelopmentRecipe instance)
        {
            if (instance != null)
            {
                Debug.Assert(instance.Film != null, "Recipe without film.");
                Debug.Assert(instance.Developer != null, "Recipe without developer.");

                SelectValueInComboBox(comboBoxFilm, instance.Film);
                SelectValueInComboBox(comboBoxDeveloper, instance.Developer);
                SelectValueInComboBox(comboBoxTemperatureUnit, instance.TemperatureUnit);

                textBoxDevTimeH.Text = instance.DevelopmentTime.Hours.ToString(CultureInfo.InvariantCulture);
                textBoxDevTimeM.Text = instance.DevelopmentTime.Minutes.ToString(CultureInfo.InvariantCulture);
                textBoxDevTimeS.Text = instance.DevelopmentTime.Seconds.ToString(CultureInfo.InvariantCulture);
                textBoxTemperature.Text = instance.Temperature.ToString(CultureInfo.InvariantCulture);
                checkBoxStandDevelopment.Checked = instance.IsStandDevelopment;

                // Select sensitivity
                _userChangedTargetSensitivity = true;
                textBoxTargetSensitivityASA.Text = instance.TargetSensitivityASA.ToString(CultureInfo.InvariantCulture);
                if(instance.TargetSensitivityASA == 0)
                {
                    textBoxTargetSensitivityASA.Text = instance.Film.SensitivityASA.ToString(CultureInfo.InvariantCulture);
                }
                UpdatePullPushMessage(instance.Film);
                
                // Select dilution
                if(instance.HasDilutionValue)
                {
                    if(instance.Dilution > 0)
                    {
                        textBoxDilution.Text = instance.Dilution.ToString(CultureInfo.InvariantCulture);
                        radioButtonDilution1pn.Checked = true;
                    }
                    else
                    {
                        textBoxDilutionEx.Text = instance.DilutionEx;
                        radioButtonDilutionEx.Checked = true;
                    }
                }
                else
                {
                    radioButtonDilution1pn.Checked = true;
                    textBoxDilution.Text = String.Empty;
                }

                tagTextBox.SetKeywords(instance);
            }
            else
            {       
                // Select film and developer
                SelectValueInComboBox(comboBoxFilm, null);
                SelectValueInComboBox(comboBoxDeveloper, null);

                // Select sensitivity
                textBoxTargetSensitivityASA.Text = String.Empty;
                _userChangedTargetSensitivity = false;
                Film film = comboBoxFilm.SelectedValue as Film;
                if (film != null)
                {
                    textBoxTargetSensitivityASA.Text = film.SensitivityASA.ToString(CultureInfo.CurrentCulture);
                }

                textBoxDevTimeH.Text = Resources.NewDeveloperTimeH;
                textBoxDevTimeM.Text = Resources.NewDeveloperTimeM;
                textBoxDevTimeS.Text = Resources.NewDeveloperTimeS;
                checkBoxStandDevelopment.Checked = false;
                textBoxTemperature.Text = Resources.NewDeveloperTemperature;
                SelectValueInComboBox(comboBoxTemperatureUnit, TemperatureUnit.Fahrenheit);
                textBoxDilutionEx.Text = String.Empty;
                textBoxDilution.Text = String.Empty;
                radioButtonDilution1pn.Checked = true;

                tagTextBox.Clear();
            }

            // Set OK button
            EnableOkButton();
        }

        /// <summary>
        /// Composes the developer definition from GUI.
        /// </summary>
        /// <returns></returns>
        private DevelopmentRecipe ComposeDefinitionFromGUI()
        {
            Film film = comboBoxFilm.SelectedValue as Film;
            Debug.Assert(film != null, "Invalid film item in combo box");

            Developer developer = comboBoxDeveloper.SelectedValue as Developer;
            Debug.Assert(developer != null, "Invalid developer item in combo box");

            TemperatureUnit tempUnit = (TemperatureUnit)comboBoxTemperatureUnit.SelectedValue;

            int targetASA = textBoxTargetSensitivityASA.GetAsInt32();
            int dilution1PlusN = textBoxDilution.GetAsInt32();
            string dilutionEx = textBoxDilutionEx.Text;
            TimeSpan developmentTime = new TimeSpan(textBoxDevTimeH.GetAsInt32(), textBoxDevTimeM.GetAsInt32(), textBoxDevTimeS.GetAsInt32());
            bool isStandDevelopment = checkBoxStandDevelopment.Checked;
            float temperature = textBoxTemperature.GetAsFloat();

            // Compose
            DevelopmentRecipe recipe = new DevelopmentRecipe(film, developer);
            recipe.TargetSensitivityASA = targetASA;
            recipe.IsStandDevelopment = isStandDevelopment;
            recipe.DevelopmentTime = developmentTime;
            recipe.SetTemperature(temperature, tempUnit);
            if(radioButtonDilution1pn.Checked)
            {
                recipe.SetDilution(dilution1PlusN);
            }
            else
            {
                recipe.SetDilution(dilutionEx);
            }
            recipe.AddTags(tagTextBox.Keywords);

            return recipe;
        }

        /// <summary>
        /// The definition.
        /// </summary>
        private DevelopmentRecipe _instance;

        /// <summary>
        /// Gets or sets the lens definition.
        /// </summary>
        /// <value>The lens.</value>
        public DevelopmentRecipe Recipe
        {
            get { return _instance; }
            set
            {
                if (_instance == value) return;
                _instance = value;
                SetDefinition(value);
            }
        }

        /// <summary>
        /// Handles the Click event of the buttonOK control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="System.EventArgs"/> instance containing the event data.</param>
        private void ButtonOkClick(object sender, EventArgs e)
        {
            DevelopmentRecipe instance = ComposeDefinitionFromGUI();
            if (instance != null)
            {
                Recipe = instance;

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
        /// Handles the CheckedChanged event of the radioButtonDilution1pn control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="System.EventArgs"/> instance containing the event data.</param>
        private void RadioButtonDilution1PnCheckedChanged(object sender, EventArgs e)
        {
            textBoxDilution.Enabled = ((RadioButton)(sender)).Checked;
            textBoxDilutionEx.Enabled = !((RadioButton)(sender)).Checked;
        }

        /// <summary>
        /// Handles the CheckedChanged event of the radioButtonDilutionEx control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="System.EventArgs"/> instance containing the event data.</param>
        private void RadioButtonDilutionExCheckedChanged(object sender, EventArgs e)
        {
            textBoxDilution.Enabled = !((RadioButton)(sender)).Checked;
            textBoxDilutionEx.Enabled = ((RadioButton)(sender)).Checked;
        }

        /// <summary>
        /// Updates the pull push message.
        /// </summary>
        private void UpdatePullPushMessage()
        {
            Film film = comboBoxFilm.SelectedValue as Film;
            UpdatePullPushMessage(film);
        }

        /// <summary>
        /// Updates the pull/push message.
        /// </summary>
        /// <param name="film">The film</param>
        private void UpdatePullPushMessage(Film film)
        {
            labelPushPull.Visible = false;
            if (film != null)
            {
                // Get the ASA values
                int filmASA = film.SensitivityASA;
                int targetASA = textBoxTargetSensitivityASA.GetAsInt32();
                if (targetASA > 0)
                {
                    // Calculate EV difference
                    float factor = (float)Math.Abs(Math.Log(targetASA, 2) - Math.Log(filmASA, 2));

                    // Select the text
                    if( targetASA > filmASA)
                    {
                        labelPushPull.Visible = true;
                        labelPushPull.Text = String.Format(Resources.PushProcessed, factor.ToString("0.#", CultureInfo.InvariantCulture));
                    }
                    else if (targetASA < filmASA)
                    {
                        labelPushPull.Visible = true;
                        labelPushPull.Text = String.Format(Resources.PullProcessed, factor.ToString("0.#", CultureInfo.InvariantCulture));
                    }
                }
            }
        }

        /// <summary>
        /// Handles the TextChanged event of the textBoxTargetSensitivityASA control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="System.EventArgs"/> instance containing the event data.</param>
        private void TextBoxTargetSensitivityASATextChanged(object sender, EventArgs e)
        {
            UpdatePullPushMessage();
        }

        /// <summary>
        /// Handles the SelectedValueChanged event of the comboBoxFilm control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="System.EventArgs"/> instance containing the event data.</param>
        private void ComboBoxFilmSelectedValueChanged(object sender, EventArgs e)
        {
            Film film = ((ComboBox)sender).SelectedValue as Film;
            if (film != null && !_userChangedTargetSensitivity)
            {
                textBoxTargetSensitivityASA.Text = film.SensitivityASA.ToString(CultureInfo.CurrentCulture);
            }

            // Updates the pull/push message
            UpdatePullPushMessage(film);

            // OK button is enabled only if there is a value
            buttonOK.Enabled = (((ComboBox)sender).SelectedValue != null);
        }

        /// <summary>
        /// Handles the SelectedValueChanged event of the comboBoxDeveloper control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="System.EventArgs"/> instance containing the event data.</param>
        private void ComboBoxDeveloperSelectedValueChanged(object sender, EventArgs e)
        {
            // OK button is enabled only if there is a value
            buttonOK.Enabled = (((ComboBox)sender).SelectedValue != null);
        }

        /// <summary>
        /// If set to true, the user has edited the target sensitivity value
        /// </summary>
        private bool _userChangedTargetSensitivity;

        /// <summary>
        /// Handles the KeyPress event of the textBoxTargetSensitivityASA control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="System.Windows.Forms.KeyPressEventArgs"/> instance containing the event data.</param>
        private void TextBoxTargetSensitivityASAKeyPress(object sender, KeyPressEventArgs e)
        {
            if(e.Handled) return;
            _userChangedTargetSensitivity = true;
        }
    }
}
