using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UglyToad.PdfPig;
using UglyToad.PdfPig.Content;

public class PdfExtractor
{
    public static string ExtractTextFromPdf(string path)
    {
        using (PdfDocument pdfDocument = PdfDocument.Open(path))
        {
            StringBuilder text = new StringBuilder();
            foreach (Page page in pdfDocument.GetPages())
            {
                text.Append(page.Text);
            }
            return text.ToString();
        }
    }

    
}