using System.Collections.Generic;
using System.Diagnostics;

namespace FilmTagger
{
    /// <summary>
    /// Class defining a developer
    /// </summary>
    [DebuggerDisplay("{Name}")]
    public sealed class Developer : ElementWithTags
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="Lens"/> class.
        /// </summary>
        /// <param name="name">The name.</param>
        public Developer(string name)
        {
            Name = name.Trim();
        }

        /// <summary>
        /// Gets or sets the name.
        /// </summary>
        /// <value>The name.</value>
        public string Name { get; private set; }

        #region Implementation of IGetCommandLineParameter

        /// <summary>
        /// Gets the command line parameter.
        /// </summary>
        /// <returns></returns>
        public override IList<CommandLineParameter> GetCommandLineParameters()
        {
            List<CommandLineParameter> parameters = new List<CommandLineParameter>(base.GetCommandLineParameters());
            parameters.Add(new CommandLineParameter("Keywords", Name));
            return parameters;
        }

        #endregion
    }
}
