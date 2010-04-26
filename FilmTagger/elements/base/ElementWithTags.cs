using System;
using System.Collections.Generic;
using System.Text;
using FilmTagger.elements.commandline;

namespace FilmTagger.elements.@base
{
    /// <summary>
    /// An element that can contain tags
    /// </summary>
    public class ElementWithTags : IGetCommandLineParameter
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ElementWithTags"/> class.
        /// </summary>
        public ElementWithTags() { }

        /// <summary>
        /// Initializes a new instance of the <see cref="ElementWithTags"/> class.
        /// </summary>
        /// <param name="tag">A tag.</param>
        public ElementWithTags(string tag)
        {
            AddTag(tag);
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ElementWithTags"/> class.
        /// </summary>
        /// <param name="tags">The tags.</param>
        public ElementWithTags(IList<string> tags)
        {
            AddTags(tags);
        }

        /// <summary>
        /// The list of tags
        /// </summary>
        private readonly List<string> _tags = new List<string>();

        /// <summary>
        /// Gets the tags.
        /// </summary>
        /// <returns>A list of the tags.</returns>
        public IList<string> GetTags()
        {
            return _tags.ToArray();
        }

        /// <summary>
        /// Adds a tag.
        /// </summary>
        /// <param name="tag">The tag.</param>
        public void AddTag(string tag)
        {
            if (String.IsNullOrEmpty(tag)) throw new ArgumentException("Tag must not be empty", "tag");
            lock (_tags)
            {
                _tags.Add(tag);
            }
        }

        /// <summary>
        /// Adds a list of tags.
        /// </summary>
        /// <param name="tags">The tags.</param>
        public void AddTags(IList<string> tags)
        {
            if (tags == null) throw new ArgumentNullException("tags", "Tag list must not be null");
            lock (_tags)
            {
                for (int i = 0; i < tags.Count; ++i)
                {
                    string tag = tags[i];
                    if (String.IsNullOrEmpty(tag)) continue;
                    if (_tags.Contains(tag)) continue;
                    _tags.Add(tag);
                }
            }
        }

        /// <summary>
        /// Adds a list of tags.
        /// </summary>
        /// <param name="tags">The tags.</param>
        public void AddTags(ElementWithTags tags)
        {
            if (tags == null) throw new ArgumentNullException("tags", "Tag list must not be null");
            lock (_tags)
            {
                for (int i = 0; i < tags._tags.Count; ++i)
                {
                    string tag = tags._tags[i];
                    if (_tags.Contains(tag)) continue;
                    _tags.Add(tag);
                }
            }
        }

        /// <summary>
        /// Removes a tag.
        /// </summary>
        /// <param name="tag">The tag.</param>
        public bool RemoveTag(string tag)
        {
            if (String.IsNullOrEmpty(tag)) throw new ArgumentException("Tag must not be empty", "tag");
            lock (_tags)
            {
                return _tags.Remove(tag);
            }
        }

        /// <summary>
        /// Clears the tags.
        /// </summary>
        public void ClearTags()
        {
            lock(_tags)
            {
               _tags.Clear(); 
            }
        }

        #region Implementation of IGetCommandLineParameter

        /// <summary>
        /// Gets the command line parameters.
        /// </summary>
        /// <returns></returns>
        public virtual IList<CommandLineParameter> GetCommandLineParameters()
        {
            lock(_tags)
            {
                List<CommandLineParameter> list = new List<CommandLineParameter>(_tags.Count);
                for (int i = 0; i < _tags.Count; ++i)
                {
                    string tag = _tags[i].Trim();
                    list.Add(new CommandLineParameter("Keyword", tag));
                }
                return list;
            }
        }

        #endregion

        /// <summary>
        /// Returns a <see cref="System.String"/> that represents this instance.
        /// </summary>
        /// <returns>
        /// A <see cref="System.String"/> that represents this instance.
        /// </returns>
        public override string ToString()
        {
            lock(_tags)
            {
                StringBuilder builder = new StringBuilder();
                for(int i=0; i<_tags.Count; ++i)
                {
                    if (i > 0) builder.Append(", ");
                    builder.Append(_tags[i]);
                }
                return builder.ToString();
            }
        }

        /// <summary>
        /// Assigns the values from the given <paramref name="element"/> and assigns them to the current instance.
        /// </summary>
        /// <param name="element">The element to take values from</param>
        protected virtual void AssignValues(ElementWithId element)
        {
            if (ReferenceEquals(null, element)) throw new ArgumentNullException("element");

            lock (_tags)
            {
                ClearTags();
                AddTags(element.GetTags());
            }
        }
    }
}