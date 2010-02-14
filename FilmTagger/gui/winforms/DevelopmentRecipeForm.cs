using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Windows.Forms;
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
        }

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
                textBoxTargetSensitivityASA.Text = instance.TargetSensitivityASA.ToString(CultureInfo.InvariantCulture);
                if(instance.TargetSensitivityASA == 0 && instance.Film != null)
                {
                    textBoxTargetSensitivityASA.Text = instance.Film.SensitivityASA.ToString(CultureInfo.InvariantCulture);
                }
                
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
                // Select sensitivity
                SelectValueInComboBox(comboBoxFilm, null);
                SelectValueInComboBox(comboBoxDeveloper, null);
                
                textBoxTargetSensitivityASA.Text = String.Empty;
                Film film = comboBoxFilm.SelectedValue as Film;
                if (film != null)
                {
                    textBoxTargetSensitivityASA.Text = film.SensitivityASA.ToString(CultureInfo.CurrentCulture);
                }

                textBoxDevTimeH.Text = "0";
                textBoxDevTimeM.Text = "10";
                textBoxDevTimeS.Text = "0";
                checkBoxStandDevelopment.Checked = false;
                textBoxTemperature.Text = "20";
                SelectValueInComboBox(comboBoxTemperatureUnit, TemperatureUnit.Fahrenheit);
                textBoxDilutionEx.Text = String.Empty;
                textBoxDilution.Text = String.Empty;
                radioButtonDilution1pn.Checked = true;

                tagTextBox.Clear();
            }
        }

        /// <summary>
        /// Composes the developer definition from GUI.
        /// </summary>
        /// <returns></returns>
        private DevelopmentRecipe ComposeDefinitionFromGUI()
        {
            /*
            string filmName = textBoxName.Text.Trim();

            // Check name
            if (String.IsNullOrEmpty(filmName))
            {
                if (MessageBox.Show(this, "Name must not be empty.", "Developer name", MessageBoxButtons.OKCancel, MessageBoxIcon.Error) == DialogResult.OK)
                {
                    textBoxName.Focus();
                    textBoxName.SelectAll();
                }
                return null;
            }

            // Get the tags
            string[] tags = tagTextBox.Keywords;

            // Compose
            Developer instance = new Developer(filmName);

            // Set common values and tags
            instance.AddTags(tags);
            return instance;
             * */

            throw new NotImplementedException();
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
        private void buttonOK_Click(object sender, EventArgs e)
        {
            DevelopmentRecipe instance = ComposeDefinitionFromGUI();
            if (instance != null)
            {
                // TODO: Check if there already is a developer with that name and prepend a number

                Recipe = instance;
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
        /// Handles the CheckedChanged event of the radioButtonDilution1pn control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="System.EventArgs"/> instance containing the event data.</param>
        private void radioButtonDilution1pn_CheckedChanged(object sender, EventArgs e)
        {
            textBoxDilution.Enabled = ((RadioButton)(sender)).Checked;
            textBoxDilutionEx.Enabled = !((RadioButton)(sender)).Checked;
        }

        /// <summary>
        /// Handles the CheckedChanged event of the radioButtonDilutionEx control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="System.EventArgs"/> instance containing the event data.</param>
        private void radioButtonDilutionEx_CheckedChanged(object sender, EventArgs e)
        {
            textBoxDilution.Enabled = !((RadioButton)(sender)).Checked;
            textBoxDilutionEx.Enabled = ((RadioButton)(sender)).Checked;
        }

        /// <summary>
        /// Handles the SelectedValueChanged event of the comboBoxFilm control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="System.EventArgs"/> instance containing the event data.</param>
        private void comboBoxFilm_SelectedValueChanged(object sender, EventArgs e)
        {
            Film film = ((ComboBox)sender).SelectedValue as Film;
            if (film != null)
            {
                // TODO: Do not change value if user changed it manually before
                textBoxTargetSensitivityASA.Text = film.SensitivityASA.ToString(CultureInfo.CurrentCulture);
            }

            // Updates the pull/push message
            UpdatePullPushMessage(film);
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
        private void textBoxTargetSensitivityASA_TextChanged(object sender, EventArgs e)
        {
            UpdatePullPushMessage();
        }
    }
}
