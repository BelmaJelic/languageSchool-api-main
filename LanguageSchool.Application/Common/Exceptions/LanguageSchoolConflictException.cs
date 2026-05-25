namespace LanguageSchool.Application.Common.Exceptions;

public sealed class LanguageSchoolConflictException : Exception
{
    public LanguageSchoolConflictException(string message) : base(message) { }
}
