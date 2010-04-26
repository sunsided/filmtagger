using System;
using System.Windows.Forms;
using FilmTagger.elements;
using FilmTagger.managers;
using FilmTagger.Properties;

namespace FilmTagger.gui.winforms
{
    /// <summary>
    /// Management form for <see cref="DevelopmentRecipe"/> entities
    /// </summary>
    public sealed class DevelopmentRecipeManagementForm : ManageElementForm<DevelopmentRecipe>
    {
        /// <summary>
        /// Adds the items to list box.
        /// </summary>
        protected override Manager<DevelopmentRecipe> GetManager()
        {
            return DevelopmentRecipe.Manager;
        }

        /// <summary>
        /// Sets the title, description texts, etc.
        /// </summary>
        protected override void SetTexts()
        {
            string title = Resources.ManageRecipesTitle;
            string description = Resources.ManageRecipesDescription;
            SetTexts(title, description);
        }

        /// <summary>
        /// Called when a new element should be added.
        /// </summary>
        /// <param name="createdItem">The created item</param>
        /// <returns><c>true</c> if the collection was changed, <c>false</c> otherwise</returns>
        protected override bool OnAddRequested(out DevelopmentRecipe createdItem)
        {
            DevelopmentRecipeForm form = new DevelopmentRecipeForm();
            if (DialogResult.OK == form.ShowDialog(this))
            {
                createdItem = form.Recipe;
                DevelopmentRecipe.Manager.Add(createdItem);
                return true;
            }
            createdItem = null;
            return false;
        }

        /// <summary>
        /// Called when an existing element should be removed.
        /// </summary>
        /// <returns><c>true</c> if the collection was changed, <c>false</c> otherwise</returns>
        protected override bool OnRemoveRequested(DevelopmentRecipe element)
        {
            if(DialogResult.Yes == MessageBox.Show(this, String.Format(Resources.MessageBoxReallyRemoveElement, element), Resources.MessageBoxRemoveElementTitle,
                            MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
            {
                DevelopmentRecipe.Manager.Remove(element);
                return true;
            }
            return false;
        }

        /// <summary>
        /// Called when an existing element should be edited.
        /// </summary>
        /// <returns><c>true</c> if the collection was changed, <c>false</c> otherwise</returns>
        protected override bool OnEditRequested(DevelopmentRecipe element)
        {
            DevelopmentRecipeForm form = new DevelopmentRecipeForm(element);
            if (DialogResult.OK == form.ShowDialog(this))
            {
                DevelopmentRecipe changedItem = form.Recipe;
                element.AssignValues(changedItem);
                return true;
            }
            return false;
        }
    }
}
