using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace FilmTagger
{
    /// <summary>
    /// Class defining a film
    /// </summary>
    [DebuggerDisplay("{Name}")]
    public sealed class Film : ElementWithTags
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="Lens"/> class.
        /// </summary>
        /// <param name="name">The name.</param>
        /// <param name="filmType">The film type</param>
        /// <param name="filmColorType">The film color type</param>
        public Film(string name, FilmType filmType, FilmColorType filmColorType)
        {
            Name = name;
            Type = filmType;
            ColorType = filmColorType;
        }

        /// <summary>
        /// Gets or sets the name.
        /// </summary>
        /// <value>The name.</value>
        public string Name { get; private set; }

        /// <summary>
        /// The film type
        /// </summary>
        public FilmType Type { get; private set; }

        /// <summary>
        /// The film color type
        /// </summary>
        public FilmColorType ColorType { get; private set; }

        #region Implementation of IGetCommandLineParameter

        /// <summary>
        /// Gets the command line parameter.
        /// </summary>
        /// <returns></returns>
        public override IList<CommandLineParameter> GetCommandLineParameters()
        {
            List<CommandLineParameter> parameters = new List<CommandLineParameter>(base.GetCommandLineParameters());
            parameters.AddRange(FilmTypeTags.GetCommandLineParameters(Type));
            parameters.AddRange(FilmColorTypeTags.GetCommandLineParameters(ColorType));
            parameters.Add(new CommandLineParameter("Keywords", Name));
            return parameters;
        }

        #endregion

        #region Tag storage

        /// <summary>
        /// The film type tag list
        /// </summary>
        public TypeTags<FilmType> FilmTypeTags = new TypeTags<FilmType>();

        /// <summary>
        /// The film type tag list
        /// </summary>
        public TypeTags<FilmColorType> FilmColorTypeTags = new TypeTags<FilmColorType>();

        /// <summary>
        /// Film type tag list
        /// </summary>
        public sealed class TypeTags<T>
        {
            /// <summary>
            /// The film type tags
            /// </summary>
            private readonly Dictionary<T, ElementWithTags> _tags = new Dictionary<T, ElementWithTags>();

            /// <summary>
            /// Gets the tags.
            /// </summary>
            /// <param name="filmType">The film type</param>
            /// <returns>Returns a list of the tags.</returns>
            public IList<string> GetTags(T filmType)
            {
                if (!_tags.ContainsKey(filmType)) return new string[0];
                return _tags[filmType].GetTags();
            }

            /// <summary>
            /// Adds a tag.
            /// </summary>
            /// <param name="filmType">The film type</param>
            /// <param name="tag">The tag.</param>
            public void AddTag(T filmType, string tag)
            {
                if (String.IsNullOrEmpty(tag)) throw new ArgumentException("Tag must not be empty", "tag");
                lock (_tags)
                {
                    if (!_tags.ContainsKey(filmType)) _tags.Add(filmType, new ElementWithTags(tag));
                    else _tags[filmType].AddTag(tag);
                }
            }

            /// <summary>
            /// Adds a list of tags.
            /// </summary>
            /// <param name="filmType">The film type</param>
            /// <param name="tags">The tags.</param>
            public void AddTags(T filmType, IList<string> tags)
            {
                if (tags == null) throw new ArgumentNullException("tags", "Tag list must not be null");
                lock (_tags)
                {
                    if (!_tags.ContainsKey(filmType)) _tags.Add(filmType, new ElementWithTags(tags));
                    else _tags[filmType].AddTags(tags);
                }
            }

            /// <summary>
            /// Removes a tag.
            /// </summary>
            /// <param name="filmType">The film type</param>
            /// <param name="tag">The tag.</param>
            public bool RemoveTag(T filmType, string tag)
            {
                if (String.IsNullOrEmpty(tag)) throw new ArgumentException("Tag must not be empty", "tag");
                lock (_tags)
                {
                    if (!_tags.ContainsKey(filmType)) return false;
                    return _tags[filmType].RemoveTag(tag);
                }
            }

            /// <summary>
            /// Clears the tags.
            /// </summary>
            /// <param name="filmType">The film type</param>
            public void ClearTags(T filmType)
            {
                lock (_tags)
                {
                    if (!_tags.ContainsKey(filmType)) return;
                    _tags[filmType].ClearTags();
                }
            }


            #region Implementation of IGetCommandLineParameter

            /// <summary>
            /// Gets the command line parameters.
            /// </summary>
            /// <returns></returns>
            public IList<CommandLineParameter> GetCommandLineParameters(T filmType)
            {
                lock (_tags)
                {
                    return _tags[filmType].GetCommandLineParameters();
                }
            }

            #endregion
        }

        #endregion
    }
}
