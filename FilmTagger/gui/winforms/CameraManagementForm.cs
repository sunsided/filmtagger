using System;
using System.Windows.Forms;
using FilmTagger.elements;
using FilmTagger.managers;
using FilmTagger.Properties;

namespace FilmTagger.gui.winforms
{
    /// <summary>
    /// Management form for <see cref="Camera"/> entities
    /// </summary>
    public sealed class CameraManagementForm : ManageElementForm<Camera>
    {
        /// <summary>
        /// Adds the items to list box.
        /// </summary>
        protected override Manager<Camera> GetManager()
        {
            return Camera.Manager;
        }

        /// <summary>
        /// Sets the title, description texts, etc.
        /// </summary>
        protected override void SetTexts()
        {
            string title = Resources.ManageCamerasTitle;
            string description = "Here you can add, edit or remove cameras.";
            SetTexts(title, description);
        }

        /// <summary>
        /// Called when a new element should be added.
        /// </summary>
        /// <param name="createdItem">The created item</param>
        /// <returns><c>true</c> if the collection was changed, <c>false</c> otherwise</returns>
        protected override bool OnAddRequested(out Camera createdItem)
        {
            CameraForm form = new CameraForm();
            if (DialogResult.OK == form.ShowDialog(this))
            {
                createdItem = form.Camera;
                Camera.Manager.Add(createdItem);
                return true;
            }
            createdItem = null;
            return false;
        }

        /// <summary>
        /// Called when an existing element should be removed.
        /// </summary>
        /// <returns><c>true</c> if the collection was changed, <c>false</c> otherwise</returns>
        protected override bool OnRemoveRequested(Camera element)
        {
            if(DialogResult.Yes == MessageBox.Show(this, String.Format(Resources.MessageBoxReallyRemoveElement, element.Name), Resources.MessageBoxRemoveElementTitle,
                            MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
            {
                Camera.Manager.Remove(element);
                return true;
            }
            return false;
        }

        /// <summary>
        /// Called when an existing element should be edited.
        /// </summary>
        /// <returns><c>true</c> if the collection was changed, <c>false</c> otherwise</returns>
        protected override bool OnEditRequested(Camera element)
        {
            CameraForm form = new CameraForm(element);
            if (DialogResult.OK == form.ShowDialog(this))
            {
                Camera changedItem = form.Camera;
                element.AssignValues(changedItem);
                return true;
            }
            return false;
        }
    }
}
