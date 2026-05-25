using GENAI.Chunks;
using UglyToad.PdfPig;

namespace GENAI.Document
{
    public class documentPdf
    {

        public static Data loadDocument(string filename)
        {
            var pdfloader = PdfDocument.Open("./Uploads/" + filename);
            string content = "";
            foreach (var page in pdfloader.GetPages())
            {
                content += page.Text;
            }
            return new Data()
            {
                Content = content,
                Source = filename,
                Metadata = pdfloader.Information.ToString()
            };

        }

        public static void DownloadPDF(IFormFile file)
        {
            string path = Path.Combine(Directory.GetCurrentDirectory(), "Uploads", file.FileName);
            var fs = new FileStream(path, FileMode.Create);
            file.CopyTo(fs);
            fs.Close();
        }
    }
}
