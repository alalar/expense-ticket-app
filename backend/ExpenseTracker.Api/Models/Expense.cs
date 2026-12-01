namespace ExpenseTracker.Api.Models;

public class Expense
{
    public int Id { get; set; }
    public string Merchant { get; set; } = string.Empty;
    public DateTime Date { get; set; } = DateTime.UtcNow;
    public decimal TotalAmount { get; set; }
    public decimal TaxAmount { get; set; }
    public string Currency { get; set; } = "EUR";
    public string Category { get; set; } = "Other"; // Food, Parking, Flight, Hotel, Transport, Other
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

// Record inmutable de C# moderno para el resultado del escaneo con IA
public record ReceiptScanResult(
    string Merchant,
    DateTime Date,
    decimal TotalAmount,
    decimal TaxAmount,
    string Currency,
    string Category,
    string Notes
);
