using System;
using System.Globalization;
using System.Xml;
using FilmTagger.elements;
using FilmTagger.elements.@base;
using FilmTagger.managers;

namespace FilmTagger.io.xml
{
    /// <summary>
    /// I/O for lens data
    /// </summary>
    public sealed class LensXmlIo : IXmlIo<Lens>
    {
        /// <summary>
        /// The ID manager to be used
        /// </summary>
        private IdManager IdManager { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="FilmXmlIo"/> class.
        /// </summary>
        /// <param name="idManager">The id manager.</param>
        internal LensXmlIo(IdManager idManager)
        {
            IdManager = idManager;
        }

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
            // Skip file start
            if (reader.NodeType == XmlNodeType.None) reader.Read();
            if (reader.NodeType == XmlNodeType.XmlDeclaration) reader.Read();

            // Check for correct node type and name
            if (reader.NodeType != XmlNodeType.Element) throw new ApplicationException("Cannot read Lens entity from the given XML position. Node type: " + reader.NodeType);
            if (!String.Equals(XmlTag, reader.Name, StringComparison.InvariantCultureIgnoreCase)) throw new ApplicationException("Cannot read Lens entity from the given XML position. Node name: " + reader.Name);

            // Read ID
            uint id; if (!UInt32.TryParse(reader["id"], out id)) id = 0;

            // Read prime flag
            bool isPrime; if (!Boolean.TryParse(reader["isPrime"], out isPrime)) isPrime = false;

            // Values to read
            bool useNameAsTag = false;
            string lensName = String.Empty;
            int minFocalLength = 0, maxFocalLength = 0;
            float smallestApertureValue = 0.0F, largestApertureValue = 0.0F;

            // Tag reader
            ElementWithTags tags = null;
            TagXmlIo tagXmlIo = new TagXmlIo();

            // Loop contents
            bool canSkip = false;
            while (canSkip || reader.Read())
            {
                if (reader.NodeType == XmlNodeType.EndElement) break;

                canSkip = false;
                switch(reader.Name.ToUpperInvariant())
                {
                    case "NAME":
                        {
                            if (!Boolean.TryParse(reader["useAsTag"], out useNameAsTag)) useNameAsTag = false;
                            lensName = reader.ReadElementContentAsString();
                            canSkip = true;
                            break;
                        }
                    case "FOCALLENGTH":
                        {
                            if (!Int32.TryParse(reader["smallestValue"], out minFocalLength)) minFocalLength = 0;
                            if (!Int32.TryParse(reader["largestValue"], out maxFocalLength)) maxFocalLength = isPrime ? minFocalLength : 0;
                            break;
                        }
                    case "APERTURE":
                        {
                            if (!Single.TryParse(reader["smallestValue"], NumberStyles.Any, CultureInfo.InvariantCulture, out smallestApertureValue)) smallestApertureValue = 0.0F;
                            if (!Single.TryParse(reader["largestValue"], NumberStyles.Any, CultureInfo.InvariantCulture, out largestApertureValue)) largestApertureValue = isPrime ? smallestApertureValue : 0;
                            break;
                        }
                    case TagXmlIo.XmlTagUpperInvariant:
                        {
                            XmlReader tagReader = reader.ReadSubtree();
                            tagReader.Read();
                            tags = tagXmlIo.LoadFromXml(tagReader);
                            tagReader.Close();
                            break;
                        }
                }
            } 

            // Create lens instance
            Lens lens = new Lens(lensName, minFocalLength, maxFocalLength, smallestApertureValue, largestApertureValue);
            lens.UseNameAsTag = useNameAsTag;
            lens.AddTags(tags);

            // Register element
            if (id > 0) IdManager.RegisterKnownId(lens, id);
            else IdManager.GetOrCreateId(lens);

            return lens;
        }

        /// <summary>
        /// Writes an existing instance to an XML writer
        /// </summary>
        /// <param name="writer">The writer to use</param>
        /// <param name="instance">The instance to write</param>
        public void WriteToXml(XmlWriter writer, Lens instance)
        {
            writer.WriteStartElement(XmlTag);
            uint id = IdManager.GetId(instance);
            if (id > 0) writer.WriteAttributeString("id", id.ToString(CultureInfo.InvariantCulture));
            writer.WriteAttributeString("isPrime", instance.IsPrime ? Boolean.TrueString : Boolean.FalseString);
            
            // Write the name
            writer.WriteStartElement("Name");
            writer.WriteAttributeString("useAsTag", instance.UseNameAsTag ? Boolean.TrueString : Boolean.FalseString);
            writer.WriteCData(instance.Name);
            writer.WriteEndElement();

            // Write the focal length(s)
            writer.WriteStartElement("FocalLength");
            writer.WriteAttributeString("smallestValue", instance.MinFocalLength.ToString(CultureInfo.InvariantCulture));
            if (!instance.IsPrime) writer.WriteAttributeString("largestValue", instance.MaxFocalLength.ToString(CultureInfo.InvariantCulture));
            writer.WriteEndElement();

            // Write the aperture value(s)
            writer.WriteStartElement("Aperture");
            writer.WriteAttributeString("smallestValue", instance.MaxApertureValue.ToString("0.0", CultureInfo.InvariantCulture));
            if (!instance.IsPrime) writer.WriteAttributeString("largestValue", instance.MinApertureValue.ToString("0.0", CultureInfo.InvariantCulture));
            writer.WriteEndElement();

            // Write the tags
            TagXmlIo tags = new TagXmlIo();
            tags.WriteToXml(writer, instance);

            writer.WriteEndElement();
        }
    }
}
