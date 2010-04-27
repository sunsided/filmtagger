using System;
using System.Windows.Forms;

namespace FilmTagger.gui.winforms
{
    /// <summary>
    /// Main form
    /// </summary>
    public partial class MainForm : Form
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="MainForm"/> class.
        /// </summary>
        public MainForm()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Handles the Click event of the exitToolStripMenuItem control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="System.EventArgs"/> instance containing the event data.</param>
        private void ExitToolStripMenuItemClick(object sender, EventArgs e)
        {
            // TODO: Ask before closing
            Close();
        }

        /// <summary>
        /// Handles the Click event of the menuElementsFilms control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="System.EventArgs"/> instance containing the event data.</param>
        private void MenuElementsFilmsClick(object sender, EventArgs e)
        {
            FilmManagementForm form = new FilmManagementForm();
            form.ShowDialog(this);
        }

        /// <summary>
        /// Handles the Click event of the menuElementsDevelopers control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="System.EventArgs"/> instance containing the event data.</param>
        private void MenuElementsDevelopersClick(object sender, EventArgs e)
        {
            DeveloperManagementForm form = new DeveloperManagementForm();
            form.ShowDialog(this);
        }

        /// <summary>
        /// Handles the Click event of the menuElementsRecipes control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="System.EventArgs"/> instance containing the event data.</param>
        private void MenuElementsRecipesClick(object sender, EventArgs e)
        {
            DevelopmentRecipeManagementForm form = new DevelopmentRecipeManagementForm();
            form.ShowDialog(this);
        }

        /// <summary>
        /// Handles the Click event of the menuElementsLenses control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="System.EventArgs"/> instance containing the event data.</param>
        private void MenuElementsLensesClick(object sender, EventArgs e)
        {
            LensManagementForm form = new LensManagementForm();
            form.ShowDialog(this);
        }

        /// <summary>
        /// Handles the Click event of the menuElementsCameras control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="System.EventArgs"/> instance containing the event data.</param>
        private void MenuElementsCamerasClick(object sender, EventArgs e)
        {
            CameraManagementForm form = new CameraManagementForm();
            form.ShowDialog(this);
        }
    }
}