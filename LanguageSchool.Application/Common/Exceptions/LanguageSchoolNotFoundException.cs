namespace LanguageSchool.Application.Common.Exceptions;

public sealed class LanguageSchoolNotFoundException : Exception
{
    public LanguageSchoolNotFoundException(string message) : base(message) { }
}
