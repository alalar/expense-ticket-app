import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Expense, ReceiptScanResult } from '../models/expense.model';

@Injectable({ providedIn: 'root' })
export class ExpenseService {
  private http = inject(HttpClient);
    private apiUrl = 'http://localhost:5028/api/expenses';

  getAll(): Observable<Expense[]> {
    return this.http.get<Expense[]>(this.apiUrl);
  }

  scanReceipt(file: File): Observable<ReceiptScanResult> {
    const formData = new FormData();
    // El nombre 'file' debe coincidir con ScanReceipt(IFormFile file)
    formData.append('file', file);
    return this.http.post<ReceiptScanResult>(`${this.apiUrl}/scan`, formData);
  }

  create(expense: Expense): Observable<Expense> {
    return this.http.post<Expense>(this.apiUrl, expense);
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${id}`);
  }
}
