namespace GymApi.DTOs
{
    public class UpdateUserDto
    {
        public string Email { get; set; } = null!;
        public string? PhoneNumber { get; set; }
        public bool IsActive { get; set; }
    }
}