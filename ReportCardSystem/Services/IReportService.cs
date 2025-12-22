using ReportCardSystem.Models.ViewModels;
using System.Collections.Generic;

namespace ReportCardSystem.Services
{
    public interface IReportService
    {

        ReportCardViewModel GenerateStudentReport(int studentId);
        ClassPerformanceViewModel GenerateClassReport(string className);
        //SubjectReportViewModel GenerateSubjectReport(int subjectId); // ✅ return single subject report
    }

}
