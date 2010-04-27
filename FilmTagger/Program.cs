using System;
using System.Diagnostics;
using System.Windows.Forms;
using FilmTagger.elements;
using FilmTagger.elements.enums;
using FilmTagger.gui.winforms;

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

            /*
            IFileIo fileIo = new XmlIo();
            fileIo.SaveToFile(new FileInfo(@"c:\dev\foo.xml"));

            Film.Manager.Clear();
            DevelopmentRecipe.Manager.Clear();
            Developer.Manager.Clear();
            Lens.Manager.Clear();
            Camera.Manager.Clear();

            fileIo.LoadFromFile(new FileInfo(@"c:\dev\foo.xml"));
            */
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

            MainForm form = new MainForm();
            Application.Run(form);
        }
    }
}
