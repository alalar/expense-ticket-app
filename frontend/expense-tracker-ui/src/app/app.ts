import { Component, OnInit, inject, signal, computed } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { TranslocoDirective, TranslocoService } from '@jsverse/transloco';
import { ExpenseService } from './services/expense.service';
import { Expense } from './models/expense.model';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, TranslocoDirective],
  templateUrl: './app.html',
  styleUrl: './app.scss' // o './app.css' según tu archivo
})
export class App implements OnInit {
  private fb = inject(FormBuilder);
  private expenseService = inject(ExpenseService);
  private transloco = inject(TranslocoService);

  activeLang = signal<'es' | 'en'>((localStorage.getItem('lang') as 'es' | 'en') || 'es');
  expenses = signal<Expense[]>([]);
  isScanning = signal(false);
  isSaving = signal(false);
  errorKey = signal<string | null>(null);
  previewUrl = signal<string | null>(null);

  categories = ['Food', 'Parking', 'Flight', 'Hotel', 'Transport', 'Other'];

  totalSum = computed(() =>
    this.expenses().reduce((sum, item) => sum + item.totalAmount, 0)
  );

  expenseForm = this.fb.nonNullable.group({
    merchant: ['', Validators.required],
    date: [new Date().toISOString().slice(0, 10), Validators.required],
    totalAmount: [0, [Validators.required, Validators.min(0.01)]],
    taxAmount: [0, [Validators.min(0)]],
    currency: ['EUR', Validators.required],
    category: ['Other', Validators.required],
    notes: ['']
  });

  ngOnInit(): void {
    this.transloco.setActiveLang(this.activeLang());
    this.loadExpenses();
  }

  switchLang(lang: 'es' | 'en'): void {
    this.activeLang.set(lang);
    this.transloco.setActiveLang(lang);
    localStorage.setItem('lang', lang);
  }

  loadExpenses(): void {
    this.expenseService.getAll().subscribe({
      next: (data) => this.expenses.set(data),
      error: () => this.errorKey.set('errors.load')
    });
  }

  onFileSelected(event: Event): void {
    const input = event.target as HTMLInputElement;
    const file = input.files?.[0];
    if (!file) return;

    this.errorKey.set(null);
    this.previewUrl.set(URL.createObjectURL(file));
    this.isScanning.set(true);

    this.expenseService.scanReceipt(file).subscribe({
      next: (result) => {
        this.expenseForm.patchValue({
          merchant: result.merchant || '',
          date: result.date ? result.date.slice(0, 10) : new Date().toISOString().slice(0, 10),
          totalAmount: result.totalAmount || 0,
          taxAmount: result.taxAmount || 0,
          currency: result.currency || 'EUR',
          category: result.category || 'Other',
          notes: result.notes || ''
        });
        this.isScanning.set(false);
      },
      error: () => {
        this.errorKey.set('errors.scan');
        this.isScanning.set(false);
      }
    });
  }

  saveExpense(): void {
    if (this.expenseForm.invalid) return;

    this.isSaving.set(true);
    const formValue = this.expenseForm.getRawValue();
    const newExpense: Expense = {
      ...formValue,
      date: new Date(formValue.date).toISOString()
    };

    this.expenseService.create(newExpense).subscribe({
      next: (saved) => {
        this.expenses.update((list) => [saved, ...list]);
        this.expenseForm.reset({
          merchant: '',
          date: new Date().toISOString().slice(0, 10),
          totalAmount: 0,
          taxAmount: 0,
          currency: 'EUR',
          category: 'Other',
          notes: ''
        });
        this.previewUrl.set(null);
        this.isSaving.set(false);
      },
      error: () => {
        this.errorKey.set('errors.save');
        this.isSaving.set(false);
      }
    });
  }

  deleteExpense(id?: number): void {
    if (!id) return;
    this.expenseService.delete(id).subscribe({
      next: () => this.expenses.update((list) => list.filter((e) => e.id !== id)),
      error: () => this.errorKey.set('errors.delete')
    });
  }
}
