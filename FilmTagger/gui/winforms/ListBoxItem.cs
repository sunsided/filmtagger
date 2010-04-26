using System;
using System.Windows.Forms;
using FilmTagger.elements.@base;

namespace FilmTagger.gui.winforms
{
    /// <summary>
    /// Item container for a <see cref="ListBox"/>
    /// </summary>
    internal sealed class ListBoxItem<T> : IEquatable<ElementWithTags> where T: ElementWithTags
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ListBoxItem&lt;T&gt;"/> class.
        /// </summary>
        /// <param name="element">The element.</param>
        public ListBoxItem(T element)
        {
            Element = element;
        }

        /// <summary>
        /// Gets the element.
        /// </summary>
        /// <value>The element.</value>
        public T Element { get; private set; }

        /// <summary>
        /// Gets the text.
        /// </summary>
        /// <value>The text.</value>
        public string Text
        {
            get { return ToString(); }
        }

        /// <summary>
        /// Returns a <see cref="System.String"/> that represents this instance.
        /// </summary>
        /// <returns>
        /// A <see cref="System.String"/> that represents this instance.
        /// </returns>
        public override string ToString()
        {
            if (Element is NamedElementWithTags) return ((NamedElementWithTags)(ElementWithTags)Element).Name;
            return Element.ToString();
        }

        /// <summary>
        /// Returns a hash code for this instance.
        /// </summary>
        /// <returns>
        /// A hash code for this instance, suitable for use in hashing algorithms and data structures like a hash table. 
        /// </returns>
        public override int GetHashCode()
        {
            return Element.GetHashCode() ^ base.GetHashCode();
        }

        /// <summary>
        /// Determines whether the specified <see cref="System.Object"/> is equal to this instance.
        /// </summary>
        /// <param name="obj">The <see cref="System.Object"/> to compare with this instance.</param>
        /// <returns>
        /// 	<c>true</c> if the specified <see cref="System.Object"/> is equal to this instance; otherwise, <c>false</c>.
        /// </returns>
        /// <exception cref="T:System.NullReferenceException">
        /// The <paramref name="obj"/> parameter is null.
        /// </exception>
        public override bool Equals(object obj)
        {
            if (ReferenceEquals(obj, null)) return false;
            if (obj is ElementWithTags) return Element.Equals(obj);
            return base.Equals(obj);
        }

        /// <summary>
        /// Determines whether the specified <see cref="System.Object"/> is equal to this instance.
        /// </summary>
        /// <param name="obj">The <see cref="System.Object"/> to compare with this instance.</param>
        /// <returns>
        /// 	<c>true</c> if the specified <see cref="System.Object"/> is equal to this instance; otherwise, <c>false</c>.
        /// </returns>
        /// <exception cref="T:System.NullReferenceException">
        /// The <paramref name="obj"/> parameter is null.
        /// </exception>
        public bool Equals(ElementWithTags obj)
        {
            if (ReferenceEquals(obj, null)) return false;
            return Element.Equals(obj);
        }
    }
}
