using System;
using System.Diagnostics;
using System.Windows.Forms;
using FilmTagger.elements;
using FilmTagger.elements.@base;
using FilmTagger.Properties;

namespace FilmTagger.gui.winforms
{
    /// <summary>
    /// Dialog to create a camera definition
    /// </summary>
    public sealed partial class CameraForm : Form
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CameraForm"/> class.
        /// </summary>
        public CameraForm()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CameraForm"/> class.
        /// </summary>
        /// <param name="camera">The camera definition.</param>
        public CameraForm(Camera camera)
            : this()
        {
            Camera = camera;
            EditMode = true;
        }

        /// <summary>
        /// Gets or sets a value indicating whether the form is in edit mode
        /// </summary>
        /// <value><c>true</c> if the form is in edit mode; otherwise, <c>false</c>.</value>
        public bool EditMode { get; private set; }

        /// <summary>
        /// Sets the camera definition.
        /// </summary>
        /// <param name="instance">The camera.</param>
        private void SetDefinition(Camera instance)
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
                textBoxName.Text = Resources.NewCameraName;
                textBoxName.Focus();
                textBoxName.SelectAll();

                tagTextBox.Clear();
            }
        }

        /// <summary>
        /// Composes the developer definition from GUI.
        /// </summary>
        /// <returns></returns>
        private Camera ComposeDefinitionFromGUI()
        {
            string name = textBoxName.Text.Trim();

            // Check name
            if (String.IsNullOrEmpty(name))
            {
                if (MessageBox.Show(this, Resources.ErrorNameMustNotBeEmpty, Resources.MessageBoxCameraNameTitle, MessageBoxButtons.OKCancel, MessageBoxIcon.Error) == DialogResult.OK)
                {
                    textBoxName.Focus();
                    textBoxName.SelectAll();
                }
                return null;
            }

            // Get the tags
            string[] tags = tagTextBox.Keywords;

            // Compose
            Camera instance = new Camera(name);

            // Set common values and tags
            instance.AddTags(tags);
            return instance;
        }

        /// <summary>
        /// The definition.
        /// </summary>
        private Camera _instance;

        /// <summary>
        /// Gets or sets the camera definition.
        /// </summary>
        /// <value>The lens.</value>
        public Camera Camera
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
            Camera camera = ComposeDefinitionFromGUI();
            if (camera != null)
            {
                // TODO: Check if there already is a camera with that name and prepend a number
                if (!EditMode && Camera.Manager.NameExists(camera.Name))
                {
                    string newName = NamedElementWithTags.SuggestNewName(Camera.Manager, camera.Name);
                    Debugger.Break();
                }

                Camera = camera;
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
