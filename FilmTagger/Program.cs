using System;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Windows.Forms;
using System.Xml;
using System.Xml.Schema;
using FilmTagger.elements;
using FilmTagger.elements.enums;
using FilmTagger.io.xml;

// TODO: Wizard for adding cameras and lenses, ...

namespace FilmTagger
{
    static class Program
    {
        private static void CreateTestElements()
        {
            Film fportra = new Film("Kodak Portra 400VC", 400, FilmType.Negative, FilmColorType.Color);
            Film ftmy = new Film("Kodak T-Max 400", 400, FilmType.Negative, FilmColorType.BlackWhite);
            Film ftx320 = new Film("Kodak Tri-X 320", 320, FilmType.Negative, FilmColorType.BlackWhite);
            Film ffp4 = new Film("Ilford FP4+", 400, FilmType.Negative, FilmColorType.BlackWhite);
            Film.Manager.Add(fportra);
            Film.Manager.Add(ftmy);
            Film.Manager.Add(ftx320);
            Film.Manager.Add(ffp4);

            Developer drodinal = new Developer("Agfa Rodinal");
            Developer dhc110 = new Developer("Kodak HC110");
            Developer dhcd = new Developer("Spürsinn HCD");
            Developer.Manager.Add(drodinal);
            Developer.Manager.Add(dhc110);
            Developer.Manager.Add(dhcd);

            DevelopmentRecipe rtmyinhc110 = new DevelopmentRecipe(ftmy, dhc110);
            rtmyinhc110.SetTemperature(168, TemperatureUnit.Fahrenheit);
            rtmyinhc110.SetDilution(50);
            rtmyinhc110.IsStandDevelopment = true;
            rtmyinhc110.DevelopmentTime = new TimeSpan(0, 0, 30, 0);
            rtmyinhc110.TargetSensitivityASA = 400;
            rtmyinhc110.IsStandDevelopment = true;
            rtmyinhc110.AddTag("awesome");
            rtmyinhc110.AddTag("foo");
            DevelopmentRecipe.Manager.Add(rtmyinhc110);

            Lens lsonnar = new Lens("Carl Zeiss Jena Sonnar", 180, 2.8F);
            Lens.Manager.Add(lsonnar);

            Camera cpsix = new Camera("Pentacon Six");
            Camera.Manager.Add(cpsix);

            StringBuilder xml = new StringBuilder();
            XmlWriterSettings settings = new XmlWriterSettings();
            settings.OmitXmlDeclaration = false;
            settings.Indent = true;
            settings.Encoding = Encoding.UTF8;
            settings.ConformanceLevel = ConformanceLevel.Document;
            XmlWriter writer = XmlWriter.Create(xml, settings);

            XmlIo io = new XmlIo();
            io.WriteToXml(writer);
            writer.Flush();

            XmlReaderSettings readerSettings = new XmlReaderSettings();
            readerSettings.ConformanceLevel = ConformanceLevel.Document;
            readerSettings.IgnoreComments = true;
            readerSettings.IgnoreProcessingInstructions = false;
            readerSettings.IgnoreWhitespace = true;
            readerSettings.ValidationType = ValidationType.Schema;
            readerSettings.ValidationFlags = XmlSchemaValidationFlags.ProcessInlineSchema |
                                             XmlSchemaValidationFlags.ProcessSchemaLocation |
                                             XmlSchemaValidationFlags.ProcessIdentityConstraints |
                                             XmlSchemaValidationFlags.ReportValidationWarnings;
            readerSettings.ValidationEventHandler += ReaderSettingsValidationEventHandler;
            readerSettings.ProhibitDtd = false;
            readerSettings.Schemas.Add(XmlIo.GetXmlSchema());

            string xmlString = xml.ToString();
            TextReader textReader = new StringReader(xmlString);
            XmlReader reader = XmlReader.Create(textReader, readerSettings);

            Film.Manager.Clear();
            Developer.Manager.Clear();
            DevelopmentRecipe.Manager.Clear();
            Lens.Manager.Clear();
            Camera.Manager.Clear();

            io.LoadFromXml(reader);

            Debugger.Break();
        }

        /// <summary>
        /// Handles the ValidationEventHandler event of the readerSettings control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="System.Xml.Schema.ValidationEventArgs"/> instance containing the event data.</param>
        static void ReaderSettingsValidationEventHandler(object sender, ValidationEventArgs e)
        {
            if(XmlSeverityType.Warning == e.Severity)
            {
                Trace.WriteLine("XML validation warning: " + e.Message);
            }
            else
            {
                Trace.WriteLine("XML validation error: " + e.Message);
            }
        }

        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            CreateTestElements();

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            /*
            DevelopmentRecipe recipe = new DevelopmentRecipe(Film.Manager.GetElementByIndex(3), Developer.Manager.GetElementByIndex(2));
            recipe.SetTemperature(168, TemperatureUnit.Fahrenheit);
            recipe.SetDilution(50);
            recipe.IsStandDevelopment = true;
            recipe.DevelopmentTime = new TimeSpan(0, 0, 30, 0);
            recipe.TargetSensitivityASA = 400;
            recipe.IsStandDevelopment = true;
            recipe.AddTag("awesome");
            recipe.AddTag("foo");

            DevelopmentRecipeForm form = new DevelopmentRecipeForm(recipe);
            Application.Run(form);

            DevelopmentRecipe instance = form.Recipe;

            RecipeXmlIo io = new RecipeXmlIo();

            StringBuilder xml = new StringBuilder();
            XmlWriter writer = XmlWriter.Create(xml);
            io.WriteToXml(writer, instance);
            writer.Flush();

            TextReader textReader = new StringReader(xml.ToString());
            XmlReader reader = XmlReader.Create(textReader);
            DevelopmentRecipe instance2 = io.LoadFromXml(reader);
             * 
             * Debugger.Break();
             * */
        }
    }
}
