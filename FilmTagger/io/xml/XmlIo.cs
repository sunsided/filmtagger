using System;
using System.Globalization;
using System.Xml;
using FilmTagger.elements;
using FilmTagger.elements.@base;
using FilmTagger.Properties;

namespace FilmTagger.io.xml
{
    /// <summary>
    /// I/O for lens data
    /// </summary>
    public sealed class XmlIo
    {
        /// <summary>
        /// The XML tag of this element
        /// </summary>
        public string XmlTag
        {
            get { return "FilmTagger"; }
        }

        /// <summary>
        /// Loads a new instance from an XML reader
        /// </summary>
        /// <param name="reader">The reader to use</param>
        /// <returns>The loaded instance</returns>
        public void LoadFromXml(XmlReader reader)
        {
            // Skip file start
            if (reader.NodeType == XmlNodeType.None) reader.Read();
            if (reader.NodeType == XmlNodeType.XmlDeclaration) reader.Read();

            // Check for correct node type and name
            if (reader.NodeType != XmlNodeType.Element) throw new ApplicationException("Cannot read Camera entity from the given XML position. Node type: " + reader.NodeType);
            if (!String.Equals(XmlTag, reader.Name, StringComparison.InvariantCultureIgnoreCase)) throw new ApplicationException("Cannot read Camera entity from the given XML position. Node name: " + reader.Name);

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
        }

        /// <summary>
        /// Writes an existing instance to an XML writer
        /// </summary>
        /// <param name="writer">The writer to use</param>
        public void WriteToXml(XmlWriter writer)
        {
            writer.WriteStartDocument();
            writer.WriteDocType(XmlTag, "FilmTagger/1.0", Resources.XmlDoctypeUrl, null);

            writer.WriteStartElement(XmlTag, "FilmTagger/1.0");
            writer.WriteAttributeString("xmlns", "xsi", null, "http://www.w3.org/2001/XMLSchema-instance");
            writer.WriteAttributeString("xsi", "schemaLocation", null, "FilmTagger/1.0 " + Resources.XmlSchemaUrl);
            writer.WriteAttributeString("version", "1.0");
            writer.WriteAttributeString("lastSaveDate", DateTime.UtcNow.ToString("s"));

            // write films
            Film[] films = Film.Manager.GetElements();
            FilmXmlIo filmXmlIo = new FilmXmlIo();
            for (int i = 0; i < films.Length; ++i )
            {
                filmXmlIo.WriteToXml(writer, films[i]);
            }

            // write developers
            Developer[] developers = Developer.Manager.GetElements();
            DeveloperXmlIo developerXmlIo = new DeveloperXmlIo();
            for (int i = 0; i < developers.Length; ++i)
            {
                developerXmlIo.WriteToXml(writer, developers[i]);
            }

            // write recipes
            DevelopmentRecipe[] recipes = DevelopmentRecipe.Manager.GetElements();
            RecipeXmlIo recipeXmlIo = new RecipeXmlIo();
            for (int i = 0; i < recipes.Length; ++i)
            {
                recipeXmlIo.WriteToXml(writer, recipes[i]);
            }

            // write lenses
            Lens[] lenses = Lens.Manager.GetElements();
            LensXmlIo lensXmlIo = new LensXmlIo();
            for (int i = 0; i < lenses.Length; ++i)
            {
                lensXmlIo.WriteToXml(writer, lenses[i]);
            }

            // write cameras
            Camera[] cameras = Camera.Manager.GetElements();
            CameraXmlIo cameraXmlIo = new CameraXmlIo();
            for (int i = 0; i < cameras.Length; ++i)
            {
                cameraXmlIo.WriteToXml(writer, cameras[i]);
            }

            writer.WriteEndElement();
        }
    }
}