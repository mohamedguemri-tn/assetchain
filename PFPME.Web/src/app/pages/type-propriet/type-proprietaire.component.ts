import { Component, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators, FormsModule } from '@angular/forms';
import { TypeProprietaire } from '../../models/type-proprietaire.model';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { JsonPipe } from '@angular/common';
import { HttpErrorResponse } from '@angular/common/http';
import { take } from 'rxjs';
import { TypeProprietaireService } from '../../services/type-propriet/type-propriet.service';

@Component({
  selector: 'app-type-proprietaire',
  standalone: true,
  imports: [ReactiveFormsModule, FormsModule, CommonModule, RouterModule],
  templateUrl: './type-proprietaire.component.html',
  styleUrls: ['./type-proprietaire.component.css'],
  providers: [TypeProprietaireService],
})
export class TypeProprietaireComponent implements OnInit {
  typeProprietaireForm: FormGroup;
  typeProprietaires: TypeProprietaire[] = [];
  filteredTypeProprietaires: TypeProprietaire[] = [];
  pagedTypeProprietaires: TypeProprietaire[] = [];
  selectedTypeProprietaire: TypeProprietaire | null = null;
  isEditing = false;
  showForm = false;

  // Pagination
  currentPage = 1;
  itemsPerPage = 10;
  totalPages = 1;
    searchCode: any;
    searchLibelle: any;
    searchDescription: any;
    searchCreationDate: any;

  constructor(
    private fb: FormBuilder,
    private typeProprietaireService: TypeProprietaireService
  ) {
    this.typeProprietaireForm = this.createForm();
  }

  ngOnInit(): void {
    this.loadTypeProprietaires();
  }

  private createForm(): FormGroup {
    return this.fb.group({
      code: ['', [Validators.required, Validators.minLength(1)]],
      libelle: ['', Validators.required],
      peutGererActif: [false],
      description: [''],
      institution: [false],
      dahCreation: [new Date().toISOString()],
      utilsCreation: ['Admin'],
    });
  }

  private loadTypeProprietaires(): void {
    this.typeProprietaireService
      .getAllTypeProprietaires()
      .pipe(take(1))
      .subscribe({
        next: (typeProprietaires) => {
          this.typeProprietaires = typeProprietaires;
          this.filteredTypeProprietaires = typeProprietaires;
          this.updatePagination();
        },
        error: (err: HttpErrorResponse) => console.error('Erreur lors du chargement:', err.message),
      });
  }

  showAddForm(): void {
    this.showForm = true;
    this.isEditing = false;
    this.selectedTypeProprietaire = null;

    // S'assurer que le formulaire est réinitialisé correctement
    if (this.typeProprietaireForm.contains('id')) {
      this.typeProprietaireForm.removeControl('id');
    }

    this.typeProprietaireForm.reset({
      dahCreation: new Date().toISOString(),
      utilsCreation: 'Admin',
    });
  }

  editTypeProprietaire(type: TypeProprietaire): void {
    this.showForm = true;
    this.isEditing = true;
    this.selectedTypeProprietaire = type;

    // Ajout d'un contrôle pour l'ID s'il n'existe pas déjà
    if (!this.typeProprietaireForm.contains('id')) {
      this.typeProprietaireForm.addControl('id', this.fb.control(type.id));
    } else {
      this.typeProprietaireForm.get('id')?.setValue(type.id);
    }

    this.typeProprietaireForm.patchValue(type);
  }

  cancelEdit(): void {
    this.showForm = false;
    this.isEditing = false;
    this.selectedTypeProprietaire = null;

    // Supprimer le contrôle d'ID s'il existe
    if (this.typeProprietaireForm.contains('id')) {
      this.typeProprietaireForm.removeControl('id');
    }

    this.typeProprietaireForm.reset({
      dahCreation: new Date().toISOString(),
      utilsCreation: 'Admin',
    });
  }

  onSubmit(): void {
    console.log('Form submitted:', this.typeProprietaireForm.value);
    if (this.typeProprietaireForm.valid) {
      console.log('Form is valid, proceeding with submission');
      const typeProprietaire: TypeProprietaire = this.typeProprietaireForm.value;

      if (this.isEditing) {
        // Modifier un type de propriétaire existant
        this.typeProprietaireService.updateTypeProprietaire(typeProprietaire).subscribe({
          next: () => {
            console.log('Modification réussie');
            this.loadTypeProprietaires();
            this.cancelEdit();
          },
          error: (err: HttpErrorResponse) => {
            console.error('Erreur lors de la modification:', err);
            console.error('Détails de l\'erreur:', err.error);
          },
        });
      } else {
        // Ajouter un nouveau type de propriétaire
        this.typeProprietaireService.addTypeProprietaire(typeProprietaire).subscribe({
          next: () => {
            console.log('Ajout réussi');
            this.loadTypeProprietaires();
            this.cancelEdit();
          },
          error: (err: HttpErrorResponse) => {
            console.error('Erreur lors de l\'ajout:', err);
            console.error('Détails de l\'erreur:', err.error);
          },
        });
      }
    } else {
      console.error('Le formulaire est invalide. Veuillez vérifier les champs.');
      alert('Le formulaire est invalide. Veuillez vérifier les champs.');
    }
  }

  deleteTypeProprietaire(id: number, event: Event): void {
    event.stopPropagation();
    if (confirm('Êtes-vous sûr de vouloir supprimer ce type de propriétaire ?')) {
      this.typeProprietaireService.deleteTypeProprietaireById(id).subscribe({
        next: () => {
          console.log('Suppression réussie');
          this.loadTypeProprietaires();
        },
        error: (err: HttpErrorResponse) => console.error('Erreur lors de la suppression:', err.message),
      });
    }
  }
  applyFilter(): void {
    this.filteredTypeProprietaires = this.typeProprietaires.filter((item) => {
      const matchesCode = this.searchCode
        ? item.code.toLowerCase().includes(this.searchCode.toLowerCase())
        : true;
      const matchesLibelle = this.searchLibelle
        ? item.libelle.toLowerCase().includes(this.searchLibelle.toLowerCase())
        : true;
      const matchesDescription = this.searchDescription
        ? item.description?.toLowerCase().includes(this.searchDescription.toLowerCase())
        : true;
      const matchesCreationDate = this.searchCreationDate
        ? item.dahCreation === this.searchCreationDate
        : true;

      return matchesCode && matchesLibelle && matchesDescription && matchesCreationDate;
    });

    // Mettre à jour la pagination après le filtrage
    this.updatePagination();
  }
  updatePagination(): void {
    this.totalPages = Math.ceil(this.filteredTypeProprietaires.length / this.itemsPerPage);
    const startIndex = (this.currentPage - 1) * this.itemsPerPage;
    const endIndex = startIndex + this.itemsPerPage;
    this.pagedTypeProprietaires = this.filteredTypeProprietaires.slice(startIndex, endIndex);
  }

  previousPage(): void {
    if (this.currentPage > 1) {
      this.currentPage--;
      this.updatePagination();
    }
  }

  nextPage(): void {
    if (this.currentPage < this.totalPages) {
      this.currentPage++;
      this.updatePagination();
    }
  }
}
