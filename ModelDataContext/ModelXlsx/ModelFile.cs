using System.Drawing;

namespace ModelDataContext.ModelXlsx
{
    public class ModelFile
    {
        /// <summary>
        /// Иконка файла
        /// </summary>
        public Icon? Icon { get; set; }

        /// <summary>
        /// Имя файла
        /// </summary>
        public string? NameFile { get; set; }

        /// <summary>
        /// Полный путь к файлу
        /// </summary>
        public string? FullPath { get; set; }

        /// <summary>
        /// Mime файла
        /// </summary>
        public string? MimeFile { get; set; }

        /// <summary>
        /// Файл
        /// </summary>
        public byte[]? File { get; set; }
    }
}