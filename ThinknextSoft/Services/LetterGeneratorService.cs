using Syncfusion.DocIO;
using Syncfusion.DocIO.DLS;
using Syncfusion.DocIORenderer;
using Syncfusion.Pdf;

namespace ThinknextSoft.Services
{
    public class LetterGeneratorService
    {
        private readonly IWebHostEnvironment _env;

        public LetterGeneratorService(IWebHostEnvironment env)
        {
            _env = env;
        }

        public string GenerateDocx(
     string studentName,
     string course,
     DateTime joiningDate)
        {
            string templatePath = Path.Combine(
                _env.WebRootPath,
                "images",
                "InternshipLetter.docx");

            string folder = Path.Combine(
                _env.WebRootPath,
                "GeneratedLetters");

            if (!Directory.Exists(folder))
                Directory.CreateDirectory(folder);

            string docxPath = Path.Combine(
                folder,
                Guid.NewGuid() + ".docx");

            File.Copy(templatePath, docxPath, true);

            using FileStream fs = new FileStream(
                docxPath,
                FileMode.Open,
                FileAccess.ReadWrite);

            WordDocument document =
                new WordDocument(fs, FormatType.Docx);

            document.Replace("{{StudentName}}",
                studentName ?? "", true, true);

            document.Replace("{{Course}}",
                course ?? "", true, true);

            document.Replace("{{JoiningDate}}",
                joiningDate.ToString("dd MMMM yyyy"),
                true, true);

            document.Replace("{{Date}}",
                DateTime.Now.ToString("dd MMMM yyyy"),
                true, true);

            fs.SetLength(0);
            document.Save(fs, FormatType.Docx);
            document.Close();

            return docxPath;
        }
    }
}