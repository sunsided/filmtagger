using System;
using System.Diagnostics;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using FilmTagger.elements;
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
        /// Gets the XML doctype
        /// </summary>
        /// <returns>The DTD</returns>
        public static string GetXmlDoctype()
        {
            return Resources.XmlDoctype;
        }

        /// <summary>
        /// Gets the XML Schema
        /// </summary>
        /// <returns>The XSD</returns>
        public static string GetXmlSchemaString()
        {
            return Resources.XmlSchema;
        }

        /// <summary>
        /// Gets an <see cref="XmlReader"/> for the XML Schema document
        /// </summary>
        /// <returns>An <see cref="XmlReader"/> for the XSD</returns>
        public static XmlSchema GetXmlSchema()
        {
            StringReader reader = new StringReader(Resources.XmlSchema);
            return XmlSchema.Read(reader, OnValidationEvent);
        }

        /// <summary>
        /// Called when an XML Validation event occurs
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private static void OnValidationEvent( Object sender, ValidationEventArgs e)
        {
            throw new NotImplementedException("XML Schema Validation not implemented.");
        }
 

        /// <summary>
        /// Loads a new instance from an XML reader
        /// </summary>
        /// <param name="reader">The reader to use</param>
        /// <returns>The loaded instance</returns>
        public bool LoadFromXml(XmlReader reader)
        {
            try
            {
                // Skip file start
                if (reader.NodeType == XmlNodeType.None) reader.Read();
                if (reader.NodeType == XmlNodeType.XmlDeclaration) reader.Read();

                // Prepare readers
                FilmXmlIo filmXmlIo = new FilmXmlIo();
                DeveloperXmlIo developerXmlIo = new DeveloperXmlIo();
                RecipeXmlIo recipeXmlIo = new RecipeXmlIo();
                LensXmlIo lensXmlIo = new LensXmlIo();
                CameraXmlIo cameraXmlIo = new CameraXmlIo();

                // Loop contents
                reader.ReadToFollowing(XmlTag);
                while (reader.Read())
                {
                    switch (reader.Name.ToUpperInvariant())
                    {
                        case "FILM":
                            {
                                Film element = filmXmlIo.LoadFromXml(reader);
                                Film.Manager.Add(element);
                                break;
                            }
                        case "DEVELOPER":
                            {
                                Developer element = developerXmlIo.LoadFromXml(reader);
                                Developer.Manager.Add(element);
                                break;
                            }
                        case "RECIPE":
                            {
                                DevelopmentRecipe element = recipeXmlIo.LoadFromXml(reader);
                                DevelopmentRecipe.Manager.Add(element);
                                break;
                            }
                        case "LENS":
                            {
                                Lens element = lensXmlIo.LoadFromXml(reader);
                                Lens.Manager.Add(element);
                                break;
                            }
                        case "CAMERA":
                            {
                                Camera element = cameraXmlIo.LoadFromXml(reader);
                                Camera.Manager.Add(element);
                                break;
                            }
                    }
                }

                // Success.
                return true;
            }
            catch(XmlSchemaValidationException e)
            {
                // TODO: React on schema validation exception
                Trace.WriteLine("Uncaught XML Schema Validation exception: " + e.Message);
                throw;
            }
        }

        /// <summary>
        /// Writes an existing instance to an XML writer
        /// </summary>
        /// <param name="writer">The writer to use</param>
        public void WriteToXml(XmlWriter writer)
        {
            writer.WriteStartDocument();
            writer.WriteDocType(XmlTag, "urn:FilmTagger:1.0", Resources.XmlDoctypeUrl, null);

            writer.WriteStartElement(XmlTag, "urn:FilmTagger:1.0");
            writer.WriteAttributeString("xmlns", "xsi", null, "http://www.w3.org/2001/XMLSchema-instance");
            writer.WriteAttributeString("xsi", "schemaLocation", null, "urn:FilmTagger:1.0 " + Resources.XmlSchemaUrl);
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