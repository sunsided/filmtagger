using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;

namespace FilmTagger
{
    /// <summary>
    /// Class defining a lens setting
    /// </summary>
    [DebuggerDisplay("{MinFocalLength}-{MaxFocalLength}mm f/{MaxAperture}-{MinAperture}")]
    public sealed class Lens : IGetCommandLineParameter
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="Lens"/> class.
        /// </summary>
        /// <param name="name">The name.</param>
        /// <param name="focalLength">The focal length.</param>
        public Lens(string name, int focalLength)
        {
            Name = name;
            MinFocalLength = focalLength;
            MaxFocalLength = focalLength;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Lens"/> class.
        /// </summary>
        /// <param name="name">The name.</param>
        /// <param name="focalLength">The focal length.</param>
        /// <param name="minAperture">The minimum aperture</param>
        /// <param name="maxAperture">The maximum aperture</param>
        public Lens(string name, int focalLength, float maxAperture, float minAperture)
            :this(name, focalLength)
        {
            if (maxAperture < 0) throw new ArgumentOutOfRangeException("maxAperture", "Aperture value must be larger than zero.");
            if (minAperture < 0) throw new ArgumentOutOfRangeException("minAperture", "Aperture value must be larger than zero.");
            MinAperture = minAperture;
            MaxAperture = maxAperture;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Lens"/> class.
        /// </summary>
        /// <param name="name">The name.</param>
        /// <param name="minFocalLength">The minimum focal length.</param>
        /// <param name="maxFocalLength">The maximum focal length.</param>
        public Lens(string name, int minFocalLength, int maxFocalLength)
        {
            Name = name;
            MinFocalLength = minFocalLength;
            MaxFocalLength = maxFocalLength;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Lens"/> class.
        /// </summary>
        /// <param name="name">The name.</param>
        /// <param name="minFocalLength">The minimum focal length.</param>
        /// <param name="maxFocalLength">The maximum focal length.</param>
        /// <param name="minAperture">The minimum aperture</param>
        /// <param name="maxAperture">The maximum aperture</param>
        public Lens(string name, int minFocalLength, int maxFocalLength, float maxAperture, float minAperture)
            : this(name, minFocalLength, maxFocalLength)
        {
            if (maxAperture <= 0) throw new ArgumentOutOfRangeException("maxAperture", "Aperture value must be larger than zero.");
            if (minAperture <= 0) throw new ArgumentOutOfRangeException("minAperture", "Aperture value must be larger than zero.");
            MinAperture = minAperture;
            MaxAperture = maxAperture;
        }

        /// <summary>
        /// Gets or sets the name.
        /// </summary>
        /// <value>The name.</value>
        public string Name { get; private set; }
        
        /// <summary>
        /// Gets or sets the length of the minimum focal length.
        /// </summary>
        /// <value>The length of the minimum focal length.</value>
        public int MinFocalLength { get; private set; }

        /// <summary>
        /// Gets or sets the length of the maximum focal length.
        /// </summary>
        /// <value>The length of the maximum focal length.</value>
        public int MaxFocalLength { get; private set; }

        /// <summary>
        /// Gets or sets the length of the minimum aperture.
        /// </summary>
        /// <value>The length of the minimum aperture.</value>
        public float MinAperture { get; private set; }

        /// <summary>
        /// Gets or sets the length of the maximum aperture.
        /// </summary>
        /// <value>The length of the maximum aperture.</value>
        public float MaxAperture { get; private set; }

        /// <summary>
        /// Gets a value indicating whether this instance is a prime lens.
        /// </summary>
        /// <value><c>true</c> if this instance is a prime lens; otherwise, <c>false</c>.</value>
        public bool IsPrime { get { return MinFocalLength == MaxFocalLength; } }

        #region Implementation of IGetCommandLineParameter

        /// <summary>
        /// Gets the command line parameter.
        /// </summary>
        /// <returns></returns>
        public IList<CommandLineParameter> GetCommandLineParameters()
        {
            return new List<CommandLineParameter>
                       {
                           new CommandLineParameter("Lens", Name),
                           new CommandLineParameter("DNGLensInfo", String.Format("{0}/10 {1}/10 {2}/10 {3}/10", MinFocalLength*10, MaxFocalLength*10, (int)(MaxAperture*10), (int)(MinAperture*10))),
                           new CommandLineParameter("MaxApertureValue", MaxAperture.ToString("0.0", CultureInfo.InvariantCulture)),
                       };
        }

        #endregion
    }
}
