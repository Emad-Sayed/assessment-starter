# 3-Hour Assessment: Rescue & Migrate (Monolith → Microservices + Clean Architecture)

You are given:
- A **Monolith .NET API** with two intentional backend issues.
- An **Angular 17+ frontend** with two missing screen and three bugs.

## Tasks
### A) Fix backend issues (Monolith)
1. **Duplicate**: `POST /api/expenses` creates duplicates if the same request is repeated.
2. **Race condition**: concurrent approvals can both succeed.

### B) Fix/complete frontend
1. Implement **Login screen** (`/login`).
2. Implement **Requests screen** (`/requests`) to show list of expenses with status filter.
3. Fix the **duplicate submit** behavior.
4. **Auth Issue**: Authentication not working in Frontend
5. **Missing Status Update**: Submitting the expense doesn't show status

### C) Migrate to microservices + Clean Architecture
Split the monolith into:
- Identity Service
- Expense Service
- Approval Service

Each service should follow Clean Architecture.
EndPoints should use Minimal Api's

### D) Apply CQRS
Separate read and write operations across the services:
- **Commands**: `SubmitExpense`, `ApproveExpense`, `RejectExpense` — each must go through a dedicated handler (use MediatR).
- **Queries**: `GetExpenses`, `GetExpenseById` — must use separate read models, not the same models as commands.
- Command handlers must not return domain entities directly — map to response DTOs.

### E) Apply Approval Rules by using an arch pattern
Approval rules differ by expense amount:
- **Under 500 AED** — auto-approved, no manager required.
- **500–5,000 AED** — requires one manager approval.
- **Over 5,000 AED** — requires two separate manager approvals.

Implement an **approval strategy** that selects the correct rule at runtime. The strategy should live in the Domain layer and must not leak into the controller. Each strategy must be independently testable.

## Bonus
- Use **.NET Aspire** to orchestrate the services.

## Notes
- An in-memory database can be used for simplicity.

