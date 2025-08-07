namespace phiRedactorApp.Services
{
    /// <summary>
    /// Defines a service to save sanitized content to disk.
    /// </summary>
    public interface IFileService
    {
        /// <summary>
        /// Saves the given content using a sanitized file name.
        /// </summary>
        /// <param name="originalFileName">Original uploaded file name.</param>
        /// <param name="content">Sanitized file content.</param>
        /// <returns>The path where the file was saved.</returns>
        Task<string> SaveAsync(string originalFileName, string content);
    }
}
