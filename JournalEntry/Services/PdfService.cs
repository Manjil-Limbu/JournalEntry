using iText.IO.Font.Constants;
using iText.Kernel.Font;
using iText.Kernel.Pdf;
//using iText.Kernel.Pdf.StandardFonts;
using iText.Layout;
using iText.Layout.Element;
using iText.Layout.Properties;
using JournalEntry.Models;
using System.IO;

namespace JournalEntry.Services
{
    public class PdfService
    {
        public async Task<string> GenerateJournalPdfAsync(List<JournalEntryModel> entries)
        {
            try
            {
                string folder = Path.Combine(System.IO.Path.GetTempPath(), "JournalExports");
                Directory.CreateDirectory(folder);

                string timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
                string filePath = Path.Combine(folder, $"JournalEntries_{timestamp}.pdf");

                using var memoryStream = new MemoryStream();
                using var writer = new PdfWriter(memoryStream);
                using var pdf = new PdfDocument(writer);
                using var document = new Document(pdf);

                // Load fonts once
                PdfFont regularFont = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);
                PdfFont boldFont = PdfFontFactory.CreateFont(StandardFonts.HELVETICA_BOLD);

                // Title
                var titlePara = new Paragraph("My Journal Entries")
                    .SetFont(boldFont)
                    .SetFontSize(20f);
                   // .SetTextAlignment(TextAlignment.CENTER);
                document.Add(titlePara);

                document.Add(new Paragraph($"Generated on: {DateTime.Now:MMMM dd, yyyy HH:mm:ss}")
                    .SetFont(regularFont));

                foreach (var entry in entries)
                {
                    // Title: bold
                    var titleParaEntry = new Paragraph("Title: ")
                        .SetFont(boldFont)
                        .SetFontSize(14f);
                    titleParaEntry.Add(entry.Title);
                    document.Add(titleParaEntry);

                    // Regular content
                    document.Add(new Paragraph($"Date: {entry.Date:MMMM dd, yyyy}")
                        .SetFont(regularFont));
                    document.Add(new Paragraph($"Mood: {entry.PrimaryMood}")
                        .SetFont(regularFont));
                    document.Add(new Paragraph($"Category: {entry.Category ?? "None"}")
                        .SetFont(regularFont));

                    var contentLabel = new Paragraph("Content:")
                        .SetFont(boldFont);
                    document.Add(contentLabel);

                    document.Add(new Paragraph(entry.Content)
                        .SetFont(regularFont));

                    document.Add(new Paragraph("----------------------------------------")
                        .SetFont(regularFont));
                }

                document.Close();

                byte[] pdfBytes = memoryStream.ToArray();
                await File.WriteAllBytesAsync(filePath, pdfBytes);

                return filePath;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error generating PDF: {ex.Message}", ex);
            }
        }
    }
}
