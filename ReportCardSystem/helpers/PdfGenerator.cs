//using iTextSharp.text;
//using iTextSharp.text.pdf;
//using ReportCardSystem.Models.ViewModels;
//using System.Reflection.Metadata;
//using Document = iTextSharp.text.Document;

//namespace ReportCardSystem.helpers
//{
//    public static class PdfGenerator
//    {
//        public static byte[] GenerateReportCardPdf(ReportCardViewModel report)
//        {
//            using (var ms = new MemoryStream())
//            {
//                var doc = new Document();
//                PdfWriter.GetInstance(doc, ms);
//                doc.Open();

//                doc.Add(new Paragraph($"Report Card - {report.FirstName}"));
//                doc.Add(new Paragraph($"Roll No: {report.RollNo}, Class: {report.Class}"));
//                doc.Add(new Paragraph("--------------------------------------------------"));

//                foreach (var subject in report.SubjectMarks)
//                {
//                    doc.Add(new Paragraph($"{subject.Key}: {subject.Value}"));
//                }

//                doc.Add(new Paragraph($"Total: {report.TotalMarks}"));
//                doc.Add(new Paragraph($"Percentage: {report.Percentage}%"));
//                doc.Add(new Paragraph($"Grade: {report.Grade}"));
//                doc.Add(new Paragraph($"Result: {report.ResultStatus}"));

//                doc.Close();
//                return ms.ToArray();
//            }
//        }
//    }
//}
