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
        /// <typeparam name="T"></typeparam>
        protected override Manager<Film> GetManager()
        {
            return Film.Manager;
        }

        /// <summary>
        /// Sets the title, description texts, etc.
        /// </summary>
        protected override void SetTexts()
        {
            SetTexts(Resources.ManageFilmsTitle, Resources.ManageFilmsDescription);
        }

        /// <summary>
        /// Called when a new element should be added.
        /// </summary>
        /// <returns>The result of the operation</returns>
        protected override DialogResult OnAddRequested()
        {
            FilmForm filmForm = new FilmForm();
            return filmForm.ShowDialog(this);
        }

        /// <summary>
        /// Called when an existing element should be removed.
        /// </summary>
        /// <returns>The result of the operation</returns>
        protected override DialogResult OnRemoveRequested(Film element)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Called when an existing element should be edited.
        /// </summary>
        /// <returns>The result of the operation</returns>
        protected override DialogResult OnEditRequested(Film element)
        {
            throw new NotImplementedException();
        }
    }
}
