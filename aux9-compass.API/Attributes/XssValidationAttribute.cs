namespace aux9_compass.API.Attributes
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, Inherited = false)]
    public sealed class XssValidationAttribute : Attribute
    {
        public bool Skip { get; set; } = false;
    }

    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, Inherited = false)]
    public sealed class AllowHTMLAttribute : Attribute
    {
        public bool Allow { get; set; } = false;
    }
}
