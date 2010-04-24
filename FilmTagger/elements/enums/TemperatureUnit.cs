namespace FilmTagger.elements.enums
{
    /// <summary>
    /// The temperature unit
    /// </summary>
    public enum TemperatureUnit
    {
        /// <summary>
        /// n/a
        /// </summary>
        [TranslationKey("UnknownTemperatureUnit")]
        Unknown = -1,

        /// <summary>
        /// °C
        /// </summary>
        [TranslationKey("DegreeCelsiusUnit")]
        Celsius = 0,

        /// <summary>
        /// °F
        /// </summary>
        [TranslationKey("DegreeFahrenheitUnit")]
        Fahrenheit
    }
}
