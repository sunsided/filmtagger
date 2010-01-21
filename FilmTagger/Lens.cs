using System;
using System.Collections.Generic;
using System.Text;

namespace FilmTagger
{
    public sealed class Lens : IGetCommandLineParameter
    {
        public string Name { get; set; }
        public int MinFocalLength { get; set; }
        public int MaxFocalLength { get; set; }

        public bool IsPrime { get { return MinFocalLength == MaxFocalLength; } }

        #region Implementation of IGetCommandLineParameter

        /// <summary>
        /// Gets the command line parameter.
        /// </summary>
        /// <returns></returns>
        public IList<CommandLineParameter> GetCommandLineParameters()
        {
            throw new NotImplementedException();
        }

        #endregion
    }
}
