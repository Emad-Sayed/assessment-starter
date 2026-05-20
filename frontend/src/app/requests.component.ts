import { Component } from '@angular/core';
import { ExpenseApiService } from './expense-api.service';
import { Expense } from './api.types';
import { CommonModule } from '@angular/common';
import { BehaviorSubject } from 'rxjs';

@Component({
  standalone: true,
  imports: [CommonModule],
  template: `
  <button (click)="SetFilter(-1)">Get All</button>
  <button (click)="SetFilter(0)">Get Pending</button>
  <button (click)="SetFilter(1)">Get Approved</button>
  <button (click)="SetFilter(2)">Get Rejected</button>
    <div *ngFor ="let expense of expenses" class="card">
      <h3> Title : {{ expense.title }}</h3>
      <p> Amount : {{ expense.amount }}</p>
      <p> Currency : {{ expense.currency }}</p>
      <p> Status : {{ StatusMap[expense.status] }}</p>
    <button style="background-color: green; color: white;" (click)="Approve(expense.id)">Approve</button>
    <button style="background-color: red; color: white;" (click)="Reject(expense.id)">Reject</button>
    </div>

  `

})
export class RequestsComponent {
  private readonly api: ExpenseApiService;
  expenses: Expense[] = [];
  private statusFilter = -1;
  StatusMap: Record<number, string> = {
    0: 'Pending',
    1: 'Approved',
    2: 'Rejected'
  };
  constructor(api: ExpenseApiService) {
    this.api = api;
  }
  ngOnInit(): void {
    this.getExpenses();
  }
  getExpenses(): void {
    this.api.list(this.statusFilter == -1 ? undefined : this.statusFilter.toString()).subscribe({
      next: (x) => {
        this.expenses = x;
        console.log(x);
      },
      error: (err) => console.error(err)
    });
  }
  SetFilter(status: number): void {
    this.statusFilter = status;
    this.getExpenses();
  }
  Approve(id: number): void {
    this.api.approve(id).subscribe({
      next: () => {
        console.log('Expense approved successfully');
        this.getExpenses(); 
      },
      error: (err) => console.error('Error approving expense:', err)
    });
  }
  Reject(id: number): void {
    this.api.reject(id).subscribe({
      next: () => {
        console.log('Expense rejected successfully');
        this.getExpenses(); 
      },
      error: (err) => console.error('Error rejecting expense:', err)
    });
  }
}
