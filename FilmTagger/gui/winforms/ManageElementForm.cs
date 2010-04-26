using System;
using System.Windows.Forms;
using FilmTagger.elements.@base;
using FilmTagger.managers;

namespace FilmTagger.gui.winforms
{
    /// <summary>
    /// Form to manage elements
    /// </summary>
    /// <typeparam name="T">The element type</typeparam>
    public partial class ManageElementForm<T> : Form where T : ElementWithId
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ManageElementForm{T}"/> class.
        /// </summary>
        private ManageElementForm()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ManageElementForm{T}"/> class.
        /// </summary>
        public ManageElementForm(Manager<T> manager)
            : this()
        {
            AddItemsToListBox(manager);
        }

        /// <summary>
        /// Adds the items to list box.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="manager">The manager.</param>
        private void AddItemsToListBox(Manager<T> manager)
        {
            if (manager == null) throw new ArgumentNullException("manager");

            T[] elements = manager.GetElements();
            listBoxElement.Items.Clear();
            for(int i=0; i<elements.Length; ++i)
            {
                ListBoxItem<T> item = new ListBoxItem<T>(elements[i]);
                listBoxElement.Items.Add(item);
            }
        }

        /// <summary>
        /// Handles the Click event of the buttonClose control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="System.EventArgs"/> instance containing the event data.</param>
        private void ButtonCloseClick(object sender, EventArgs e)
        {
            Close();
        }

        /// <summary>
        /// Handles the Click event of the buttonCancel control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="System.EventArgs"/> instance containing the event data.</param>
        private void ButtonCancelClick(object sender, EventArgs e)
        {
            // TODO: Ask before closing
            Close();
        }
    }
}
