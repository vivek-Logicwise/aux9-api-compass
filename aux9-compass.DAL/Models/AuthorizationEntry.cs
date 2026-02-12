namespace aux9_compass.DAL.Models
{
    public sealed class AuthorizationEntry
    {
        public int Id { get; set; }
        public string Email { get; set; } = string.Empty;
        public string App { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
        public DateTime CreatedUtc { get; set; } = DateTime.UtcNow;
    }
}
