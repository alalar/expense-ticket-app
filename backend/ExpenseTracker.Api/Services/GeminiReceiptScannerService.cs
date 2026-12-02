using System.Text;
using System.Text.Json;
using ExpenseTracker.Api.Models;

namespace ExpenseTracker.Api.Services;

public class GeminiReceiptScannerService(HttpClient httpClient, IConfiguration configuration) : IReceiptScannerService
{
    private readonly string _apiKey = configuration["Gemini:ApiKey"] 
        ?? throw new InvalidOperationException("Gemini API Key is not configured.");

    public async Task<ReceiptScanResult> ScanReceiptAsync(IFormFile file, string lang = "es")
    {
        // 1. Convertir la imagen a Base64 (usando 'file' en lugar de 'imageFile')
        using var memoryStream = new MemoryStream();
        await file.CopyToAsync(memoryStream);
        var base64Image = Convert.ToBase64String(memoryStream.ToArray());
        var mimeType = string.IsNullOrWhiteSpace(file.ContentType) ? "image/jpeg" : file.ContentType;

        var languageName = lang == "en" ? "English" : "Spanish";    

        // 2. Prompt estructurado para que la IA devuelva siempre el mismo JSON
        var prompt = $$"""
                    Analyze this receipt image and extract the expense details as JSON.
                    - Merchant: name of the store or vendor.
                    - Date: date of the receipt in ISO format (YYYY-MM-DD).
                    - TotalAmount: total amount paid (number).
                    - TaxAmount: tax/VAT amount if visible, otherwise 0 (number).
                    - Currency: 3-letter ISO currency code (e.g., EUR, USD).
                    - Category: MUST be strictly one of these exact English values: Food, Parking, Flight, Hotel, Transport, Other.
                    - Notes: brief summary of the purchased items written in {{languageName}}.
                    """;

        var requestBody = new
        {
            contents = new[]
            {
                new
                {
                    parts = new object[]
                    {
                        new { text = prompt },
                        new
                        {
                            inline_data = new
                            {
                                mime_type = mimeType,
                                data = base64Image
                            }
                        }
                    }
                }
            },
            generationConfig = new
            {
                responseMimeType = "application/json"
            }
        };

        var subdomain = "generativelanguage";
        var domain = "googleapis.com";
        var baseUrl = $"https://{subdomain}.{domain}";
        var path = "/v1beta/models/gemini-3.5-flash-lite:generateContent";
        var url = $"{baseUrl}{path}?key={_apiKey}";
        var content = new StringContent(JsonSerializer.Serialize(requestBody), Encoding.UTF8, "application/json");

        var response = await httpClient.PostAsync(url, content);
        response.EnsureSuccessStatusCode();

        var responseJson = await response.Content.ReadAsStringAsync();
        using var doc = JsonDocument.Parse(responseJson);

        var extractedText = doc.RootElement
            .GetProperty("candidates")[0]
            .GetProperty("content")
            .GetProperty("parts")[0]
            .GetProperty("text")
            .GetString() ?? throw new Exception("Empty response from AI.");

        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        return JsonSerializerDeserialize(extractedText, options);
    }

    private static ReceiptScanResult JsonSerializerDeserialize(string extractedText, JsonSerializerOptions options)
    {
        return JsonSerializer.Deserialize<ReceiptScanResult>(extractedText, options)
            ?? throw new Exception("Failed to parse receipt JSON.");
    }
}
