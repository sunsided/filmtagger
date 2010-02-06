using System;
using System.Collections.Generic;

namespace FilmTagger
{
    /// <summary>
    /// An element that has a name
    /// </summary>
    public abstract class NamedElementWithId : ElementWithId
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NamedElementWithId"/> class.
        /// </summary>
        private NamedElementWithId() {}

        /// <summary>
        /// Initializes a new instance of the <see cref="NamedElementWithId"/> class.
        /// </summary>
        /// <param name="name">The name.</param>
        protected NamedElementWithId(string name)
        {
            if (String.IsNullOrEmpty(name)) throw new ArgumentException("Name must not be empty", "name");
            Name = name.Trim();
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NamedElementWithId"/> class.
        /// </summary>
        /// <param name="name">The name.</param>
        /// <param name="useAsTag">if set to <c>true</c> [use as tag].</param>
        protected NamedElementWithId(string name, bool useAsTag)
        {
            if (String.IsNullOrEmpty(name)) throw new ArgumentException("Name must not be empty", "name");
            Name = name.Trim();
            UseNameAsTag = useAsTag;
        }

        /// <summary>
        /// Gets or sets the name.
        /// </summary>
        /// <value>The name.</value>
        public string Name { get; protected set; }

        /// <summary>
        /// Gets or sets a value indicating whether the name should be used as a tag
        /// </summary>
        /// <value><c>true</c> if lens name should be used as a tag; otherwise, <c>false</c>.</value>
        public bool UseNameAsTag { get; set; }

        /// <summary>
        /// Gets the command line parameter.
        /// </summary>
        /// <returns></returns>
        public override IList<CommandLineParameter> GetCommandLineParameters()
        {
            List<CommandLineParameter> list = new List<CommandLineParameter>(base.GetCommandLineParameters());
            if (UseNameAsTag) list.Add(new CommandLineParameter("Keywords", Name));
            return list;
        }

        /// <summary>
        /// Compares to.
        /// </summary>
        /// <param name="obj">The obj.</param>
        /// <returns></returns>
        public override int CompareTo(object obj)
        {
            if(!(obj is NamedElementWithId)) throw new ArgumentException();
            return Name.CompareTo(((NamedElementWithId) obj).Name);
        }
    }
}