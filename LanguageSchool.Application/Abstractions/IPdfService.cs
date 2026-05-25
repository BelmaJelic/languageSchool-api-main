namespace LanguageSchool.Application.Abstractions;

public interface IPdfService
{
    byte[] GenerateEnrollmentCertificate(EnrollmentCertificateData data);
    byte[] GenerateCourseListReport(CourseListReportData data);
}

public record EnrollmentCertificateData(
    string StudentName,
    string StudentEmail,
    string CourseName,
    DateTime CourseDate,
    DateTime EnrollmentDate,
    bool IsPaid,
    string? ProfessorName,
    int? DurationInHours,
    string CertificateNumber);

public record CourseListReportData(
    string ReportTitle,
    DateTime GeneratedAt,
    string? FilterCategory,
    IList<CourseReportItem> Courses);

public record CourseReportItem(
    int Id,
    string Name,
    string CategoryName,
    string? CourseType,
    DateTime CourseDate,
    string? ProfessorName,
    int? DurationInHours,
    int? NumberOfClasses,
    int EnrolledCount);
