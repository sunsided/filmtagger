using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;
using FilmTagger.Properties;

namespace FilmTagger
{
    /// <summary>
    /// Management class for film type enumerations
    /// </summary>
    public static class FilmTypeManagement
    {
        /// <summary>
        /// FilmType translation dictionary
        /// </summary>
        private static IDictionary<FilmType, string> _filmTypeTranslations = null;

        /// <summary>
        /// FilmColorType translation dictionary
        /// </summary>
        private static IDictionary<FilmColorType, string> _filmColorTypeTranslations = null;

        /// <summary>
        /// Initializes the <see cref="FilmTypeManagement"/> class.
        /// </summary>
        static FilmTypeManagement()
        {
            BuildFilmTypeTypeTable();
            BuildFilmColorTypeTypeTable();
        }

        /// <summary>
        /// Gets the film type values.
        /// </summary>
        /// <returns></returns>
        public static KeyValuePair<FilmType, string>[] GetFilmTypeValues()
        {
            List<KeyValuePair<FilmType, string>> values = new List<KeyValuePair<FilmType, string>>();
            foreach (var dictionary in _filmTypeTranslations)
            {
                values.Add(new KeyValuePair<FilmType, string>(dictionary.Key, dictionary.Value));
            }
            return values.ToArray();
        }

        /// <summary>
        /// Gets the film color type values.
        /// </summary>
        /// <returns></returns>
        public static KeyValuePair<FilmColorType, string>[] GetFilmColorTypeValues()
        {
            List<KeyValuePair<FilmColorType, string>> values = new List<KeyValuePair<FilmColorType, string>>();
            foreach (var dictionary in _filmColorTypeTranslations)
            {
                values.Add(new KeyValuePair<FilmColorType, string>(dictionary.Key, dictionary.Value));
            }
            return values.ToArray();
        }

        /// <summary>
        /// Builds the film type type table.
        /// </summary>
        private static void BuildFilmTypeTypeTable()
        {
            if(_filmTypeTranslations != null) return;
            _filmTypeTranslations = new Dictionary<FilmType, string>();

            Array values = Enum.GetValues(typeof(FilmType));
            for(int i=0; i<values.Length; ++i)
            {
                FilmType key = (FilmType) values.GetValue(i);

                string translationKey = GetTranslationKey(key);
                Trace.Assert(translationKey != null, "translation key is null");
                string translation = GetTranslation(translationKey);

                _filmTypeTranslations.Add(key, translation);
            }
        }

        /// <summary>
        /// Builds the film type type table.
        /// </summary>
        private static void BuildFilmColorTypeTypeTable()
        {
            if (_filmColorTypeTranslations != null) return;
            _filmColorTypeTranslations = new Dictionary<FilmColorType, string>();

            Array values = Enum.GetValues(typeof(FilmColorType));
            for (int i = 0; i < values.Length; ++i)
            {
                FilmColorType key = (FilmColorType)values.GetValue(i);

                string translationKey = GetTranslationKey(key);
                Trace.Assert(translationKey != null, "translation key is null");
                string translation = GetTranslation(translationKey);

                _filmColorTypeTranslations.Add(key, translation);
            }
        }

        /// <summary>
        /// Gets the translation key.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <returns></returns>
        private static string GetTranslationKey<T>(T value)
        {
            FieldInfo info = typeof(T).GetField(Enum.GetName(typeof(T), value));
            TranslationKeyAttribute attribute = (TranslationKeyAttribute)Attribute.GetCustomAttribute(info, typeof(TranslationKeyAttribute));
            if (attribute == null) return null;
            return attribute.Key;
        }

        /// <summary>
        /// Gets the translation.
        /// </summary>
        /// <param name="key">The key.</param>
        /// <returns></returns>
        private static string GetTranslation(string key)
        {
            return Resources.ResourceManager.GetString(key);
        }
    }
}
