using System.Xml;
using FilmTagger.elements.@base;

namespace FilmTagger.io.xml
{
    /// <summary>
    /// Interface for XML IO classes
    /// </summary>
    /// <typeparam name="T">The element to serialize</typeparam>
    public interface IXmlIo<T> where T : ElementWithTags
    {
        /// <summary>
        /// The XML tag of this element
        /// </summary>
        string XmlTag { get; }

        /// <summary>
        /// Loads a new instance from an XML reader
        /// </summary>
        /// <param name="reader">The reader to use</param>
        /// <returns>The loaded instance</returns>
        T LoadFromXml(XmlReader reader);

        /// <summary>
        /// Writes an existing instance to an XML writer
        /// </summary>
        /// <param name="writer">The writer to use</param>
        /// <param name="instance">The instance to write</param>
        void WriteToXml(XmlWriter writer, T instance);
    }
}
