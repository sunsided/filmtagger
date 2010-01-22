using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;

namespace FilmTagger
{
    // TODO: Support serial number

    /// <summary>
    /// Class defining a lens setting
    /// </summary>
    [DebuggerDisplay("{MinFocalLength}-{MaxFocalLength}mm f/{MaxAperture}-{MinMaxAperture}")]
    public sealed class Lens : ElementWithTags
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="Lens"/> class.
        /// </summary>
        /// <param name="name">The name.</param>
        /// <param name="focalLength">The focal length.</param>
        public Lens(string name, int focalLength)
        {
            if(String.IsNullOrEmpty(name)) throw new ArgumentException("Name must not be empty", "name");

            Name = name.Trim();
            MinFocalLength = focalLength;
            MaxFocalLength = focalLength;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Lens"/> class.
        /// </summary>
        /// <param name="name">The name.</param>
        /// <param name="focalLength">The focal length.</param>
        /// <param name="maxAperture">The maximum aperture (smallest number)</param>
        public Lens(string name, int focalLength, float maxAperture)
            :this(name, focalLength)
        {
            if (maxAperture < 0) throw new ArgumentOutOfRangeException("maxAperture", "Aperture value must be larger than zero.");

            MaxAperture = maxAperture;
            MinMaxAperture = maxAperture;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Lens"/> class.
        /// </summary>
        /// <param name="name">The name.</param>
        /// <param name="minFocalLength">The minimum focal length.</param>
        /// <param name="maxFocalLength">The maximum focal length.</param>
        public Lens(string name, int minFocalLength, int maxFocalLength)
        {
            if (String.IsNullOrEmpty(name)) throw new ArgumentException("Name must not be empty", "name");
            if (maxFocalLength <= 0) throw new ArgumentOutOfRangeException("maxFocalLength", "Focal length value must be larger than zero.");
            if (minFocalLength <= 0) throw new ArgumentOutOfRangeException("minFocalLength", "Focal length value must be larger than zero.");

            // Swap min and max focal length if necessary
            if (MaxFocalLength < MinFocalLength)
            {
                int tmp = MaxFocalLength;
                MinFocalLength = MaxFocalLength;
                MaxFocalLength = tmp;
            }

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
        /// <param name="maxAperture">The maximum aperture (smallest number)</param>
        /// <param name="minMaxAperture">The minimum aperture (largest number)</param>
        public Lens(string name, int minFocalLength, int maxFocalLength, float maxAperture, float minMaxAperture)
            : this(name, minFocalLength, maxFocalLength)
        {
            if (maxAperture <= 0) throw new ArgumentOutOfRangeException("maxAperture", "Aperture value must be larger than zero.");
            if (minMaxAperture <= 0) throw new ArgumentOutOfRangeException("minMaxAperture", "Aperture value must be larger than zero.");

            // Swap min and max aperture if necessary
            if (minMaxAperture < maxAperture)
            {
                float tmp = minMaxAperture;
                minMaxAperture = maxAperture;
                maxAperture = tmp;
            }
            
            MinMaxAperture = minMaxAperture;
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
        public float MinMaxAperture { get; private set; }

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

        /// <summary>
        /// Gets or sets a value indicating whether the lens name should be used as a tag
        /// </summary>
        /// <value><c>true</c> if lens name should be used as a tag; otherwise, <c>false</c>.</value>
        public bool UseLensNameAsTag { get; set; }

        #region Implementation of IGetCommandLineParameter

        /// <summary>
        /// Gets the command line parameter.
        /// </summary>
        /// <returns></returns>
        public override IList<CommandLineParameter> GetCommandLineParameters()
        {
            List<CommandLineParameter> list = new List<CommandLineParameter>(base.GetCommandLineParameters());
            list.Add(new CommandLineParameter("EXIF:Lens", Name));
            list.Add(new CommandLineParameter("LensModel", Name));
            list.Add(new CommandLineParameter("DNGLensInfo", String.Format(
                                                                 CultureInfo.InvariantCulture,
                                                                 "{0}/10 {1}/10 {2}/10 {3}/10",
                                                                 MinFocalLength*10,
                                                                 MaxFocalLength*10,
                                                                 (int) (Math.Round(MaxAperture, 1)*10),
                                                                 (int) (Math.Round(MinMaxAperture, 1)*10))));
            list.Add(new CommandLineParameter("EXIF:MaxApertureValue", MaxAperture.ToString("0.0", CultureInfo.InvariantCulture)));
            if(UseLensNameAsTag) list.Add(new CommandLineParameter("Keywords", Name));
            return list;
        }

        #endregion
    }
}
