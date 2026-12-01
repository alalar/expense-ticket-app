export interface ReceiptScanResult {
  merchant: string;
  date: string;
  totalAmount: number;
  taxAmount: number;
  currency: string;
  category: string;
  notes: string;
}

export interface Expense {
  id?: number;
  merchant: string;
  date: string;
  totalAmount: number;
  taxAmount: number;
  currency: string;
  category: string;
  notes?: string | null;
  createdAt?: string;
}
