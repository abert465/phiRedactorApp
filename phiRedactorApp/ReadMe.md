# PHI Redactor

A .NET 8 Razor Pages application that ingests one or more `.txt` lab-order files, redacts Protected Health Information (PHI) per configurable patterns, and saves sanitized copies with timestamped filenames.

---

## 📋 Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)  
- (Optional) Visual Studio 2022+ or VS Code

---

## 🔧 Get Started

1. Clone the repository 
   PowerShell
   git clone https://github.com/your-org/phi-redactor.git
   cd phi-redactor

2. Restore dependencies & build

PowerShell
dotnet restore
dotnet build

3. Run the application

PowerShell
dotnet run
By default the app will listen on:
https://localhost:5001
http://localhost:5000
Open the UI in your browser
Navigate to https://localhost:5001 (or the HTTPS port shown in the console).

-------------------------------------------------------------------------------------------------------------

## Usage
Click Choose Files and select one or more .txt files.

Click Process.

After processing, a “Processed Files” list appears with links to download each {original}_sanitized_{timestamp}.txt file.

Only .txt uploads are accepted. The client UI and server both enforce this restriction.

-------------------------------------------------------------------------------------------------------------

## Approach to PHI Identification and Redaction

I used a **regex-based engine** (`RedactionService`) to scan each uploaded `.txt` file for common PHI elements and replace them with `[REDACTED]`. Specifically:

- **Pattern Dictionary**  
  A `Dictionary<string, Regex>` maps labels to compiled patterns, e.g.  
  - `\b(?:SSN|Social Security Number)\b\s*:\s*\d{3}-\d{2}-\d{4}`  
  - `\b(?:MRN|Medical Record Number)\b\s*:\s*(?:MRN-)?\d+`  
  - Email, phone, DOB, and address patterns  
- **Iterative Replacement**  
  The app reads the entire file into a string, then for each pattern run `regex.Replace(input, "[REDACTED]")`.  
- **Performance**  
  Since files are text and limited in size, this in-memory approach is fast and avoids external dependencies.  
- **Extensibility**  
  New PHI types can be added by inserting or updating entries in the pattern dictionary.

---------------------------------------------------------------------------------------------------------------

## Assumptions & Design Decisions

- **.txt-Only Uploads**  
  I assume input files are UTF-8 text with a `.txt` extension; client and server both enforce this.  
- **Regex**  
  We opted for regex to satisfy the 4-hour timebox and avoid extra libraries.  
- **Unique Filenames**  
  To prevent collisions, sanitized files get a UTC timestamp suffix (`_sanitized_yyyyMMddHHmmssfff.txt`). This is stateless and audit-friendly.  
- **Local File Storage**  
  Files are written to a configurable `Outputs/` folder on the server. In a production setting, you might swap this for blob storage or another durable store.  
- **Security & Compliance**  
  Although this demo runs locally without auth, PHI patterns and folder structure are designed so you could layer on HTTPS, Azure Key Vault, and RBAC (Role Based Access Control) with minimal changes.  
- **Technology Choices**  
  - **.NET 8 & Razor Pages** for a single-project solution with built-in DI and static-file hosting this was chosen due to time constraint. 
  - .NET 8 was chosen because .NET 6 is no longer supported by Microsoft and will not get security updates. 
- **Future Enhancements**  
  - Add unit/integration tests for each regex  
  - Support PDF or DOCX via a parsing library  
  - Introduce pagination or batch UI for large file sets  
  - Secure the UI/API with Azure AD or JWT authentication  