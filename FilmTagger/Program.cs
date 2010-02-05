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
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            FilmForm form = new FilmForm();
            Application.Run(form);

            Film film = form.Film;

            io.FilmXmlIo io = new FilmXmlIo();

            StringBuilder xml = new StringBuilder();
            XmlWriter writer = XmlWriter.Create(xml);
            io.WriteToXml(writer, film);
            writer.Flush();

            TextReader textReader = new StringReader(xml.ToString());
            XmlReader reader = XmlReader.Create(textReader);
            Film film2 = io.LoadFromXml(reader);

            Debugger.Break();
        }
    }
}
