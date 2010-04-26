using System;
using FilmTagger.managers;

namespace FilmTagger.elements.@base
{
    /// <summary>
    /// An element that has an internal ID
    /// </summary>
    public abstract class ElementWithId : ElementWithTags, IComparable
    {
        /// <summary>
        /// Gets this element's id
        /// </summary>
        public uint GetId()
        {
            return InternalIdManager.GetOrCreateId(this);
        }

        #region Implementation of IComparable

        public abstract int CompareTo(object obj);

        #endregion
    }
}