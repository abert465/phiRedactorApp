namespace phiRedactorApp.Models
{
    /// <summary>
    /// Options for redaction, bound from appsettings.json
    /// </summary>
    public class RedactedOptions
    {
        /// <summary>
        /// Director where sanitized files will be saved.
        /// </summary>
        public string OutputFolder { get; set; } = "Outputs";
    }
}
