using System;
using System.Collections.Generic;
using System.Diagnostics;
using FilmTagger.elements.@base;
using FilmTagger.elements.commandline;
using FilmTagger.managers;

namespace FilmTagger.elements
{
    /// <summary>
    /// Class defining a developer
    /// </summary>
    [DebuggerDisplay("{Name}")]
    public sealed class Developer : NamedElementWithTags, IAssignValues<Developer>
    {
        /// <summary>
        /// Developer management
        /// </summary>
        public static Manager<Developer> Manager = new Manager<Developer>();

        /// <summary>
        /// Initializes a new instance of the <see cref="Lens"/> class.
        /// </summary>
        /// <param name="name">The name.</param>
        public Developer(string name)
            : base(name)
        {
        }

        #region Implementation of IGetCommandLineParameter

        /// <summary>
        /// Gets the command line parameter.
        /// </summary>
        /// <returns></returns>
        public override IList<CommandLineParameter> GetCommandLineParameters()
        {
            return base.GetCommandLineParameters();
        }

        #endregion

        /// <summary>
        /// Assigns the values from another instance
        /// </summary>
        /// <param name="other">The other instance</param>
        public void AssignValues(Developer other)
        {
            if (ReferenceEquals(other, null)) throw new ArgumentNullException("other");
            base.AssignValues(other);
        }
    }
}
