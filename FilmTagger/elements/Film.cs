using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using FilmTagger.elements.@base;
using FilmTagger.elements.commandline;
using FilmTagger.elements.enums;
using FilmTagger.managers;

namespace FilmTagger.elements
{
    /// <summary>
    /// Class defining a film
    /// </summary>
    [DebuggerDisplay("{Name} ({SensitivityISO})")]
    public sealed class Film : NamedElementWithTags, IAssignValues<Film>
    {
        /// <summary>
        /// Film management
        /// </summary>
        public static Manager<Film> Manager = new Manager<Film>();

        /// <summary>
        /// Use the ASA sensitivity as a tag (e.g. "400")
        /// </summary>
        public static bool TagSensitivityASA = true;

        /// <summary>
        /// Use the DIN sensitivity as a tag (e.g. "27°")
        /// </summary>
        public static bool TagSensitivityDIN = false;

        /// <summary>
        /// Use the DIN sensitivity as a tag (e.g. "400/27°")
        /// </summary>
        public static bool TagSensitivityISO = false;

        /// <summary>
        /// Initializes a new instance of the <see cref="Film"/> class.
        /// </summary>
        /// <param name="name">The name.</param>
        /// <param name="sensitivityASA">Sensitivity in ASA</param>
        /// <param name="filmType">The film type</param>
        /// <param name="filmColorType">The film color type</param>
        public Film(string name, int sensitivityASA, FilmType filmType, FilmColorType filmColorType)
            : base(name, true)
        {
            Type = filmType;
            ColorType = filmColorType;
            SensitivityASA = sensitivityASA;
        }

        /// <summary>
        /// Film sensitivity in ASA
        /// </summary>
        public int SensitivityASA { get; private set; }

        /// <summary>
        /// Film sensitivity in DIN
        /// </summary>
        public int SensitivityDIN
        {
            get
            {
                return (int)(10.0D*Math.Log10(SensitivityASA) + 1.0D);
            }
        }

        /// <summary>
        /// Film sensitivity in ISO 5800:1987
        /// </summary>
        public string SensitivityISO
        {
            get
            {
                return SensitivityASA + "/" + SensitivityDIN + "°";
            }
        }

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
            
            if(TagSensitivityASA)
            {
                parameters.Add(new CommandLineParameter("Keywords", SensitivityASA.ToString(CultureInfo.InvariantCulture)));
                parameters.Add(new CommandLineParameter("Keywords", SensitivityASA.ToString(CultureInfo.InvariantCulture) + " ASA"));
            }
            
            if (TagSensitivityDIN)
            {
                parameters.Add(new CommandLineParameter("Keywords", SensitivityDIN.ToString(CultureInfo.InvariantCulture)+ "°"));
                parameters.Add(new CommandLineParameter("Keywords", SensitivityDIN.ToString(CultureInfo.InvariantCulture) + "° DIN"));
            }
            
            if (TagSensitivityISO)
            {
                parameters.Add(new CommandLineParameter("Keywords", SensitivityISO.ToString(CultureInfo.InvariantCulture)));
            }
            
            return parameters;
        }

        #endregion

        #region Tag storage

        /// <summary>
        /// The film type tag list
        /// </summary>
        public static readonly TypeTags<FilmType> FilmTypeTags = new TypeTags<FilmType>();

        /// <summary>
        /// The film type tag list
        /// </summary>
        public static readonly TypeTags<FilmColorType> FilmColorTypeTags = new TypeTags<FilmColorType>();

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

        /// <summary>
        /// Assigns the values from another instance
        /// </summary>
        /// <param name="other">The other instance</param>
        public void AssignValues(Film other)
        {
            if (ReferenceEquals(other, null)) throw new ArgumentNullException("other");
            base.AssignValues(other);

            // Copy values
            Type = other.Type;
            ColorType = other.ColorType;
            SensitivityASA = other.SensitivityASA;
        }
    }
}
