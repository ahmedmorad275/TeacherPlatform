namespace TeacherPlatform.Domain.Exceptions
{
    public class NotFoundAppException : Exception
    {
        public NotFoundAppException(string message) : base(message) { }
    }
}