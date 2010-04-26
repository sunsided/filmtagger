using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using FilmTagger.elements.@base;
using FilmTagger.elements.commandline;
using FilmTagger.elements.enums;
using FilmTagger.managers;
using FilmTagger.Properties;

namespace FilmTagger.elements
{
    /// <summary>
    /// Class defining a development recipe
    /// </summary>
    public sealed class DevelopmentRecipe : ElementWithTags, IAssignValues<DevelopmentRecipe>, IComparable<DevelopmentRecipe>
    {
        /// <summary>
        /// Development recipe management
        /// </summary>
        public static Manager<DevelopmentRecipe> Manager = new Manager<DevelopmentRecipe>();

        /// <summary>
        /// Initializes a new instance of the <see cref="Lens"/> class.
        /// </summary>
        /// <param name="film">The film used.</param>
        /// <param name="developer">The developer used</param>
        public DevelopmentRecipe(Film film, Developer developer)
        {
            Film = film;
            Developer = developer;
            DevelopmentTime = TimeSpan.Zero;
        }

        /// <summary>
        /// Gets or sets whether this is a stand development
        /// </summary>
        public bool IsStandDevelopment { get; set; }

        /// <summary>
        /// Gets or sets the film.
        /// </summary>
        /// <value>The film.</value>
        public Film Film { get; private set; }

        /// <summary>
        /// Gets or sets the developer.
        /// </summary>
        /// <value>The developer.</value>
        public Developer Developer { get; private set; }

        /// <summary>
        /// Gets or sets the sensitivity (ASA) the film was developed at
        /// </summary>
        public int TargetSensitivityASA { get; set; }

        /// <summary>
        /// Film sensitivity in DIN
        /// </summary>
        public int TargetSensitivityDIN
        {
            get
            {
                return (int)(10.0D * Math.Log10(TargetSensitivityASA) + 1.0D);
            }
        }

        /// <summary>
        /// Film sensitivity in ISO 5800:1987
        /// </summary>
        public string TargetSensitivityISO
        {
            get
            {
                return TargetSensitivityASA + "/" + TargetSensitivityDIN + "°";
            }
        }

        /// <summary>
        /// Gets or sets the dilution (1+n)
        /// </summary>
        public int Dilution { get; private set; }

        /// <summary>
        /// Gets or sets a user defined dilution
        /// </summary>
        public string DilutionEx { get; private set; }

        /// <summary>
        /// Gets the dilution tag.
        /// </summary>
        /// <value>The dilution tag.</value>
        public string DilutionTag
        {
            get
            {
                if (Dilution >= 0) return "1+" + Dilution.ToString(CultureInfo.InvariantCulture);
                return DilutionEx;
            }
        }

        /// <summary>
        /// Gets a value indicating whether this instance has a dilution value.
        /// </summary>
        /// <value>
        /// 	<c>true</c> if this instance has a dilution value; otherwise, <c>false</c>.
        /// </value>
        public bool HasDilutionValue
        {
            get
            {
                return Dilution >= 0 || !String.IsNullOrEmpty(DilutionEx);
            }
        }

        /// <summary>
        /// Gets a value indicating whether this instance has an extended dilution value.
        /// </summary>
        /// <value>
        /// 	<c>true</c> if this instance has a dilution value; otherwise, <c>false</c>.
        /// </value>
        public bool HasExtendedDilutionValue
        {
            get
            {
                return !String.IsNullOrEmpty(DilutionEx);
            }
        }

        /// <summary>
        /// Sets the dilution (1+n)
        /// </summary>
        /// <param name="waterParts">The parts of water.</param>
        public void SetDilution(int waterParts)
        {
            DilutionEx = String.Empty;
            Dilution = waterParts;
        }

        /// <summary>
        /// Sets the dilution.
        /// </summary>
        /// <param name="extendedDilutionText">The extended dilution text.</param>
        public void SetDilution(string extendedDilutionText)
        {
            Dilution = -1;
            DilutionEx = extendedDilutionText;
        }

        /// <summary>
        /// Clears the dilution values.
        /// </summary>
        public void ClearDilution()
        {
            Dilution = -1;
            DilutionEx = String.Empty;
        }

        /// <summary>
        /// Gets a value indicating whether the developer was in stock solution.
        /// </summary>
        /// <value>
        /// 	<c>true</c> if the developer was in stock solution; otherwise, <c>false</c>.
        /// </value>
        public bool IsStockSolution
        {
            get { return Dilution == 0; }
        }

        /// <summary>
        /// Gets or sets the development time
        /// </summary>
        public TimeSpan DevelopmentTime { get; set; }

        /// <summary>
        /// Gets a value indicating whether this instance has a development time.
        /// </summary>
        /// <value>
        /// 	<c>true</c> if this instance has a development time; otherwise, <c>false</c>.
        /// </value>
        public bool HasDevelopmentTime
        {
            get
            {
                return DevelopmentTime != TimeSpan.Zero;
            }
        }

        /// <summary>
        /// Gets or sets the development temperature
        /// </summary>
        public float Temperature { get; private set; }

        /// <summary>
        /// The temperature unit
        /// </summary>
        public TemperatureUnit TemperatureUnit { get; private set; }

        /// <summary>
        /// Sets the temperature
        /// </summary>
        /// <param name="value">The value</param>
        /// <param name="unit">The unit</param>
        public void SetTemperature(float value, TemperatureUnit unit)
        {
            if (unit == TemperatureUnit.Celsius && (value < 0 || value > 100)) throw new ArgumentOutOfRangeException("value", value, String.Format(Resources.ExceptionExpectedCelsiusRange, 0, 100));
            if (unit == TemperatureUnit.Fahrenheit && (value < 32 || value > 212)) throw new ArgumentOutOfRangeException("value", value, String.Format(Resources.ExceptionExpectedFahrenheitRange, 32, 212));
            Temperature = value;
            TemperatureUnit = unit;
        }

        /// <summary>
        /// Clears the temperature
        /// </summary>
        public void ClearTemperature()
        {
            Temperature = Int32.MinValue;
        }

        /// <summary>
        /// Gets a value indicating whether this instance has a temperature.
        /// </summary>
        /// <value>
        /// 	<c>true</c> if this instance has a temperature; otherwise, <c>false</c>.
        /// </value>
        public bool HasTemperature
        {
            get
            {
                return Temperature > Int32.MinValue;
            }
        }

        /// <summary>
        /// Gets the temperature with unit.
        /// </summary>
        /// <value>The temperature with unit.</value>
        public string TemperatureWithUnit
        {
            get
            {
                if (!HasTemperature) return String.Empty;
                return Temperature.ToString("0.#", CultureInfo.InvariantCulture) + (TemperatureUnit == TemperatureUnit.Celsius ? "°C" : "°F");
            }
        }

        #region FilmDev.org

        /// <summary>
        /// The FilmDev recipe number
        /// </summary>
        public int FilmDevRecipe { get; set; }

        /// <summary>
        /// Gets a value indicating whether this instance has a film dev recipe attached.
        /// </summary>
        /// <value>
        /// 	<c>true</c> if this instance has a film dev recipe; otherwise, <c>false</c>.
        /// </value>
        public bool HasFilmDevRecipe
        {
            get { return FilmDevRecipe > 0; }
        }

        /// <summary>
        /// The FilmDev tag
        /// </summary>
        public string FilmDevTag
        {
            get
            {
                if (!HasFilmDevRecipe) return String.Empty;
                return "filmdev:recipe=" + FilmDevRecipe.ToString(CultureInfo.InvariantCulture);
            }
        }

        /// <summary>
        /// The FilmDev url
        /// </summary>
        public string FilmDevURL
        {
            get
            {
                if (!HasFilmDevRecipe) return String.Empty;
                return "http://filmdev.org/recipe/show/" + FilmDevRecipe.ToString(CultureInfo.InvariantCulture);
            }
        }

        #endregion

        /// <summary>
        /// Gets the development time string.
        /// </summary>
        /// <returns></returns>
        public string GetDevelopmentTimeString()
        {
            StringBuilder devTime = new StringBuilder();

            // If there are hours, add them
            if (DevelopmentTime.Hours > 0) devTime.Append(DevelopmentTime.Hours.ToString(CultureInfo.InvariantCulture) + "h ");

            // Check if there are seconds; if so, add the minutes even if the value is zero
            if (DevelopmentTime.Seconds > 0 || DevelopmentTime.Minutes > 0) devTime.Append(DevelopmentTime.Minutes.ToString(CultureInfo.InvariantCulture) + "m ");

            // If there are seconds, add them
            if (DevelopmentTime.Seconds > 0) devTime.Append(DevelopmentTime.Seconds.ToString(CultureInfo.InvariantCulture) + "s");
            return devTime.ToString().Trim();
        }

        #region Implementation of IGetCommandLineParameter

        /// <summary>
        /// Gets the command line parameter.
        /// </summary>
        /// <returns></returns>
        public override IList<CommandLineParameter> GetCommandLineParameters()
        {
            List<CommandLineParameter> parameters = new List<CommandLineParameter>(base.GetCommandLineParameters());
            if (Developer != null) parameters.AddRange(Developer.GetCommandLineParameters());
            if (HasFilmDevRecipe) parameters.Add(new CommandLineParameter("Keywords", FilmDevTag));
            if (HasTemperature) parameters.Add(new CommandLineParameter("Keywords", TemperatureWithUnit));
            if (IsStockSolution) parameters.Add(new CommandLineParameter("Keywords", "stock"));
            if (HasDilutionValue) parameters.Add(new CommandLineParameter("Keywords", DilutionTag));
            if (IsStandDevelopment) parameters.Add(new CommandLineParameter("Keywords", "stand development"));
            if (HasDevelopmentTime)
            {
                parameters.Add(new CommandLineParameter("Keywords", ((int)DevelopmentTime.TotalMinutes).ToString(CultureInfo.InvariantCulture) + "min"));
                parameters.Add(new CommandLineParameter("Keywords", GetDevelopmentTimeString()));
            }

            // Push or pull processing
            if (TargetSensitivityASA > 0)
            {
                // Add push/pull tags
                if (Film.SensitivityASA > 0)
                {
                    if (TargetSensitivityASA < Film.SensitivityASA) parameters.Add(new CommandLineParameter("Keywords", "pulled"));
                    else if (TargetSensitivityASA > Film.SensitivityASA) parameters.Add(new CommandLineParameter("Keywords", "pushed"));
                }
                
                // Add the target sensitivity
                if(Film.SensitivityASA != TargetSensitivityASA)
                {
                    if (Film.TagSensitivityASA)
                    {
                        parameters.Add(new CommandLineParameter("Keywords", TargetSensitivityASA.ToString(CultureInfo.InvariantCulture)));
                        parameters.Add(new CommandLineParameter("Keywords", TargetSensitivityASA.ToString(CultureInfo.InvariantCulture) + " ASA"));
                    }

                    if (Film.TagSensitivityDIN)
                    {
                        parameters.Add(new CommandLineParameter("Keywords", TargetSensitivityDIN.ToString(CultureInfo.InvariantCulture) + "°"));
                        parameters.Add(new CommandLineParameter("Keywords", TargetSensitivityDIN.ToString(CultureInfo.InvariantCulture) + "° DIN"));
                    }

                    if (Film.TagSensitivityISO)
                    {
                        parameters.Add(new CommandLineParameter("Keywords", TargetSensitivityISO.ToString(CultureInfo.InvariantCulture)));
                    }
                }
            }

            return parameters;
        }

        /// <summary>
        /// Compares to.
        /// </summary>
        /// <param name="obj">The obj.</param>
        /// <returns></returns>
        public int CompareTo(object obj)
        {
            DevelopmentRecipe recipe = obj as DevelopmentRecipe;
            if (recipe == null) throw new ArgumentException();
            int value = Film.CompareTo(recipe.Film);
            if (value == 0) value = Developer.CompareTo(recipe.Developer);
            return value;
        }

        #endregion

        /// <summary>
        /// Assigns the values from another instance
        /// </summary>
        /// <param name="other">The other instance</param>
        public void AssignValues(DevelopmentRecipe other)
        {
            if (ReferenceEquals(other, null)) throw new ArgumentNullException("other");
            base.AssignValues(other);

            // Copy values
            Developer = other.Developer;
            Film = other.Film;
            FilmDevRecipe = other.FilmDevRecipe;
            DevelopmentTime = other.DevelopmentTime;
            IsStandDevelopment = other.IsStandDevelopment;
            Dilution = other.Dilution;
            DilutionEx = other.DilutionEx;
            TargetSensitivityASA = other.TargetSensitivityASA;
            Temperature = other.Temperature;
            TemperatureUnit = other.TemperatureUnit;
        }

        /// <summary>
        /// Gets the name.
        /// </summary>
        /// <returns></returns>
        public override string GetReadableName()
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Compares this instance to another recipe
        /// </summary>
        /// <param name="other">The other.</param>
        /// <returns></returns>
        public int CompareTo(DevelopmentRecipe other)
        {
            return GetReadableName().CompareTo(other.GetReadableName());
        }
    }
}
