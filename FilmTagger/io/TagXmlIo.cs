using System;
using System.Collections.Generic;
using System.Xml;

namespace FilmTagger.io
{
    /// <summary>
    /// I/O for lens data
    /// </summary>
    public sealed class TagXmlIo
    {
        #region Implementation of IXmlIo<Lens>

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
        /// <param name="instance"></param>
        /// <returns>The loaded instance</returns>
        public void LoadFromXml(XmlReader reader, ref ElementWithTags instance)
        {
            throw new NotImplementedException();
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
