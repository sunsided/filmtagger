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
    public sealed class DeveloperXmlIo : IXmlIo<Developer>
    {
        /// <summary>
        /// The ID manager to be used
        /// </summary>
        private IdManager IdManager { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="FilmXmlIo"/> class.
        /// </summary>
        /// <param name="idManager">The id manager.</param>
        internal DeveloperXmlIo(IdManager idManager)
        {
            IdManager = idManager;
        }

        /// <summary>
        /// The XML tag of this element
        /// </summary>
        public string XmlTag
        {
            get { return "Developer"; }
        }

        /// <summary>
        /// Loads a new instance from an XML reader
        /// </summary>
        /// <param name="reader">The reader to use</param>
        /// <returns>The loaded instance</returns>
        public Developer LoadFromXml(XmlReader reader)
        {
            // Skip file start
            if (reader.NodeType == XmlNodeType.None) reader.Read();
            if (reader.NodeType == XmlNodeType.XmlDeclaration) reader.Read();

            // Check for correct node type and name
            if (reader.NodeType != XmlNodeType.Element) throw new ApplicationException("Cannot read Developer entity from the given XML position. Node type: " + reader.NodeType);
            if (!String.Equals(XmlTag, reader.Name, StringComparison.InvariantCultureIgnoreCase)) throw new ApplicationException("Cannot read Developer entity from the given XML position. Node name: " + reader.Name);

            // Read ID
            uint id; if (!UInt32.TryParse(reader["id"], out id)) id = 0;

            // Values to read
            bool useNameAsTag = false;
            string name = String.Empty;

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
                            name = reader.ReadElementContentAsString();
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
            Developer instance = new Developer(name);
            instance.UseNameAsTag = useNameAsTag;
            instance.AddTags(tags);

            // Register element
            if (id > 0) IdManager.RegisterKnownId(instance, id);
            else IdManager.GetOrCreateId(instance);

            return instance;
        }

        /// <summary>
        /// Writes an existing instance to an XML writer
        /// </summary>
        /// <param name="writer">The writer to use</param>
        /// <param name="instance">The instance to write</param>
        public void WriteToXml(XmlWriter writer, Developer instance)
        {
            writer.WriteStartElement(XmlTag);
            uint id = IdManager.GetId(instance);
            if (id > 0) writer.WriteAttributeString("id", id.ToString(CultureInfo.InvariantCulture));
            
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