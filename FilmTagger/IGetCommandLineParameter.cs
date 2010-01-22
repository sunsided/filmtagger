using System.Collections.Generic;

namespace FilmTagger
{
    /// <summary>
    /// Interface for classes that can return a command line parameter
    /// </summary>
    public interface IGetCommandLineParameter
    {
        /// <summary>
        /// Gets the command line parameters.
        /// </summary>
        /// <returns></returns>
        IList<CommandLineParameter> GetCommandLineParameters();
    }
}
