import { Component, Inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { MatDialogModule, MatDialogRef, MAT_DIALOG_DATA } from '@angular/material/dialog';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { Investment } from '../../../../services/investment/investment.service';

@Component({
  selector: 'app-investment-dialog',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    MatDialogModule,
    MatFormFieldModule,
    MatInputModule,
    MatButtonModule
  ],
  template: `
    <h2 mat-dialog-title>{{ data ? 'Edit' : 'Add' }} Investment</h2>
    <div mat-dialog-content>
      <mat-form-field>
        <input matInput [(ngModel)]="investment.name" placeholder="Investment Name" required>
      </mat-form-field>
      <mat-form-field>
        <input matInput type="number" [(ngModel)]="investment.amount" placeholder="Amount" required>
      </mat-form-field>
      <mat-form-field>
        <input matInput type="number" [(ngModel)]="investment.returns" placeholder="Expected Returns" required>
      </mat-form-field>
      <mat-form-field>
        <input matInput [(ngModel)]="investment.description" placeholder="Description">
      </mat-form-field>
    </div>
    <div mat-dialog-actions>
      <button mat-button (click)="onCancel()">Cancel</button>
      <button mat-button color="primary" (click)="onSave()">Save</button>
    </div>
  `
})
export class InvestmentDialogComponent {
  investment: Partial<Investment>;

  constructor(
    public dialogRef: MatDialogRef<InvestmentDialogComponent>,
    @Inject(MAT_DIALOG_DATA) public data: Investment
  ) {
    this.investment = data ? { ...data } : {
      name: '',
      amount: 0,
      returns: 0,
      status: 'Pending',
      date: new Date()
    };
  }

  onCancel(): void {
    this.dialogRef.close();
  }

  onSave(): void {
    this.dialogRef.close(this.investment);
  }
}
