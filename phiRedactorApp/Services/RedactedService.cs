using System.Text.RegularExpressions;

namespace phiRedactorApp.Services
{
    public class RedactedService : IRedactedService
    {

        #region<Dictionary of PHI Patter names and the corresponding regex>
        private readonly Dictionary<string, Regex> _patterns = new()
    {
        { "PatientName", new(@"\bPatient Name:\s*[A-Za-z ]+\b", RegexOptions.IgnoreCase) },
        { "DOB",         new(@"\bDate of Birth:\s*\d{1,2}/\d{1,2}/\d{2,4}\b") },
        { "SSN",         new(@"\b(?:SSN|Social Security Number)[:\s]*\d{3}-\d{2}-\d{4}\b", RegexOptions.IgnoreCase)  },
        { "Address",     new(@"\bAddress:\s*[\d\w\.,\s]+\b", RegexOptions.IgnoreCase) },
        { "Phone",       new(@"\b\(?\d{3}\)?[-.\s]?\d{3}[-.\s]?\d{4}\b") },
        { "Email",       new(@"\b[\w\.-]+@[\w\.-]+\.\w{2,4}\b", RegexOptions.IgnoreCase) },
        { "MRN",         new( @"\b(?:Medical Record Number|MRN)\b\s*:\s*(?:MRN-)?\d+\b", RegexOptions.IgnoreCase) }
        // Add more patterns as needed
    };
        #endregion
        #region<methods>
        public string Redact(string input)
        {
            var output = input;
            // Apply each PHI regex and replace matches with [REDACTED]
            foreach (var regex in _patterns.Values)
            {
                output = regex.Replace(output, "[REDACTED]");
            }
            return output;
        }
        #endregion
    }
}
