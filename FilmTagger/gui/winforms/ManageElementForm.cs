using System;
using System.Diagnostics;
using System.Windows.Forms;
using FilmTagger.elements.@base;
using FilmTagger.managers;

namespace FilmTagger.gui.winforms
{
    /// <summary>
    /// Form to manage elements
    /// </summary>
    /// <typeparam name="T">The element type</typeparam>
    public abstract partial class ManageElementForm<T> : Form where T : ElementWithTags
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ManageElementForm{T}"/> class.
        /// </summary>
        protected ManageElementForm()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Overrides the <see cref="E:System.Windows.Forms.Form.Load"/> event.
        /// </summary>
        /// <param name="e">An <see cref="T:System.EventArgs"/> that contains the event data.</param>
        protected override void OnLoad(EventArgs e)
        {
            AddItemsToListBox();
            SetTexts();
            base.OnLoad(e);
        }

        
        /// <summary>
        /// Gets the manager for the element
        /// </summary>
        /// <returns></returns>
        protected abstract Manager<T> GetManager();

        /// <summary>
        /// Adds the items to list box.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        protected void AddItemsToListBox()
        {
            Manager<T> manager = GetManager();
            if (manager == null) throw new InvalidOperationException("Manager instance must not be null");

            T[] elements = manager.GetElements();

            listBoxElement.Items.Clear();
            for(int i= 0; i<elements.Length; ++i)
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

        /// <summary>
        /// Handles the Click event of the buttonAdd control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="System.EventArgs"/> instance containing the event data.</param>
        private void ButtonAddClick(object sender, EventArgs e)
        {
            T element;
            if(OnAddRequested(out element))
            {
                Trace.Assert(element != null, "Element is null.");
                AddItemsToListBox();
                SelectItemInListBox(element);
            }
        }

        /// <summary>
        /// Handles the Click event of the buttonRemove control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="System.EventArgs"/> instance containing the event data.</param>
        private void ButtonRemoveClick(object sender, EventArgs e)
        {
            ListBoxItem<T> item = listBoxElement.SelectedItem as ListBoxItem<T>;
            if(item == null) throw new InvalidOperationException("The item in the list box could not be cast to a ListBoxItem<T>");

            if (OnRemoveRequested(item.Element))
            {
                listBoxElement.Items.Remove(listBoxElement.SelectedItem);
            }
        }

        /// <summary>
        /// Handles the Click event of the buttonEdit control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="System.EventArgs"/> instance containing the event data.</param>
        private void ButtonEditClick(object sender, EventArgs e)
        {
            ListBoxItem<T> item = listBoxElement.SelectedItem as ListBoxItem<T>;
            if (item == null) throw new InvalidOperationException("The item in the list box could not be cast to a ListBoxItem<T>");

            if (OnEditRequested(item.Element))
            {
                AddItemsToListBox();
                SelectItemInListBox(item.Element);
            }
        }

        /// <summary>
        /// Selects the item in list box.
        /// </summary>
        /// <param name="element">The element.</param>
        private void SelectItemInListBox(T element)
        {
            if (element == null) throw new ArgumentNullException("element");
            foreach (object currentItem in listBoxElement.Items)
            {
                if (!currentItem.Equals(element)) continue;
                listBoxElement.SelectedItem = currentItem;
                break;
            }
        }

        /// <summary>
        /// Sets the title, description texts, etc.
        /// </summary>
        protected abstract void SetTexts();

        /// <summary>
        /// Sets the texts.
        /// </summary>
        /// <param name="title">The title.</param>
        /// <param name="description">The description.</param>
        /// <param name="addTooltip">The tooltip for the "add" button.</param>
        /// <param name="removeTooltip">The tooltip for the "remove" button.</param>
        /// <param name="editTooltip">The tooltip for the "edit" button.</param>
        protected void SetTexts(string title, string description, string addTooltip, string removeTooltip, string editTooltip)
        {
            Text = title;
            labelDescription.Text = description;
            toolTipProvider.SetToolTip(buttonAdd, addTooltip);
            toolTipProvider.SetToolTip(buttonRemove, removeTooltip);
            toolTipProvider.SetToolTip(buttonEdit, editTooltip);
        }

        /// <summary>
        /// Sets the texts.
        /// </summary>
        /// <param name="title">The title.</param>
        /// <param name="description">The description.</param>
        protected void SetTexts(string title, string description)
        {
            SetTexts(title, description, null, null, null);
        }


        /// <summary>
        /// Called when a new element should be added.
        /// </summary>
        /// <param name="createdItem">The created item</param>
        /// <returns><c>true</c> if the collection was changed, <c>false</c> otherwise</returns>
        protected abstract bool OnAddRequested(out T createdItem);

        /// <summary>
        /// Called when an existing element should be removed.
        /// </summary>
        /// <returns><c>true</c> if the collection was changed, <c>false</c> otherwise</returns>
        protected abstract bool OnRemoveRequested(T element);

        /// <summary>
        /// Called when an existing element should be edited.
        /// </summary>
        /// <returns><c>true</c> if the collection was changed, <c>false</c> otherwise</returns>
        protected abstract bool OnEditRequested(T element);

        /// <summary>
        /// Handles the SelectedIndexChanged event of the listBoxElement control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="System.EventArgs"/> instance containing the event data.</param>
        private void ListBoxElementSelectedIndexChanged(object sender, EventArgs e)
        {
            buttonEdit.Enabled = buttonRemove.Enabled = ((ListBox)sender).SelectedIndex >= 0;
        }
    }
}
