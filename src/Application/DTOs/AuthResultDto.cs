namespace Application.DTOs
{
    public class AuthResultDto
    {
        public bool IsSuccess { get; set; }
        public string Mobile { get; set; }
        public bool RequiresProfileCompletion { get; set; }
        public string AppToken { get; set; } // Our internal JWT
        public string Message { get; set; }
    }
}
