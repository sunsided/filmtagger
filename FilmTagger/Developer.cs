using System.Collections.Generic;
using System.Diagnostics;

namespace FilmTagger
{
    /// <summary>
    /// Class defining a developer
    /// </summary>
    [DebuggerDisplay("{Name}")]
    public sealed class Developer : NamedElementWithId
    {
        /// <summary>
        /// Developer management
        /// </summary>
        public static Manager<Developer> Developers = new Manager<Developer>();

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
    }
}
