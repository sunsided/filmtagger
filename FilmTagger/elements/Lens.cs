using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using FilmTagger.elements.@base;
using FilmTagger.elements.commandline;
using FilmTagger.managers;
using FilmTagger.Properties;

namespace FilmTagger.elements
{
    // TODO: Support serial number

    /// <summary>
    /// Class defining a lens setting
    /// </summary>
    [DebuggerDisplay("{MinFocalLength}-{MaxFocalLength}mm f/{MinApertureValue}-{MaxApertureValue}")]
    public sealed class Lens : NamedElementWithTags, IAssignValues<Lens>
    {
        /// <summary>
        /// Lens management
        /// </summary>
        public static Manager<Lens> Manager = new Manager<Lens>();

        /// <summary>
        /// The value by which the aperture value is scaled internally
        /// </summary>
        public const float ApertureValueScalingFactor = 100.0F;

        /// <summary>
        /// Initializes a new instance of the <see cref="Lens"/> class.
        /// </summary>
        /// <param name="name">The name.</param>
        /// <param name="focalLength">The focal length.</param>
        public Lens(string name, int focalLength)
            : base(name)
        {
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
            if (maxAperture < 0) throw new ArgumentOutOfRangeException("maxAperture", Resources.ExceptionApertureValueTooSmall);

            MinApertureValue = maxAperture;
            MaxApertureValue = maxAperture;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Lens"/> class.
        /// </summary>
        /// <param name="name">The name.</param>
        /// <param name="minFocalLength">The minimum focal length.</param>
        /// <param name="maxFocalLength">The maximum focal length.</param>
        private Lens(string name, int minFocalLength, int maxFocalLength)
            : base(name)
        {
            if (maxFocalLength <= 0) throw new ArgumentOutOfRangeException("maxFocalLength", Resources.ExceptionFocalLengthTooSmall);
            if (minFocalLength <= 0) throw new ArgumentOutOfRangeException("minFocalLength", Resources.ExceptionFocalLengthTooSmall);

            // Swap min and max focal length if necessary
            if (MaxFocalLength < MinFocalLength)
            {
                int tmp = MaxFocalLength;
                MinFocalLength = MaxFocalLength;
                MaxFocalLength = tmp;
            }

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
            if (maxAperture <= 0) throw new ArgumentOutOfRangeException("maxAperture", Resources.ExceptionApertureValueTooSmall);
            if (minMaxAperture <= 0) throw new ArgumentOutOfRangeException("minMaxAperture", Resources.ExceptionApertureValueTooSmall);

            // Swap min and max aperture if necessary
            if (minMaxAperture < maxAperture)
            {
                float tmp = minMaxAperture;
                minMaxAperture = maxAperture;
                maxAperture = tmp;
            }
            
            MaxApertureValue = minMaxAperture;
            MinApertureValue = maxAperture;
        }
        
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
        /// The maximum aperture value (smallest aperture) scaled by <see cref="ApertureValueScalingFactor"/>
        /// </summary>
        private float _maxApertureValue;

        /// <summary>
        /// Gets or sets the maximum aperture value (smallest aperture)
        /// </summary>
        /// <value>The maximum aperture value.</value>
        public float MaxApertureValue
        {
            get { return _maxApertureValue / ApertureValueScalingFactor; }
            private set { _maxApertureValue = value * ApertureValueScalingFactor; }
        }
        /// <summary>
        /// The minimum aperture value (largest aperture) scaled by <see cref="ApertureValueScalingFactor"/>
        /// </summary>
        private float _minApertureValue;

        /// <summary>
        /// Gets or sets the minimum aperture value (largest aperture)
        /// </summary>
        /// <value>The minimum aperture value.</value>
        public float MinApertureValue
        {
            get { return _minApertureValue / ApertureValueScalingFactor; }
            private set { _minApertureValue = value * ApertureValueScalingFactor; }
        }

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
                                                                 (int) (Math.Round(MinApertureValue, 1)*10),
                                                                 (int) (Math.Round(MaxApertureValue, 1)*10))));
            list.Add(new CommandLineParameter("EXIF:MaxApertureValue", MinApertureValue.ToString("0.0", CultureInfo.InvariantCulture)));
            return list;
        }

        #endregion

        /// <summary>
        /// Assigns the values from another instance
        /// </summary>
        /// <param name="other">The other instance</param>
        public void AssignValues(Lens other)
        {
            if (ReferenceEquals(other, null)) throw new ArgumentNullException("other");
            base.AssignValues(other);

            // Copy values
            MinApertureValue = other.MinApertureValue;
            MaxApertureValue = other.MaxApertureValue;
            MinFocalLength = other.MinFocalLength;
            MaxFocalLength = other.MaxFocalLength;
        }
    }
}
