using System;

namespace FilmTagger
{
    /// <summary>
    /// Attribute that marks something to be automatically translated
    /// </summary>
    [AttributeUsage(AttributeTargets.Field, AllowMultiple = false)]
    internal class TranslationKeyAttribute : Attribute
    {
        /// <summary>
        /// The translation key
        /// </summary>
        public string Key { get; private set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="TranslationKeyAttribute"/> class.
        /// </summary>
        /// <param name="key">The key.</param>
        public TranslationKeyAttribute(string key)
        {
            Key = key;
        }
    }
}
