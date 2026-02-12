namespace aux9_compass.Domain.Objects.Model.Auth
{
    public sealed class FirebaseUserSave
    {
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string? DisplayName { get; set; }
    }
}
