import { Component, ChangeDetectionStrategy } from '@angular/core';
import { FormBuilder, Validators, ReactiveFormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { ExpenseApiService } from './expense-api.service';
import { SubmitExpenseRequest } from './api.types';

@Component({
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
  <div class="card">
    <h3>Submit Expense</h3>

    <form [formGroup]="form" class="row" (ngSubmit)="submit()">
      <div>
        <label>Title</label>
        <input formControlName="title" placeholder="e.g., Taxi" />
      </div>
      <div>
        <label>Amount</label>
        <input type="number" formControlName="amount" />
      </div>
      <div>
        <label>Currency</label>
        <input formControlName="currency" />
      </div>
      <div>
        <label>Submitted By</label>
        <input formControlName="submittedBy" />
      </div>
      <div style="flex:0.6">
        <button type="submit">Submit</button>
      </div>
    </form>

    <p *ngIf="message">{{message}}</p>
  </div>
  `
})
export class SubmitExpenseComponent {
  message = '';
  private readonly key = crypto.randomUUID();
  form = this.fb.group({
    title: ['', [Validators.required, Validators.minLength(2)]],
    amount: [0, [Validators.required, Validators.min(0.01)]],
    currency: ['AED', [Validators.required]],
    submittedBy: ['employee1', [Validators.required]]
  });

  constructor(private readonly fb: FormBuilder, private readonly api: ExpenseApiService) {}

  submit(): void {
    if (this.form.invalid) {
      this.message = 'Please fill valid values.';
      return;
    }

    this.message = 'Submitting...';

    let dto : SubmitExpenseRequest = this.form.getRawValue();  
    this.api.submit(dto, this.key).subscribe({
      next: (x) => {
        this.message = `Created expense #${x.id} (${x.title})`;
      },
      error: (e) => {
        this.message = `Error: ${e?.error ?? e?.message ?? 'unknown'}`;
      }
    });
  }
}
