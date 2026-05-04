import { Component, ElementRef, OnInit, ViewChild } from '@angular/core';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators, FormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { HttpErrorResponse } from '@angular/common/http';
import { TypeActifService } from '../../services/type-actif/type-actif.service';
import { Statut } from '../../models/statut.model';
import { TypeActif } from '../../models/type-actif.model';
import { StatutService } from '../../services/parmt-stat/statut.service';
import { STAT_ACTIFS_PME, STAT_TYPE_ACTIF } from '../../app.constants';

@Component({
  selector: 'app-type-actif',
  standalone: true,
  imports: [ReactiveFormsModule, FormsModule, CommonModule, RouterModule],
  templateUrl: './type-actif.component.html',
  styleUrls: ['./type-actif.component.css'],
  providers: [TypeActifService],
})
export class TypeActifComponent implements OnInit {
  typeActifForm: FormGroup;
  typeActifs: TypeActif[] = [];
  pagedTypeActifs: TypeActif[] = [];
  selectedTypeActif: TypeActif | null = null;
  isEditing = false;
  showForm = false;
  filteredTypeActifs: TypeActif[] = [];
  statuts: Statut[] = [];

  // Pagination
  currentPage = 1;
  itemsPerPage = 10;
  totalPages = 1;

  @ViewChild('formSection') formSection!: ElementRef;
    searchCode: any;
    searchLibelle: any;
    searchDescription: any;

  constructor(
    private fb: FormBuilder,
    private typeActifService: TypeActifService,
    private statutService: StatutService
  ) {
    this.typeActifForm = this.createForm();
  }

  ngOnInit(): void {
    this.loadTypeActifs();
    this.loadStatuts();
  }

  private createForm(): FormGroup {
    return this.fb.group({
      code: ['', Validators.required],
      libelle: ['', Validators.required],
      description: [''],
      objetGroup: ['', Validators.required],
      dahCreation: [new Date().toISOString()],
      utilsCreation: ['Admin'],
    });
  }

  private loadTypeActifs(): void {
    this.typeActifService.getAllTypeActif().subscribe({
      next: (typeActifs) => {
        this.typeActifs = typeActifs;
        this.filteredTypeActifs = typeActifs;
        this.updatePagination();
      },
      error: (err: HttpErrorResponse) => console.error('Erreur lors du chargement des typeActifs:', err.message),
    });
  }
  private loadStatuts(): void {
    this.statutService.getStatutsbyobj(STAT_TYPE_ACTIF).subscribe({
      next: (statuts) => {
        this.statuts = statuts;
      },
      error: (err: HttpErrorResponse) => console.error('Erreur lors du chargement des statuts:', err.message),
    });
  }

  showAddForm(): void {
    this.isEditing = false;
    this.selectedTypeActif = null;
    this.showForm = true;

    // Supprimer le contrôle d'ID s'il existe
    if (this.typeActifForm.contains('id')) {
      this.typeActifForm.removeControl('id');
    }

    this.typeActifForm.reset({
      dahCreation: new Date().toISOString(),
      utilsCreation: 'Admin',
    });
    this.scrollToForm();
  }

  editTypeActif(typeActif: TypeActif): void {
    this.selectedTypeActif = typeActif;
    this.isEditing = true;
    this.showForm = true;

    // Ajout d'un contrôle pour l'ID s'il n'existe pas déjà
    if (!this.typeActifForm.contains('id')) {
      this.typeActifForm.addControl('id', this.fb.control(typeActif.id));
    } else {
      this.typeActifForm.get('id')?.setValue(typeActif.id);
    }

    this.typeActifForm.patchValue({
      code: typeActif.code,
      libelle: typeActif.libelle,
      description: typeActif.description,
      objetGroup: typeActif.objetGroupNavigation.code,
      dahCreation: typeActif.dahCreation,
      utilsCreation: typeActif.utilsCreation,
    });
    this.scrollToForm();
  }

  cancelEdit(): void {
    this.selectedTypeActif = null;
    this.isEditing = false;
    this.showForm = false;

    // Supprimer le contrôle d'ID s'il existe
    if (this.typeActifForm.contains('id')) {
      this.typeActifForm.removeControl('id');
    }

    this.typeActifForm.reset({
      dahCreation: new Date().toISOString(),
      utilsCreation: 'Admin',
    });
  }

  onSubmit(): void {
    if (this.typeActifForm.valid) {
      const typeActif: TypeActif = this.typeActifForm.value;

      if (this.isEditing && typeActif.id) {
        // Modifier un type d'actif existant
        this.typeActifService.updateTypeActif(typeActif).subscribe({
          next: () => {
            console.log('Modification réussie');
            this.loadTypeActifs();
            this.cancelEdit();
          },
          error: (err: HttpErrorResponse) => {
            console.error('Erreur lors de la modification:', err);
            alert('Une erreur est survenue lors de la modification du typeActif. Veuillez réessayer.');
          },
        });
      } else {
        // Ajouter un nouveau type d'actif
        this.typeActifService.addTypeActif(typeActif).subscribe({
          next: () => {
            console.log('Ajout réussi');
            this.loadTypeActifs();
            this.cancelEdit();
          },
          error: (err: HttpErrorResponse) => {
            console.error('Erreur lors de l\'ajout:', err);
            alert('Une erreur est survenue lors de l\'ajout du typeActif. Veuillez réessayer.');
          },
        });
      }
    } else {
      console.error('Le formulaire est invalide. Veuillez vérifier les champs.');
    }
  }

  applyFilter(): void {
    this.filteredTypeActifs = this.typeActifs.filter((typeActif) =>
      (this.searchCode ? typeActif.code.toLowerCase().includes(this.searchCode.toLowerCase()) : true) &&
      (this.searchLibelle ? typeActif.libelle.toLowerCase().includes(this.searchLibelle.toLowerCase()) : true) &&
      (this.searchDescription ? typeActif.description!.toLowerCase().includes(this.searchDescription.toLowerCase()) : true)
    );
    this.updatePagination();
  }

  updatePagination(): void {
    this.totalPages = Math.ceil(this.filteredTypeActifs.length / this.itemsPerPage);
    const startIndex = (this.currentPage - 1) * this.itemsPerPage;
    const endIndex = startIndex + this.itemsPerPage;
    this.pagedTypeActifs = this.filteredTypeActifs.slice(startIndex, endIndex);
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

  scrollToForm(): void {
    if (this.formSection) {
      this.formSection.nativeElement.scrollIntoView({ behavior: 'smooth', block: 'start' });
    }
  }

  deleteTypeActif(id: number, event: Event): void {
    event.stopPropagation();
    if (confirm('Êtes-vous sûr de vouloir supprimer ce typeActif ?')) {
      this.typeActifService.deleteTypeActifById(id).subscribe({
        next: () => this.loadTypeActifs(),
        error: (err: HttpErrorResponse) => console.error('Erreur lors de la suppression:', err.message),
      });
    }
  }
}
