using System;
using FilmTagger.managers;

namespace FilmTagger.elements.@base
{
    /// <summary>
    /// An element that has an internal ID
    /// </summary>
    public abstract class ElementWithId : ElementWithTags, IComparable, IEquatable<ElementWithId>
    {
        /// <summary>
        /// Gets this element's id
        /// </summary>
        public uint GetId()
        {
            return InternalIdManager.GetOrCreateId(this);
        }

        /// <summary>
        /// Compares the current instance with another object of the same type and returns an integer that indicates whether the current instance precedes, follows, or occurs in the same position in the sort order as the other object.
        /// </summary>
        /// <param name="obj">An object to compare with this instance.</param>
        /// <returns>
        /// A 32-bit signed integer that indicates the relative order of the objects being compared. The return value has these meanings:
        /// Value
        /// Meaning
        /// Less than zero
        /// This instance is less than <paramref name="obj"/>.
        /// Zero
        /// This instance is equal to <paramref name="obj"/>.
        /// Greater than zero
        /// This instance is greater than <paramref name="obj"/>.
        /// </returns>
        /// <exception cref="T:System.ArgumentException">
        /// 	<paramref name="obj"/> is not the same type as this instance.
        /// </exception>
        public abstract int CompareTo(object obj);

        /// <summary>
        /// Equalses the specified other.
        /// </summary>
        /// <param name="other">The other.</param>
        /// <returns></returns>
        public virtual bool Equals(ElementWithId other)
        {
            if (ReferenceEquals(other, null)) return false;
            return ReferenceEquals(other, this);
        }
    }
}