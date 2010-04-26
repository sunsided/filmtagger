using System.IO;

namespace FilmTagger.io
{
    /// <summary>
    /// Interface for file I/O classes
    /// </summary>
    public interface IFileIo
    {
        /// <summary>
        /// Loads an XML file
        /// </summary>
        /// <remarks>
        /// This method does not clear the managers. The application (GUI, whatever) needs to take care of that.
        /// </remarks>
        /// <param name="file">The file to load</param>
        /// <returns></returns>
        bool LoadFromFile(FileInfo file);

        /// <summary>
        /// Saves the data to an XML file
        /// </summary>
        /// <param name="file">The file to write to</param>
        void SaveToFile(FileInfo file);
    }
}