import { Component, ElementRef, OnInit, ViewChild } from '@angular/core';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators, FormsModule } from '@angular/forms';
import { Statut } from '../../models/statut.model';
import { StatutService } from '../../services/parmt-stat/statut.service';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { JsonPipe } from '@angular/common';
import { HttpErrorResponse } from '@angular/common/http';

@Component({
  selector: 'app-parmt-stat',
  standalone: true,
  imports: [ReactiveFormsModule, FormsModule, CommonModule, RouterModule],
  templateUrl: './statut.component.html',
  styleUrls: ['./statut.component.css'],
  providers: [StatutService],
})
export class StatutComponent implements OnInit {
  statutForm: FormGroup;
  statuts: Statut[] = [];
  pagedStatuts: Statut[] = []; // Statuts paginés
  selectedStatut: Statut | null = null;
  isEditing = false;
  showForm = false;
  filteredStatuts: Statut[] = []; // Statuts filtrés

  // Pagination
  currentPage = 1;
  itemsPerPage = 10; // Nombre d'éléments par page
  totalPages = 1;

  // Variables pour les filtres
  searchCode: string = '';
  searchLibelle: string = '';
  searchDescription: string = '';

  @ViewChild('formSection') formSection!: ElementRef; // Référence à la section du formulaire

  constructor(
    private fb: FormBuilder,
    private statutService: StatutService
  ) {
    this.statutForm = this.createForm();
  }

  ngOnInit(): void {
    this.loadStatuts();
  }

  private createForm(): FormGroup {
    return this.fb.group({
      id: [null],
      code: ['', [Validators.required, Validators.minLength(3), Validators.maxLength(5)]],
      objetGroup: ['', Validators.required],
      libelle: ['', Validators.required],
      description: [''],
      ordreAffichage: [0, Validators.required],
      dahCreation: [new Date().toISOString()],
      utilsCreation: ['Admin'],
    });
  }

  private loadStatuts(): void {
    this.statutService.getStatuts().subscribe({
      next: (statuts) => {
        this.statuts = statuts;
        this.filteredStatuts = statuts; // Initialiser les statuts filtrés
        this.updatePagination(); // Mettre à jour la pagination
      },
      error: (err: HttpErrorResponse) => console.error('Erreur lors du chargement des statuts:', err.message),
    });
  }

  showAddForm(): void {
    this.isEditing = false;
    this.selectedStatut = null;
    this.showForm = true;

    // Supprimer le contrôle d'ID s'il existe
    if (this.statutForm.contains('id')) {
      this.statutForm.removeControl('id');
    }

    this.statutForm.reset({
      dahCreation: new Date().toISOString(),
      utilsCreation: 'Admin',
    });
    this.scrollToForm(); // Faire défiler vers le formulaire
  }

  editStatut(statut: Statut): void {
    this.selectedStatut = statut;
    this.isEditing = true;
    this.showForm = true;

    // Ajout d'un contrôle pour l'ID s'il n'existe pas déjà
    if (!this.statutForm.contains('id')) {
      this.statutForm.addControl('id', this.fb.control(statut.code));
    } else {
      this.statutForm.get('id')?.setValue(statut.code)
    }

    this.statutForm.patchValue(statut);
    this.scrollToForm(); // Faire défiler vers le formulaire
  }

  cancelEdit(): void {
    this.selectedStatut = null;
    this.isEditing = false;
    this.showForm = false;

    // Supprimer le contrôle d'ID s'il existe
    if (this.statutForm.contains('id')) {
      this.statutForm.removeControl('id');
    }

    this.statutForm.reset({
      dahCreation: new Date().toISOString(),
      utilsCreation: 'Admin',
    });
  }

  onSubmit(): void {
    if (this.statutForm.valid) {
      const statut: Statut = this.statutForm.value;

      if (this.isEditing && statut.code) {
        // Modifier un statut existant
        this.statutService.updateStatut(statut).subscribe({
          next: () => {
            console.log('Modification réussie');
            this.loadStatuts();
            this.cancelEdit();
          },
          error: (err: HttpErrorResponse) => {
            console.error('Erreur lors de la modification:', err);
            alert('Une erreur est survenue lors de la modification du statut. Veuillez réessayer.');
          },
        });
      } else {
        // Ajouter un nouveau statut
        this.statutService.addStatut(statut).subscribe({
          next: () => {
            console.log('Ajout réussi');
            this.loadStatuts();
            this.cancelEdit();
          },
          error: (err: HttpErrorResponse) => {
            console.error('Erreur lors de l\'ajout:', err);
            alert('Une erreur est survenue lors de l\'ajout du statut. Veuillez réessayer.');
          },
        });
      }
    } else {
      console.error('Le formulaire est invalide. Veuillez vérifier les champs.');
      alert('Le formulaire est invalide. Veuillez vérifier les champs.');
    }
  }

  // Appliquer les filtres
  applyFilter(): void {
    this.filteredStatuts = this.statuts.filter((statut) =>
      (this.searchCode ? statut.code.toLowerCase().includes(this.searchCode.toLowerCase()) : true) &&
      (this.searchLibelle ? statut.libelle.toLowerCase().includes(this.searchLibelle.toLowerCase()) : true) &&
      (this.searchDescription ? statut.description.toLowerCase().includes(this.searchDescription.toLowerCase()) : true)
    );
    this.updatePagination(); // Mettre à jour la pagination après le filtrage
  }

  // Mettre à jour la pagination
  updatePagination(): void {
    this.totalPages = Math.ceil(this.filteredStatuts.length / this.itemsPerPage); // Calculer le nombre total de pages
    const startIndex = (this.currentPage - 1) * this.itemsPerPage; // Index de départ
    const endIndex = startIndex + this.itemsPerPage; // Index de fin
    this.pagedStatuts = this.filteredStatuts.slice(startIndex, endIndex); // Extraire les éléments paginés
  }

  // Aller à la page précédente
  previousPage(): void {
    if (this.currentPage > 1) {
      this.currentPage--;
      this.updatePagination();
    }
  }

  // Aller à la page suivante
  nextPage(): void {
    if (this.currentPage < this.totalPages) {
      this.currentPage++;
      this.updatePagination();
    }
  }

  // Méthode pour faire défiler vers le formulaire
  scrollToForm(): void {
    if (this.formSection) {
      this.formSection.nativeElement.scrollIntoView({ behavior: 'smooth', block: 'start' });
    }
  }

  deleteStatut(code: string, event: Event): void {
    event.stopPropagation();
    if (confirm('Êtes-vous sûr de vouloir supprimer ce statut ?')) {
      this.statutService.deleteStatut(code).subscribe({
        next: () => this.loadStatuts(),
        error: (err: HttpErrorResponse) => console.error('Erreur lors de la suppression:', err.message),
      });
    }
  }
}
