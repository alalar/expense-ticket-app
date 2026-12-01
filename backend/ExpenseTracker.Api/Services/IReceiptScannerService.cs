using ExpenseTracker.Api.Models;

namespace ExpenseTracker.Api.Services;

public interface IReceiptScannerService
{
    Task<ReceiptScanResult> ScanReceiptAsync(IFormFile file, string lang = "es");
}
