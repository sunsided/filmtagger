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

            LensForm form = new LensForm();
            Application.Run(form);

            Lens lens = form.Lens;

            io.LensXmlIo io = new LensXmlIo();

            StringBuilder xml = new StringBuilder();
            XmlWriter writer = XmlWriter.Create(xml);
            io.WriteToXml(writer, lens);
            writer.Flush();

            TextReader textReader = new StringReader(xml.ToString());
            XmlReader reader = XmlReader.Create(textReader);
            Lens lens2 = io.LoadFromXml(reader);

            Debugger.Break();
        }
    }
}
