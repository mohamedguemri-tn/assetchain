import { Component, OnInit } from '@angular/core';
import { ActivatedRoute, RouterModule } from '@angular/router';
import { UserService } from '../../../../core/services/user/user.service';
import { JustificatifService } from '../../../../core/services/justificatif/justificatif.service';
import { CommonModule } from '@angular/common';
import { HttpErrorResponse } from '@angular/common/http';
import { FormsModule } from '@angular/forms';

declare var bootstrap: any;

@Component({
  selector: 'app-pending-user-details',
  standalone: true,
  imports: [CommonModule, RouterModule, FormsModule],
  templateUrl: './pending-user-details.component.html',
  styleUrls: ['./pending-user-details.component.css']
})
export class PendingUserDetailsComponent implements OnInit {
  userId!: string;
  user: any;
  isLoading = true;
  approvalSuccess = false;
  approvalError = false;
  rejectionReason = '';
  rejectionSuccess = false;
  rejectionError = false;
  errorMessage = '';
  justificatifs: any[] = [];

  constructor(
    private route: ActivatedRoute,
    private _userService: UserService,
    private _justificatifService: JustificatifService
  ) {}

  ngOnInit(): void {
    this.userId = this.route.snapshot.paramMap.get('id')!;
    // Fetch user details
    this._userService.getPendingUserById(this.userId).subscribe({
      next: (data) => {
        this.user = data;
        this.isLoading = false;
      },
      error: (err) => {
        console.error('Erreur lors de la récupération de l\'utilisateur', err);
        this.isLoading = false;
      }
    });
    // Fetch justificatifs
    this._justificatifService.getAllJustificatifUser(this.userId).subscribe({
      next: (data) => {
        this.justificatifs = data;
        
      },
      error: (err: HttpErrorResponse) => {
        console.error('Erreur lors de la récupération des justificatifs', err);
      }
    });
  }

  approveUser(): void {
    this.approvalSuccess = false;
    this.approvalError = false;

    this._userService.approveUser(this.userId).subscribe({
      next: () => {
        this.approvalSuccess = true;
        this.openModal('approvalModal');
      },
      error: (err: HttpErrorResponse) => {
        this.approvalError = true;
        console.error(err);
        this.openModal('approvalModal');
      }
    });
  }

  confirmRejection(): void {
    this.isLoading = true;
    this._userService.rejectUser(this.userId, this.rejectionReason).subscribe({
      next: () => {
        this.rejectionSuccess = true;
        this.rejectionError = false;
        this.isLoading = false;
        this.openModal('rejectionModal');
      },
      error: (error) => {
        this.rejectionSuccess = false;
        this.rejectionError = true;
        this.isLoading = false;
        this.errorMessage = error.error?.message || 'Une erreur est survenue lors du refus de l\'utilisateur';
      }
    });
  }

  rejectUser(): void {
    this.openModal('rejectionModal');
  }

  openModal(modalId: string): void {
    const modal = new bootstrap.Modal(document.getElementById(modalId));
    modal.show();
  }

  openDocument(doc: any): void {
    
    
    this._justificatifService.viewJustificatif(doc.id).subscribe({
      next: (response) => {
        const blob = new Blob([response], { type: 'application/pdf' });
        const url = window.URL.createObjectURL(blob);
        window.open(url, '_blank');
        setTimeout(() => window.URL.revokeObjectURL(url), 10000);
      },
      error: (err: HttpErrorResponse) => {
        console.error('Erreur lors de l\'ouverture du document', err);
      }
    });
  }

  downloadDocument(doc: any): void {
    const docId = doc.id;
    if (!docId) {
      console.error('Invalid document ID');
      return;
    }

    this._justificatifService.downloadJustificatif(docId).subscribe({
      next: (blob) => {
        const a = document.createElement('a');
        const url = window.URL.createObjectURL(blob);
        a.href = url;
        a.download = doc.fileName || 'document.pdf';
        a.click();
        window.URL.revokeObjectURL(url);
      },
      error: (err) => {
        console.error('Download failed', err);
        alert('Failed to download the document.');
      }
    });
  }
}