using Microsoft.Extensions.Options;
using phiRedactorApp.Models;

namespace phiRedactorApp.Services
{
    /// <summary>
    /// Implements file saving logic for sanitized files.
    /// </summary>
    public class FileService : IFileService
    {
        #region <private>
        private readonly string _outputFolder;
        //private readonly IFileService _fileService;
        #endregion

        #region<ctor>
        public FileService(IOptions<RedactedOptions> options)
        {
            //reads the output path from appsettings
            _outputFolder = options.Value.OutputFolder;
            //_fileService = fileService;
        }
        #endregion

        #region<methods>
        public async Task<string> SaveAsync(string originalFileName, string content)
        {
            // Base name + extension
            var nameWithoutExt = Path.GetFileNameWithoutExtension(originalFileName);
            var ext = Path.GetExtension(originalFileName);

            // Timestamp (UTC) in yyyyMMddHHmmssfff format for uniqueness
            var timestamp = DateTime.UtcNow.ToString("yyyyMMddHHmmssfff");

            // Build new file name: original_sanitized.txt
            var sanitizedName = $"{nameWithoutExt}_sanitized_{timestamp}{ext}";

            var filePath = Path.Combine(_outputFolder, sanitizedName);

            // Write the sanitized text asynchronously
            await File.WriteAllTextAsync(filePath, content);

            return filePath;
        }
        #endregion
    }
}
