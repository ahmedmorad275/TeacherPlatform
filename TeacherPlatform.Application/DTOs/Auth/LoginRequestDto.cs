namespace TeacherPlatform.Application.DTOs.Auth
{
    public class LoginRequestDto
    {
        public string PhoneNumber { get; set; } = string.Empty;
        public string Pin { get; set; } = string.Empty;
    }
}
