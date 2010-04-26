using System;
using System.Collections.Generic;
using System.Diagnostics;
using FilmTagger.elements.@base;
using FilmTagger.elements.commandline;
using FilmTagger.managers;
using FilmTagger.Properties;

namespace FilmTagger.elements
{
    /// <summary>
    /// Class defining a film
    /// </summary>
    [DebuggerDisplay("{Name}")]
    public sealed class Camera : NamedElementWithTags, IAssignValues<Camera>
    {
        // TODO: Support serial numbers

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

        /// <summary>
        /// Assigns the values from another instance
        /// </summary>
        /// <param name="other">The other instance</param>
        public void AssignValues(Camera other)
        {
            if (ReferenceEquals(other, null)) throw new ArgumentNullException("other");
            base.AssignValues(other);
        }
    }
}
