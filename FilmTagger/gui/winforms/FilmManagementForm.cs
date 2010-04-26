using System;
using System.Windows.Forms;
using FilmTagger.elements;
using FilmTagger.managers;
using FilmTagger.Properties;

namespace FilmTagger.gui.winforms
{
    /// <summary>
    /// Management form for <see cref="Film"/> entities
    /// </summary>
    public sealed class FilmManagementForm : ManageElementForm<Film>
    {
        /// <summary>
        /// Adds the items to list box.
        /// </summary>
        protected override Manager<Film> GetManager()
        {
            return Film.Manager;
        }

        /// <summary>
        /// Sets the title, description texts, etc.
        /// </summary>
        protected override void SetTexts()
        {
            string title = Resources.ManageFilmsTitle;
            string description = Resources.ManageFilmsDescription;
            SetTexts(title, description);
        }

        /// <summary>
        /// Called when a new element should be added.
        /// </summary>
        /// <param name="createdItem">The created item</param>
        /// <returns><c>true</c> if the collection was changed, <c>false</c> otherwise</returns>
        protected override bool OnAddRequested(out Film createdItem)
        {
            FilmForm filmForm = new FilmForm();
            if( DialogResult.OK == filmForm.ShowDialog(this))
            {
                createdItem = filmForm.Film;
                Film.Manager.Add(createdItem);
                return true;
            }
            createdItem = null;
            return false;
        }

        /// <summary>
        /// Called when an existing element should be removed.
        /// </summary>
        /// <returns><c>true</c> if the collection was changed, <c>false</c> otherwise</returns>
        protected override bool OnRemoveRequested(Film element)
        {
            if(DialogResult.Yes == MessageBox.Show(this, String.Format(Resources.MessageBoxReallyRemoveElement, element.Name), Resources.MessageBoxRemoveElementTitle,
                            MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
            {
                Film.Manager.Remove(element);
                return true;
            }
            return false;
        }

        /// <summary>
        /// Called when an existing element should be edited.
        /// </summary>
        /// <returns><c>true</c> if the collection was changed, <c>false</c> otherwise</returns>
        protected override bool OnEditRequested(Film element)
        {
            FilmForm filmForm = new FilmForm(element);
            if(DialogResult.OK == filmForm.ShowDialog(this))
            {
                Film changedFilm = filmForm.Film;
                element.AssignValues(changedFilm);
                return true;
            }
            return false;
        }
    }
}
