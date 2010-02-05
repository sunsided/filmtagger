using System;
using System.Windows.Forms;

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
        /// Sets the developer definition.
        /// </summary>
        /// <param name="instance">The developer.</param>
        private void SetDefinition(DevelopmentRecipe instance)
        {
            /*
            if (instance != null)
            {
                textBoxName.Text = instance.Name;
                tagTextBox.SetKeywords(instance);
            }
            else
            {
                textBoxName.Text = "New Developer";
                textBoxName.Focus();
                textBoxName.SelectAll();

                tagTextBox.Clear();
            }
             * */
            throw new NotImplementedException();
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
    }
}
