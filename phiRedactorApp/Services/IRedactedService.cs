namespace phiRedactorApp.Services
{
    public interface IRedactedService
    {

        /// <summary>
        /// Scans the input and replaces PHI patterns with "[REDACTED]".
        /// </summary>
        /// <param name="input">Original text to redact.</param>
        /// <returns>Sanitized text.</returns>
        string Redact(string input);
    }
}
