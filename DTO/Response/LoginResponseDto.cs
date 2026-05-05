namespace Semester2class3.DTO.Response
{
    public class LoginResponseDto
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;

        public string Token {  get; set; }
    }
}
