namespace Ganss.Xss
{
    public interface IHtmlSanitizer
    {
        string Sanitize(string input);
    }

    public sealed class HtmlSanitizer : IHtmlSanitizer
    {
        public string Sanitize(string input)
        {
            if (string.IsNullOrEmpty(input))
            {
                return string.Empty;
            }

            return input.Replace("<", string.Empty).Replace(">", string.Empty);
        }
    }
}
