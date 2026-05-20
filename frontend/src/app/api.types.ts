export type ExpenseStatus = 'Pending' | 'Approved' | 'Rejected';

export interface Expense {
  id: number;
  title: string;
  amount: number;
  currency: string;
  status: ExpenseStatus;
  submittedBy: string;
  approvedBy?: string | null;
  createdAt: string;
}

export interface SubmitExpenseRequest {
  title: string | null;
  amount: number | null;
  currency: string | null;
  submittedBy: string | null;
}
