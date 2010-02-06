using System;
using System.Collections.Generic;
using System.Text;

namespace FilmTagger
{
    /// <summary>
    /// An element that has an internal ID
    /// </summary>
    public abstract class ElementWithId : ElementWithTags, IComparable
    {
        #region Implementation of IComparable

        public abstract int CompareTo(object obj);

        #endregion
    }
}