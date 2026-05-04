import { Component, Inject } from '@angular/core';
import { MAT_DIALOG_DATA, MatDialogRef, MatDialogModule } from '@angular/material/dialog';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-tokenize-confirmation',
  standalone: true,
  imports: [
    CommonModule,
    MatDialogModule,
    MatButtonModule,
    MatIconModule,
    MatProgressSpinnerModule
  ],
  template: `
  <h2 mat-dialog-title class="dialog-title">Confirmer la tokenisation</h2>
  <mat-dialog-content class="dialog-content">
    <div class="message-container">
      <mat-icon class="warning-icon">info</mat-icon>
      <div>
        <p>Êtes-vous sûr de vouloir tokeniser l'actif <strong>"{{ data.actifName }}"</strong> ?</p>
        <p class="irreversible-note">Cette action est irréversible.</p>
      </div>
    </div>
    
    <!-- Affichage des erreurs -->
    <div *ngIf="errorMessage" class="error-message">
      <mat-icon>error_outline</mat-icon>
      <span>{{ errorMessage }}</span>
    </div>
  </mat-dialog-content>
  <mat-dialog-actions align="end" class="dialog-actions">
    <button mat-stroked-button (click)="onCancel()" class="cancel-btn">Annuler</button>
    <button mat-raised-button 
            color="primary" 
            (click)="onConfirm()"
            [disabled]="isProcessing"
            class="confirm-btn">
      <span *ngIf="!isProcessing">Confirmer</span>
      <mat-spinner *ngIf="isProcessing" diameter="20" class="spinner"></mat-spinner>
    </button>
  </mat-dialog-actions>
`,
  styles: [`
  :host {
    --primary-color: #4361ee;  /* Bleu moderne */
    --secondary-color: #f8f9fa;  /* Fond très clair */
    --warning-color: #ff9e00;  /* Orange doux */
    --error-color: #ef233c;  /* Rouge atténué */
    --text-color: #2b2d42;  /* Noir bleuté */
    --border-color: #e9ecef;  /* Bordure claire */
  }

  .dialog-title {
    color: var(--primary-color);
    padding: 16px 24px;
    margin: 0;
    border-bottom: 1px solid var(--border-color);
    font-weight: 500;
    background-color: white;
  }

  .dialog-content {
    padding: 20px 24px;
    color: var(--text-color);
    background-color: var(--secondary-color);

    .message-container {
      display: flex;
      align-items: flex-start;
      gap: 12px;
      margin-bottom: 16px;

      .warning-icon {
        color: var(--warning-color);
        font-size: 24px;
        margin-top: 2px;
      }

      p {
        margin: 0;
        line-height: 1.5;
      }

      .irreversible-note {
        color: var(--text-color);
        opacity: 0.8;
        font-size: 14px;
      }
    }
  }

  .error-message {
    background-color: rgba(239, 35, 60, 0.08);
    color: var(--error-color);
    padding: 12px 16px;
    border-radius: 4px;
    display: flex;
    align-items: center;
    gap: 8px;
    margin-top: 16px;
    font-size: 14px;
  }

  .dialog-actions {
    padding: 16px 24px;
    border-top: 1px solid var(--border-color);
    background-color: var(--secondary-color);

    .cancel-btn {
      color: var(--text-color);
      border-color: var(--border-color);

      &:hover {
        background-color: rgba(0, 0, 0, 0.04);
      }
    }

    .confirm-btn {
      background-color: var(--primary-color);
      color: white;

      &:not([disabled]):hover {
        background-color: #3a56d4; /* Version plus sombre au hover */
      }
    }

    .spinner {
      ::ng-deep circle {
        stroke: white;
      }
    }
  }
`]
})
export class TokenizeConfirmationComponent {
  isProcessing = false;
  errorMessage: string | null = null;

  constructor(
    public dialogRef: MatDialogRef<TokenizeConfirmationComponent>,
    @Inject(MAT_DIALOG_DATA) public data: {
      actifName: string,
      tokenizeAction: (() => Promise<any>) | null
    }
  ) { }

  async onConfirm(): Promise<void> {
    if (!this.data.tokenizeAction) {
      this.dialogRef.close(true);
      return;
    }

    this.isProcessing = true;
    this.errorMessage = null;

    try {
      const result = await this.data.tokenizeAction();
      this.dialogRef.close({ confirmed: true, result });
    } catch (error) {
      this.errorMessage = this.extractErrorMessage(error);
      console.error('Tokenization error:', error);
    } finally {
      this.isProcessing = false;
    }
  }

  onCancel(): void {
    this.dialogRef.close(false);
  }

  private extractErrorMessage(error: any): string {
    if (error?.message?.includes('revert Asset already tokenized')) {
      return 'Cet actif a déjà été tokenisé';
    }
    if (error?.message) {
      return error.message;
    }
    return 'Une erreur inconnue est survenue';
  }
}
