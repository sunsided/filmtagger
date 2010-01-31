using System;
using System.Globalization;
using System.Xml;

namespace FilmTagger.io
{
    /// <summary>
    /// I/O for lens data
    /// </summary>
    public sealed class LensXmlIo : IXmlIo<Lens>
    {
        #region Implementation of IXmlIo<Lens>

        /// <summary>
        /// The XML tag of this element
        /// </summary>
        public string XmlTag
        {
            get { return "Lens"; }
        }

        /// <summary>
        /// Loads a new instance from an XML reader
        /// </summary>
        /// <param name="reader">The reader to use</param>
        /// <returns>The loaded instance</returns>
        public Lens LoadFromXml(XmlReader reader)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Writes an existing instance to an XML writer
        /// </summary>
        /// <param name="writer">The writer to use</param>
        /// <param name="instance">The instance to write</param>
        public void WriteToXml(XmlWriter writer, Lens instance)
        {
            writer.WriteStartElement(XmlTag);
            uint id = InternalIdManager.GetId(instance);
            if (id > 0) writer.WriteAttributeString("id", id.ToString(CultureInfo.InvariantCulture));
            writer.WriteAttributeString("isPrime", instance.IsPrime ? "true" : "false");
            
            // Write the name
            writer.WriteStartElement("Name");
            writer.WriteAttributeString("useAsTag", instance.UseLensNameAsTag ? "true" : "false");
            writer.WriteCData(instance.Name);
            writer.WriteEndElement();

            // Write the focal length(s)
            writer.WriteStartElement("FocalLength");
            writer.WriteAttributeString("smallestValue", instance.MinFocalLength.ToString(CultureInfo.InvariantCulture));
            if (!instance.IsPrime) writer.WriteAttributeString("largestValue", instance.MaxFocalLength.ToString(CultureInfo.InvariantCulture));
            writer.WriteEndElement();

            // Write the aperture value(s)
            writer.WriteStartElement("Aperture");
            writer.WriteAttributeString("smallestValue", instance.MinMaxAperture.ToString("0.0", CultureInfo.InvariantCulture));
            if (!instance.IsPrime) writer.WriteAttributeString("largestValue", instance.MaxAperture.ToString("0.0", CultureInfo.InvariantCulture));
            writer.WriteEndElement();

            // Write the tags
            TagXmlIo tags = new TagXmlIo();
            tags.WriteToXml(writer, instance);

            writer.WriteEndElement();
        }

        #endregion
    }
}
