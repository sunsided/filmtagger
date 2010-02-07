using System;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Windows.Forms;
using System.Xml;
using FilmTagger.gui.winforms;
using FilmTagger.io;

namespace FilmTagger
{
    static class Program
    {
        private static void CreateTestElements()
        {
            Film.Manager.Add(new Film("Kodak Portra 400VC", 400, FilmType.Negative, FilmColorType.Color));
            Film.Manager.Add(new Film("Kodak T-Max 400", 400, FilmType.Negative, FilmColorType.BlackWhite));
            Film.Manager.Add(new Film("Kodak Tri-X 320", 320, FilmType.Negative, FilmColorType.BlackWhite));
            Film.Manager.Add(new Film("Ilford FP4+", 400, FilmType.Negative, FilmColorType.BlackWhite));

            Developer.Manager.Add(new Developer("Agfa Rodinal"));
            Developer.Manager.Add(new Developer("Kodak HC110"));
            Developer.Manager.Add(new Developer("Spürsinn HCD"));

            Lens.Manager.Add(new Lens("Carl Zeiss Jena Sonnar", 180, 2.8F));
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

            DevelopmentRecipeForm form = new DevelopmentRecipeForm();
            Application.Run(form);

            DevelopmentRecipe instance = form.Recipe;

            /*
            io.FilmXmlIo io = new FilmXmlIo();

            StringBuilder xml = new StringBuilder();
            XmlWriter writer = XmlWriter.Create(xml);
            io.WriteToXml(writer, instance);
            writer.Flush();

            TextReader textReader = new StringReader(xml.ToString());
            XmlReader reader = XmlReader.Create(textReader);
            Film film2 = io.LoadFromXml(reader);
            */
            Debugger.Break();
        }
    }
}
