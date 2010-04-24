using System.ComponentModel;

namespace FilmTagger.elements.enums
{
    /// <summary>
    /// Film type definition
    /// </summary>
    public enum FilmType
    {
        /// <summary>
        /// Undefined
        /// </summary>
        [TranslationKey("FilmType_NotSet")]
        [Description("Film type is not set.")]
        NotSet = 0,

        /// <summary>
        /// Negative
        /// </summary>
        [TranslationKey("FilmType_Negative")]
        [Description("Film is a negative film.")]
        Negative,

        /// <summary>
        /// B/W Slide
        /// </summary>
        [TranslationKey("FilmType_Slide")]
        [Description("Film is a slide film.")]
        Slide,

        /// <summary>
        /// Instant film
        /// </summary>
        [TranslationKey("FilmType_Instant")]
        [Description("Film is an instant film.")]
        Instant
    }
}
