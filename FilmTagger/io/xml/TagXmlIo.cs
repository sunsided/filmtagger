using System;
using System.Collections.Generic;
using System.Xml;

namespace FilmTagger.io.xml
{
    /// <summary>
    /// I/O for lens data
    /// </summary>
    public sealed class TagXmlIo
    {
        #region Implementation of IXmlIo<Lens>

        /// <summary>
        /// The XML tag of this element (upper case, culture invariant)
        /// </summary>
        public const string XmlTagUpperInvariant = "TAGS";

        /// <summary>
        /// The XML tag of this element
        /// </summary>
        public string XmlTag
        {
            get { return "Tags"; }
        }

        /// <summary>
        /// Loads a new instance from an XML reader
        /// </summary>
        /// <param name="reader">The reader to use</param>
        /// <returns>The loaded instance</returns>
        public ElementWithTags LoadFromXml(XmlReader reader)
        {
            // Skip file start
            if (reader.NodeType == XmlNodeType.None) reader.Read();
            if (reader.NodeType == XmlNodeType.XmlDeclaration) reader.Read();

            // Check for correct node type and name
            if (reader.NodeType != XmlNodeType.Element) throw new ApplicationException("Cannot read Tags entity from the given XML position. Node type: " + reader.NodeType);
            if (!String.Equals(XmlTag, reader.Name, StringComparison.InvariantCultureIgnoreCase)) throw new ApplicationException("Cannot read Tags entity from the given XML position. Node name: " + reader.Name);

            ElementWithTags element = new ElementWithTags();

            if(!reader.ReadToDescendant("Tag")) return element;
            do
            {
                string value = reader.ReadElementContentAsString();
                element.AddTag(value);
            } while (String.Equals("Tag", reader.Name) || reader.ReadToNextSibling("Tag"));

            return element;
        }

        /// <summary>
        /// Writes an existing instance to an XML writer
        /// </summary>
        /// <param name="writer">The writer to use</param>
        /// <param name="instance">The instance to write</param>
        public void WriteToXml(XmlWriter writer, ElementWithTags instance)
        {
            writer.WriteStartElement(XmlTag);

            IList<string> tags = instance.GetTags();
            for (int i = 0; i < tags.Count; ++i )
            {
                writer.WriteStartElement("Tag");                
                writer.WriteCData(tags[i]);
                writer.WriteEndElement();
            }

            writer.WriteEndElement();
        }

        #endregion
    }
}
