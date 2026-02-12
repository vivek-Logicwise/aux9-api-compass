namespace aux9_compass.Domain.Objects.Model.CompassCenter
{
    public sealed class CompassItemDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public bool IsActive { get; set; }
    }
}
