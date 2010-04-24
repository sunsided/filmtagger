using System.ComponentModel;

namespace FilmTagger.elements.enums
{
    /// <summary>
    /// Film color type definition
    /// </summary>
    public enum FilmColorType
    {
        /// <summary>
        /// Undefined
        /// </summary>
        [TranslationKey("FilmColorType_NotSet")]
        [Description("Film type is not set.")]
        NotSet = 0,

        /// <summary>
        /// Color
        /// </summary>
        [TranslationKey("FilmColorType_ColorFilm")]
        [Description("Film is a color film.")]
        Color,

        /// <summary>
        /// Black and white
        /// </summary>
        [TranslationKey("FilmColorType_BWFilm")]
        [Description("Film is a black & white film.")]
        BlackWhite,
    }
}
