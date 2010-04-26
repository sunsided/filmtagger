using System;
using System.Globalization;
using System.Xml;
using FilmTagger.elements;
using FilmTagger.elements.@base;
using FilmTagger.elements.enums;
using FilmTagger.managers;

namespace FilmTagger.io.xml
{
    /// <summary>
    /// I/O for lens data
    /// </summary>
    internal sealed class FilmXmlIo : IXmlIo<Film>
    {
        /// <summary>
        /// The ID manager to be used
        /// </summary>
        private IdManager IdManager { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="FilmXmlIo"/> class.
        /// </summary>
        /// <param name="idManager">The id manager.</param>
        internal FilmXmlIo(IdManager idManager)
        {
            IdManager = idManager;
        }

        /// <summary>
        /// The XML tag of this element
        /// </summary>
        public string XmlTag
        {
            get { return "Film"; }
        }

        /// <summary>
        /// Loads a new instance from an XML reader
        /// </summary>
        /// <param name="reader">The reader to use</param>
        /// <returns>The loaded instance</returns>
        public Film LoadFromXml(XmlReader reader)
        {
            // Skip file start
            if (reader.NodeType == XmlNodeType.None) reader.Read();
            if (reader.NodeType == XmlNodeType.XmlDeclaration) reader.Read();

            // Check for correct node type and name
            if (reader.NodeType != XmlNodeType.Element) throw new ApplicationException("Cannot read Film entity from the given XML position. Node type: " + reader.NodeType);
            if (!String.Equals(XmlTag, reader.Name, StringComparison.InvariantCultureIgnoreCase)) throw new ApplicationException("Cannot read Film entity from the given XML position. Node name: " + reader.Name);

            // Read ID
            uint id; if (!UInt32.TryParse(reader["id"], out id)) id = 0;

            // Read speed
            int speed; if (!Int32.TryParse(reader["speedAsa"], out speed)) speed = 100;

            // Read film type
            int filmType; if (!Int32.TryParse(reader["type"], out filmType)) filmType = 0;
            FilmType type = (FilmType)filmType;

            // Read film type
            int filmColorType; if (!Int32.TryParse(reader["ctype"], out filmColorType)) filmColorType = 0;
            FilmColorType colorType = (FilmColorType)filmColorType;

            // Values to read
            bool useNameAsTag = false;
            string lensName = String.Empty;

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
            Film film = new Film(lensName, speed, type, colorType);
            film.UseNameAsTag = useNameAsTag;
            film.AddTags(tags);

            // Register element
            if (id > 0) IdManager.RegisterKnownId(film, id);
            else IdManager.GetOrCreateId(film);

            return film;
        }

        /// <summary>
        /// Writes an existing instance to an XML writer
        /// </summary>
        /// <param name="writer">The writer to use</param>
        /// <param name="instance">The instance to write</param>
        public void WriteToXml(XmlWriter writer, Film instance)
        {
            writer.WriteStartElement(XmlTag);
            uint id = IdManager.GetId(instance);
            if (id > 0) writer.WriteAttributeString("id", id.ToString(CultureInfo.InvariantCulture));
            writer.WriteAttributeString("speedAsa", instance.SensitivityASA.ToString(CultureInfo.InvariantCulture));
            writer.WriteAttributeString("type", ((int)instance.Type).ToString(CultureInfo.InvariantCulture));
            writer.WriteAttributeString("ctype", ((int)instance.ColorType).ToString(CultureInfo.InvariantCulture));
            
            // Write the name
            writer.WriteStartElement("Name");
            writer.WriteAttributeString("useAsTag", instance.UseNameAsTag ? Boolean.TrueString : Boolean.FalseString);
            writer.WriteCData(instance.Name);
            writer.WriteEndElement();

            // Write the tags
            TagXmlIo tags = new TagXmlIo();
            tags.WriteToXml(writer, instance);

            writer.WriteEndElement();
        }
    }
}
