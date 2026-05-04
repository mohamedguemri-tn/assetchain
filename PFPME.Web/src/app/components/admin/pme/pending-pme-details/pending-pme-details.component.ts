import { Component, OnInit } from '@angular/core';
import { ActivatedRoute, Router, RouterModule } from '@angular/router';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { HttpErrorResponse } from '@angular/common/http';
import { ProprietaireService } from '../../../../services/proprietaire/proprietaire.service';
import { JustificatifService } from '../../../../core/services/justificatif/justificatif.service';

declare var bootstrap: any;

@Component({
  selector: 'app-proprietaire-details',
  standalone: true,
  imports: [CommonModule, RouterModule, FormsModule],
  templateUrl: './pending-pme-details.component.html',
  styleUrls: ['./pending-pme-details.component.css']
})
export class pendingPmeDetailsComponent implements OnInit {
  proprietaireId!: string;
  proprietaire: any;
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
    private _router: Router,
    private _proprietaireService: ProprietaireService,
    private _justificatifService: JustificatifService
  ) {}

  ngOnInit(): void {
    this.proprietaireId = this.route.snapshot.paramMap.get('id')!;
    this._proprietaireService.getProprietaireById(Number(this.proprietaireId)).subscribe({
      next: (data) => {
        this.proprietaire = data;
                console.log(this.proprietaire)

        this.isLoading = false;
      },
      error: (err) => {
        console.error('Erreur lors de la récupération du propriétaire', err);
        this.isLoading = false;
      }
    });
    this._justificatifService.getAllJustificatifpme(Number(this.proprietaireId)).subscribe({
      next: (data) => {
        this.justificatifs = data;
        
      },
      error: (err: HttpErrorResponse) => {
        console.error('Erreur lors de la récupération des justificatifs', err);
      }
    });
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


  approveProprietaire(): void {
    this.approvalSuccess = false;
    this.approvalError = false;

    this.proprietaire.isApproved = true; // Marquer le propriétaire comme approuvé

    this._proprietaireService.updateProprietaire(this.proprietaire,this.proprietaire.courriel,this.proprietaire.utilsCreation).subscribe({
      next: () => {
        this.approvalSuccess = true;
        this.openModal('approvalModal');
             //   this._router.navigate(['/admin/pending-pme']);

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
    this._proprietaireService.reject(this.proprietaire.id, this.rejectionReason,this.proprietaire.utilsCreation,this.proprietaire.courriel).subscribe({
      next: () => {
        this.rejectionSuccess = true;
        this.rejectionError = false;
        this.isLoading = false;
     //   this.route.navigate(['/admin/pending-pme']);
      },
      error: (error) => {
        this.rejectionSuccess = false;
        this.rejectionError = true;
        this.errorMessage = error.error?.message || 'Une erreur est survenue lors du refus.';
      }
    });
  }

  rejectProprietaire(): void {
    this.openModal('rejectionModal');
  }

  openModal(modalId: string): void {
    const modal = new bootstrap.Modal(document.getElementById(modalId));
    modal.show();
  }
}
