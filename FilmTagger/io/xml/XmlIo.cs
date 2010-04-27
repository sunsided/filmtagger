using System;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Xml;
using System.Xml.Schema;
using FilmTagger.elements;
using FilmTagger.managers;
using FilmTagger.Properties;

namespace FilmTagger.io.xml
{
    /// <summary>
    /// I/O for lens data
    /// </summary>
    public sealed class XmlIo : IFileIo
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
            return Resources.XmlDoctypeDocument;
        }

        /// <summary>
        /// Gets the XML Schema
        /// </summary>
        /// <returns>The XSD</returns>
        public static string GetXmlSchemaString()
        {
            return Resources.XmlSchemaDocument;
        }

        /// <summary>
        /// Gets an <see cref="XmlReader"/> for the XML Schema document
        /// </summary>
        /// <returns>An <see cref="XmlReader"/> for the XSD</returns>
        public static XmlSchema GetXmlSchema()
        {
            StringReader reader = new StringReader(Resources.XmlSchemaDocument);
            return XmlSchema.Read(reader, OnValidationEvent);
        }

        /// <summary>
        /// Called when an XML Validation event occurs
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private static void OnValidationEvent( Object sender, ValidationEventArgs e)
        {
            if (XmlSeverityType.Warning == e.Severity)
            {
                Trace.WriteLine("XML validation warning: " + e.Message);
            }
            else
            {
                // TODO: Show message in case of an error (not warning)
                Trace.WriteLine("XML validation error: " + e.Message);
                Debugger.Break();
            }
        }

        /// <summary>
        /// Loads an XML file
        /// </summary>
        /// <remarks>
        /// This method does not clear the managers. The application (GUI, whatever) needs to take care of that.
        /// </remarks>
        /// <param name="file">The file to load</param>
        /// <returns></returns>
        public bool LoadFromFile(FileInfo file)
        {
            if (file == null) throw new ArgumentNullException("file");

            using (FileStream stream = file.Open(FileMode.Open, FileAccess.Read, FileShare.Read))
            using (BufferedStream bufferedStream = new BufferedStream(stream))
            using (StreamReader streamReader = new StreamReader(bufferedStream, Encoding.UTF8))
            {
                // Get the schema
                XmlSchema schema = GetXmlSchema();

                // Prepare settings
                XmlReaderSettings readerSettings = new XmlReaderSettings();
                readerSettings.ConformanceLevel = ConformanceLevel.Document;
                readerSettings.IgnoreComments = true;
                readerSettings.IgnoreProcessingInstructions = false;
                readerSettings.IgnoreWhitespace = true;
                readerSettings.ValidationType = ValidationType.Schema;
                readerSettings.ValidationFlags = XmlSchemaValidationFlags.ProcessInlineSchema |
                                                 // XmlSchemaValidationFlags.ProcessSchemaLocation | // TODO: Command line option to force loading the XSD from the web?
                                                 XmlSchemaValidationFlags.ProcessIdentityConstraints |
                                                 XmlSchemaValidationFlags.ReportValidationWarnings;
                readerSettings.ValidationEventHandler += OnValidationEvent;
                readerSettings.ProhibitDtd = false;
                readerSettings.Schemas.Add(schema);

                // Create the reader and read the file
                XmlReader reader = XmlReader.Create(streamReader, readerSettings);
                return LoadFromXml(reader);
            }
        }

        /// <summary>
        /// Saves the data to an XML file
        /// </summary>
        /// <param name="file">The file to write to</param>
        public void SaveToFile(FileInfo file)
        {
            if (file == null) throw new ArgumentNullException("file");

            using (FileStream stream = file.Open(FileMode.Create, FileAccess.Write, FileShare.Read))
            using (BufferedStream bufferedStream = new BufferedStream(stream))
            using (StreamWriter streamWriter = new StreamWriter(bufferedStream, Encoding.UTF8))
            {
                // Prepare settings
                XmlWriterSettings settings = new XmlWriterSettings();
                settings.OmitXmlDeclaration = false;
                settings.Indent = true;
                settings.Encoding = Encoding.UTF8;
                settings.ConformanceLevel = ConformanceLevel.Document;

                // Write the data
                using (XmlWriter writer = XmlWriter.Create(streamWriter, settings))
                {
                    WriteToXml(writer);
                }
            }
        }

        /// <summary>
        /// Loads a new instance from an XML reader
        /// </summary>
        /// <param name="reader">The reader to use</param>
        /// <returns>The loaded instance</returns>
        private bool LoadFromXml(XmlReader reader)
        {
            IdManager idManager = new IdManager();

            try
            {
                // Skip file start
                if (reader.NodeType == XmlNodeType.None) reader.Read();
                if (reader.NodeType == XmlNodeType.XmlDeclaration) reader.Read();

                // TODO: Read namespace, file version etc. and act accordingly.

                // Prepare readers
                FilmXmlIo filmXmlIo = new FilmXmlIo(idManager);
                DeveloperXmlIo developerXmlIo = new DeveloperXmlIo(idManager);
                RecipeXmlIo recipeXmlIo = new RecipeXmlIo(idManager);
                LensXmlIo lensXmlIo = new LensXmlIo(idManager);
                CameraXmlIo cameraXmlIo = new CameraXmlIo(idManager);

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
        private void WriteToXml(XmlWriter writer)
        {
            IdManager idManager = new IdManager();

            writer.WriteStartDocument();
            writer.WriteDocType(XmlTag, Resources.XmlDoctypeNs, Resources.XmlDoctypeUrl, null);

            writer.WriteStartElement(XmlTag, "urn:FilmTagger:xsd:1.0");
            writer.WriteAttributeString("xmlns", "xsi", null, "http://www.w3.org/2001/XMLSchema-instance");
            writer.WriteAttributeString("xsi", "schemaLocation", null, Resources.XmlSchemaNs + " " + Resources.XmlSchemaUrl);
            writer.WriteAttributeString("version", "1.0");
            writer.WriteAttributeString("lastSaveDate", DateTime.UtcNow.ToString("s"));

            // write films
            Film[] films = Film.Manager.GetElements();
            FilmXmlIo filmXmlIo = new FilmXmlIo(idManager);
            for (int i = 0; i < films.Length; ++i )
            {
                idManager.GetOrCreateId(films[i]);
                filmXmlIo.WriteToXml(writer, films[i]);
            }

            // write developers
            Developer[] developers = Developer.Manager.GetElements();
            DeveloperXmlIo developerXmlIo = new DeveloperXmlIo(idManager);
            for (int i = 0; i < developers.Length; ++i)
            {
                idManager.GetOrCreateId(developers[i]);
                developerXmlIo.WriteToXml(writer, developers[i]);
            }

            // write recipes
            DevelopmentRecipe[] recipes = DevelopmentRecipe.Manager.GetElements();
            RecipeXmlIo recipeXmlIo = new RecipeXmlIo(idManager);
            for (int i = 0; i < recipes.Length; ++i)
            {
                idManager.GetOrCreateId(recipes[i]);
                recipeXmlIo.WriteToXml(writer, recipes[i]);
            }

            // write lenses
            Lens[] lenses = Lens.Manager.GetElements();
            LensXmlIo lensXmlIo = new LensXmlIo(idManager);
            for (int i = 0; i < lenses.Length; ++i)
            {
                idManager.GetOrCreateId(lenses[i]);
                lensXmlIo.WriteToXml(writer, lenses[i]);
            }

            // write cameras
            Camera[] cameras = Camera.Manager.GetElements();
            CameraXmlIo cameraXmlIo = new CameraXmlIo(idManager);
            for (int i = 0; i < cameras.Length; ++i)
            {
                idManager.GetOrCreateId(cameras[i]);
                cameraXmlIo.WriteToXml(writer, cameras[i]);
            }

            writer.WriteEndElement();
        }
    }
}