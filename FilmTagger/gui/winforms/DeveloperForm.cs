using System;
using System.Diagnostics;
using System.Windows.Forms;
using FilmTagger.elements;
using FilmTagger.elements.@base;
using FilmTagger.Properties;

namespace FilmTagger.gui.winforms
{
    /// <summary>
    /// Dialog to create a developer definition
    /// </summary>
    public sealed partial class DeveloperForm : Form
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DeveloperForm"/> class.
        /// </summary>
        public DeveloperForm()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DeveloperForm"/> class.
        /// </summary>
        /// <param name="developer">The developer definition.</param>
        public DeveloperForm(Developer developer)
            : this()
        {
            Developer = developer;
            EditMode = true;
        }

        /// <summary>
        /// Gets or sets a value indicating whether the form is in edit mode
        /// </summary>
        /// <value><c>true</c> if the form is in edit mode; otherwise, <c>false</c>.</value>
        public bool EditMode { get; private set; }

        /// <summary>
        /// Sets the developer definition.
        /// </summary>
        /// <param name="instance">The developer.</param>
        private void SetDefinition(Developer instance)
        {
            if (instance != null)
            {
                textBoxName.Text = instance.Name;
                textBoxName.Focus();
                textBoxName.SelectAll();

                tagTextBox.SetKeywords(instance);
            }
            else
            {
                textBoxName.Text = Resources.NewDeveloperName;
                textBoxName.Focus();
                textBoxName.SelectAll();

                tagTextBox.Clear();
            }
        }

        /// <summary>
        /// Composes the developer definition from GUI.
        /// </summary>
        /// <returns></returns>
        private Developer ComposeDefinitionFromGUI()
        {
            string name = textBoxName.Text.Trim();

            // Check name
            if (String.IsNullOrEmpty(name))
            {
                if (MessageBox.Show(this, Resources.ErrorNameMustNotBeEmpty, Resources.MessageBoxDeveloperNameTitle, MessageBoxButtons.OKCancel, MessageBoxIcon.Error) == DialogResult.OK)
                {
                    textBoxName.Focus();
                    textBoxName.SelectAll();
                }
                return null;
            }

            // Get the tags
            string[] tags = tagTextBox.Keywords;

            // Compose
            Developer instance = new Developer(name);

            // Set common values and tags
            instance.AddTags(tags);
            return instance;
        }

        /// <summary>
        /// The definition.
        /// </summary>
        private Developer _instance;

        /// <summary>
        /// Gets or sets the developer definition.
        /// </summary>
        /// <value>The developer.</value>
        public Developer Developer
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
            Developer developer = ComposeDefinitionFromGUI();
            if (developer != null)
            {
                // TODO: Check if there already is a developer with that name and prepend a number
                if (!EditMode && Developer.Manager.NameExists(developer.Name))
                {
                    string newName = NamedElementWithTags.SuggestNewName(Developer.Manager, developer.Name);
                    Debugger.Break();
                }

                Developer = developer;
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
    }
}
