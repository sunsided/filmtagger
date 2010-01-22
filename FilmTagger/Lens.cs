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
        /// <param name="minAperture">The minimum aperture (largest number)</param>
        public Lens(string name, int focalLength, float maxAperture, float minAperture)
            :this(name, focalLength)
        {
            if (maxAperture < 0) throw new ArgumentOutOfRangeException("maxAperture", "Aperture value must be larger than zero.");
            if (minAperture < 0) throw new ArgumentOutOfRangeException("minAperture", "Aperture value must be larger than zero.");
            
            // Swap min and max aperture if necessary
            if(MinAperture < MaxAperture)
            {
                float tmp = MinAperture;
                MinAperture = MaxAperture;
                MaxAperture = tmp;
            }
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
        /// <param name="minAperture">The minimum aperture (largest number)</param>
        public Lens(string name, int minFocalLength, int maxFocalLength, float maxAperture, float minAperture)
            : this(name, minFocalLength, maxFocalLength)
        {
            if (maxAperture <= 0) throw new ArgumentOutOfRangeException("maxAperture", "Aperture value must be larger than zero.");
            if (minAperture <= 0) throw new ArgumentOutOfRangeException("minAperture", "Aperture value must be larger than zero.");

            // Swap min and max aperture if necessary
            if (MinAperture < MaxAperture)
            {
                float tmp = MinAperture;
                MinAperture = MaxAperture;
                MaxAperture = tmp;
            }
            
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
                                                                 (int) (MaxAperture*10),
                                                                 (int) (MinAperture*10))));
            list.Add(new CommandLineParameter("EXIF:MaxApertureValue", MaxAperture.ToString("0.0", CultureInfo.InvariantCulture)));
            if(UseLensNameAsTag) list.Add(new CommandLineParameter("Keywords", Name));
            return list;
        }

        #endregion
    }
}
