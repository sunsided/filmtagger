using System;
using System.Reflection;
using FilmTagger.Properties;

namespace FilmTagger
{
    public static class TranslationHelper
    {
        /// <summary>
        /// Gets the translation key.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <returns></returns>
        internal static string GetTranslationKeyFromEnumValue<T>(T value)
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
        internal static string GetTranslation(string key)
        {
            return Resources.ResourceManager.GetString(key);
        }
    }
}
