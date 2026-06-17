using UglyToad.PdfPig;
using DocumentFormat.OpenXml.Packaging;

namespace ChatBot.Service;

public interface FileService
{
    Task<string> ExtractText(IFormFile file);
}

public class DefaultFileService : FileService
{
    public async Task<string> ExtractText(IFormFile file)
    {
        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();

        return extension switch
        {
            ".pdf" => ReadPdf(file),
            ".txt" => await ReadTxtAsync(file),
            ".docx" => await ReadDocxAsync(file),
            _ => throw new NotSupportedException($"Format {extension} is not supported yet.")
        };
    }

    private string ReadPdf(IFormFile file)
    {
        using var stream = file.OpenReadStream();
        using var pdf = PdfDocument.Open(stream);

        return string.Join("\n", pdf.GetPages().Select(p => p.Text));
    }

    private async Task<string> ReadTxtAsync(IFormFile file)
    {
        using var reader = new StreamReader(file.OpenReadStream());

        return await reader.ReadToEndAsync();
    }

    private async Task<string> ReadDocxAsync(IFormFile file)
    {
        using var stream = file.OpenReadStream();
        using var document = WordprocessingDocument.Open(stream, false);

        var text = document.MainDocumentPart?.Document?.Body?.InnerText;

        return await Task.FromResult(text ?? string.Empty);
    }
}
