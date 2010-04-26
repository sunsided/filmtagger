using System;
using System.Windows.Forms;
using FilmTagger.elements;
using FilmTagger.managers;
using FilmTagger.Properties;

namespace FilmTagger.gui.winforms
{
    /// <summary>
    /// Management form for <see cref="Lens"/> entities
    /// </summary>
    public sealed class LensManagementForm : ManageElementForm<Lens>
    {
        /// <summary>
        /// Adds the items to list box.
        /// </summary>
        protected override Manager<Lens> GetManager()
        {
            return Lens.Manager;
        }

        /// <summary>
        /// Sets the title, description texts, etc.
        /// </summary>
        protected override void SetTexts()
        {
            string title = Resources.ManageLensesTitle;
            string description = Resources.ManageLensesDescription;
            SetTexts(title, description);
        }

        /// <summary>
        /// Called when a new element should be added.
        /// </summary>
        /// <param name="createdItem">The created item</param>
        /// <returns><c>true</c> if the collection was changed, <c>false</c> otherwise</returns>
        protected override bool OnAddRequested(out Lens createdItem)
        {
            LensForm form = new LensForm();
            if (DialogResult.OK == form.ShowDialog(this))
            {
                createdItem = form.Lens;
                Lens.Manager.Add(createdItem);
                return true;
            }
            createdItem = null;
            return false;
        }

        /// <summary>
        /// Called when an existing element should be removed.
        /// </summary>
        /// <returns><c>true</c> if the collection was changed, <c>false</c> otherwise</returns>
        protected override bool OnRemoveRequested(Lens element)
        {
            if(DialogResult.Yes == MessageBox.Show(this, String.Format(Resources.MessageBoxReallyRemoveElement, element.Name), Resources.MessageBoxRemoveElementTitle,
                            MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
            {
                Lens.Manager.Remove(element);
                return true;
            }
            return false;
        }

        /// <summary>
        /// Called when an existing element should be edited.
        /// </summary>
        /// <returns><c>true</c> if the collection was changed, <c>false</c> otherwise</returns>
        protected override bool OnEditRequested(Lens element)
        {
            LensForm form = new LensForm(element);
            if (DialogResult.OK == form.ShowDialog(this))
            {
                Lens changedItem = form.Lens;
                element.AssignValues(changedItem);
                return true;
            }
            return false;
        }
    }
}
