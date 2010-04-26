using System;
using System.Windows.Forms;
using FilmTagger.elements;
using FilmTagger.managers;
using FilmTagger.Properties;

namespace FilmTagger.gui.winforms
{
    /// <summary>
    /// Management form for <see cref="Developer"/> entities
    /// </summary>
    public sealed class DeveloperManagementForm : ManageElementForm<Developer>
    {
        /// <summary>
        /// Adds the items to list box.
        /// </summary>
        protected override Manager<Developer> GetManager()
        {
            return Developer.Manager;
        }

        /// <summary>
        /// Sets the title, description texts, etc.
        /// </summary>
        protected override void SetTexts()
        {
            string title = Resources.ManageDevelopersTitle;
            string description = Resources.ManageDevelopersDescription;
            SetTexts(title, description);
        }

        /// <summary>
        /// Called when a new element should be added.
        /// </summary>
        /// <param name="createdItem">The created item</param>
        /// <returns><c>true</c> if the collection was changed, <c>false</c> otherwise</returns>
        protected override bool OnAddRequested(out Developer createdItem)
        {
            DeveloperForm form = new DeveloperForm();
            if (DialogResult.OK == form.ShowDialog(this))
            {
                createdItem = form.Developer;
                Developer.Manager.Add(createdItem);
                return true;
            }
            createdItem = null;
            return false;
        }

        /// <summary>
        /// Called when an existing element should be removed.
        /// </summary>
        /// <returns><c>true</c> if the collection was changed, <c>false</c> otherwise</returns>
        protected override bool OnRemoveRequested(Developer element)
        {
            if(DialogResult.Yes == MessageBox.Show(this, String.Format(Resources.MessageBoxReallyRemoveElement, element.Name), Resources.MessageBoxRemoveElementTitle,
                            MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
            {
                Developer.Manager.Remove(element);
                return true;
            }
            return false;
        }

        /// <summary>
        /// Called when an existing element should be edited.
        /// </summary>
        /// <returns><c>true</c> if the collection was changed, <c>false</c> otherwise</returns>
        protected override bool OnEditRequested(Developer element)
        {
            DeveloperForm form = new DeveloperForm(element);
            if (DialogResult.OK == form.ShowDialog(this))
            {
                Developer changedItem = form.Developer;
                element.AssignValues(changedItem);
                return true;
            }
            return false;
        }
    }
}
