using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using phiRedactorApp.Services;

namespace phiRedactorApp.Pages
{
    public class IndexModel : PageModel
    {
        #region <private>
        private readonly IRedactedService _redactor;
        private readonly IFileService _fileService;
        private readonly ILogger<IndexModel> _logger;
        #endregion

        #region <ctor>
        public IndexModel(
            IRedactedService redactor,
            IFileService fileService,
            ILogger<IndexModel> logger)
        {
            _redactor   = redactor;
            _fileService = fileService;
            _logger      = logger;
        }
        #endregion

        #region <propreties>
        [BindProperty]
        public List<IFormFile>? Files { get; set; }

        public List<string>? ProcessedFiles { get; private set; }
        #endregion

        #region <methods>
        public void OnGet() { }

        public async Task<IActionResult> OnPostAsync()
        {
            // 1. Check that at least one file was provided
            if (Files == null || !Files.Any())
            {
                ViewData["ShowNoFileAlert"] = true;
                return Page();
            }

            // 2. Validate extensions: only allow .txt
            foreach (var file in Files)
            {
                var ext = Path.GetExtension(file.FileName);
                if (!string.Equals(ext, ".txt", StringComparison.OrdinalIgnoreCase))
                {
                    ModelState.AddModelError("", $"Invalid file type: {file.FileName}. Only .txt files are allowed.");
                    return Page();
                }
            }

            // 3. All files are .txt—proceed with redaction
            ProcessedFiles = new List<string>();
            foreach (var file in Files)
            {
                try
                {
                    using var reader = new StreamReader(file.OpenReadStream());
                    var content = await reader.ReadToEndAsync();

                    var redacted = _redactor.Redact(content);
                    var path = await _fileService.SaveAsync(file.FileName, redacted);

                    ProcessedFiles.Add(Path.GetFileName(path));
                    _logger.LogInformation("Processed {File}", file.FileName);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error processing {File}", file.FileName);
                    ModelState.AddModelError("", $"Failed to process {file.FileName}: {ex.Message}");
                }
            }

            return Page();
        }
        #endregion
    }
}
