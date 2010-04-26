using System.Collections.Generic;
using System.Diagnostics;
using FilmTagger.elements.@base;
using FilmTagger.elements.commandline;
using FilmTagger.managers;

namespace FilmTagger.elements
{
    /// <summary>
    /// Class defining a film
    /// </summary>
    [DebuggerDisplay("{Name}")]
    public sealed class Camera : NamedElementWithId
    {
        /// <summary>
        /// Film management
        /// </summary>
        public static Manager<Camera> Manager = new Manager<Camera>();

        /// <summary>
        /// Initializes a new instance of the <see cref="Camera"/> class.
        /// </summary>
        /// <param name="name">The name.</param>
        public Camera(string name)
            : base(name, true)
        {
        }
        
        #region Implementation of IGetCommandLineParameter

        /// <summary>
        /// Gets the command line parameter.
        /// </summary>
        /// <returns></returns>
        public override IList<CommandLineParameter> GetCommandLineParameters()
        {
            List<CommandLineParameter> parameters = new List<CommandLineParameter>(base.GetCommandLineParameters());
            return parameters;
        }

        #endregion
    }
}
