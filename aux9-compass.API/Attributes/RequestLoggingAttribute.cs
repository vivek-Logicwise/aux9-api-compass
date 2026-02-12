namespace aux9_compass.API.Attributes
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, Inherited = false)]
    public sealed class RequestLoggingAttribute : Attribute
    {
        public string Source { get; set; } = string.Empty;
        public bool Log { get; set; } = true;
    }
}
