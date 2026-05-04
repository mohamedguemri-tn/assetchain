import { Component, ElementRef, OnInit, ViewChild } from '@angular/core';
import {
  FormBuilder,
  FormGroup,
  ReactiveFormsModule,
  Validators,
  FormsModule,
} from '@angular/forms';
import { SecteurActivite } from '../../models/secteur-activite.model';
import { SecteurActiviteService } from '../../services/secteur-activt/secteur-activt.service';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { HttpErrorResponse } from '@angular/common/http';
import { StatutService } from '../../services/parmt-stat/statut.service';
import { Statut } from '../../models/statut.model';
import { STAT_TOUT } from '../../app.constants';

@Component({
  selector: 'app-secteur-activite',
  standalone: true,
  imports: [ReactiveFormsModule, FormsModule, CommonModule, RouterModule],
  templateUrl: './secteur-activt.component.html',
  styleUrls: ['./secteur-activt.component.css'],
  providers: [SecteurActiviteService],
})
export class SecteurActiviteComponent implements OnInit {
  secteurForm: FormGroup;
  secteurs: SecteurActivite[] = [];
  statuts: Statut[] = [];
  pagedSecteurs: SecteurActivite[] = []; // Secteurs paginés
  selectedSecteur: SecteurActivite | null = null;
  isEditing = false;
  showForm = false;
  filteredSecteurs: SecteurActivite[] = []; // Secteurs filtrés

  // Pagination
  currentPage = 1;
  itemsPerPage = 10; // Nombre d'éléments par page
  totalPages = 1;

  // Variables pour les filtres
  searchCode: string = '';
  searchLibelle: string = '';
  searchDescription: string = '';
  searchStatut: string = '';
  searchDateCreation: string = '';
  searchUtilisateur: string = '';

  @ViewChild('formSection') formSection!: ElementRef; // Référence à la section du formulaire

  constructor(
    private fb: FormBuilder,
    private secteurService: SecteurActiviteService,
    private statutService: StatutService
  ) {
    this.secteurForm = this.createForm();
  }

  ngOnInit(): void {
    this.loadStatuts(); // Charge les statuts en premier
    this.loadSecteurs();
  }

  private createForm(): FormGroup {
    return this.fb.group({
      id: [null], // Ajout du contrôle pour l'ID
      code: [
        '',
        [Validators.required, Validators.minLength(3), Validators.maxLength(5)],
      ],
      libelle: ['', Validators.required],
      description: [''],
      statut: [
        this.statuts.length > 0 ? this.statuts[0].code : '',
        Validators.required,
      ], // Initialiser avec une valeur valide
      dahCreation: [new Date().toISOString()],
      utilsCreation: ['Admin'],
    });
  }

  private loadSecteurs(): void {
    this.secteurService.getAllSecteurs().subscribe({
      next: (secteurs) => {
        this.secteurs = secteurs;
        this.filteredSecteurs = secteurs; // Initialiser les secteurs filtrés
        this.updatePagination(); // Mettre à jour la pagination après le chargement des données
      },
      error: (err: HttpErrorResponse) =>
        console.error('Erreur lors du chargement des secteurs:', err.message),
    });
  }

  private loadStatuts(): void {
    this.statutService.getStatutsbyobj(STAT_TOUT).subscribe({
      next: (statuts) => {
        this.statuts = statuts;
        this.secteurForm
          .get('statut')
          ?.setValue(statuts.length > 0 ? statuts[0].code : ''); // Initialiser avec une valeur valide
      },
      error: (err: HttpErrorResponse) =>
        console.error('Erreur lors du chargement des statuts:', err.message),
    });
  }

  showAddForm(): void {
    this.isEditing = false;
    this.selectedSecteur = null;
    this.showForm = true;

    // Supprimer le contrôle d'ID s'il existe
    if (this.secteurForm.contains('id')) {
      this.secteurForm.removeControl('id');
    }

    this.secteurForm.reset({
      dahCreation: new Date().toISOString(),
      utilsCreation: 'Admin',
      statut: this.statuts.length > 0 ? this.statuts[0].code : '', // Réinitialiser avec une valeur valide
    });
  }

  editSecteur(secteur: SecteurActivite): void {
    this.selectedSecteur = secteur;
    this.isEditing = true;
    this.showForm = true;

    // Ajout d'un contrôle pour l'ID s'il n'existe pas déjà
    if (!this.secteurForm.contains('id')) {
      this.secteurForm.addControl('id', this.fb.control(secteur.id));
    } else {
      this.secteurForm.get('id')?.setValue(secteur.id);
    }

    this.secteurForm.patchValue(secteur);
  }

  cancelEdit(): void {
    this.selectedSecteur = null;
    this.isEditing = false;
    this.showForm = false;

    // Supprimer le contrôle d'ID s'il existe
    if (this.secteurForm.contains('id')) {
      this.secteurForm.removeControl('id');
    }

    this.secteurForm.reset({
      dahCreation: new Date().toISOString(),
      utilsCreation: 'Admin',
      statut: this.statuts.length > 0 ? this.statuts[0].code : '', // Réinitialiser avec une valeur valide
    });
  }

  onSubmit(): void {
    console.log('Valeurs du formulaire:', this.secteurForm.value); // Afficher les valeurs du formulaire
    console.log('État du formulaire:', this.secteurForm.valid); // Afficher si le formulaire est valide

    if (this.secteurForm.valid) {
      const secteur: SecteurActivite = this.secteurForm.value;

      if (this.isEditing && secteur.id) {
        // Modifier un secteur existant
        this.secteurService.updateSecteur(secteur).subscribe({
          next: () => {
            console.log('Modification réussie');
            this.loadSecteurs();
            this.cancelEdit();
          },
          error: (err: HttpErrorResponse) => {
            console.error('Erreur lors de la modification:', err);
            alert(
              'Une erreur est survenue lors de la modification du secteur. Veuillez réessayer.'
            );
          },
        });
      } else {
        // Ajouter un nouveau secteur
        this.secteurService.addSecteur(secteur).subscribe({
          next: () => {
            console.log('Ajout réussi');
            this.loadSecteurs();
            this.cancelEdit();
          },
          error: (err: HttpErrorResponse) => {
            console.error("Erreur lors de l'ajout:", err);
            alert(
              "Une erreur est survenue lors de l'ajout du secteur. Veuillez réessayer."
            );
          },
        });
      }
    } else {
      console.error(
        'Le formulaire est invalide. Veuillez vérifier les champs.'
      );
      alert('Le formulaire est invalide. Veuillez vérifier les champs.');
    }
  }

  deleteSecteur(id: number, event: Event): void {
    event.stopPropagation();
    if (confirm('Êtes-vous sûr de vouloir supprimer ce secteur ?')) {
      this.secteurService.deleteSecteurById(id).subscribe({
        next: () => {
          console.log('Suppression réussie');
          this.loadSecteurs();
        },
        error: (err: HttpErrorResponse) =>
          console.error('Erreur lors de la suppression:', err.message),
      });
    }
  }

  // Appliquer les filtres
  applyFilter(): void {
    this.filteredSecteurs = this.secteurs.filter(
      (secteur) =>
        (this.searchCode
          ? secteur.code.toLowerCase().includes(this.searchCode.toLowerCase())
          : true) &&
        (this.searchLibelle
          ? secteur.libelle
              .toLowerCase()
              .includes(this.searchLibelle.toLowerCase())
          : true) &&
        (this.searchDescription
          ? secteur.description
              .toLowerCase()
              .includes(this.searchDescription.toLowerCase())
          : true) &&
        (this.searchStatut ? secteur.statut === this.searchStatut : true) &&
        (this.searchDateCreation
          ? secteur.dahCreation.includes(this.searchDateCreation)
          : true) &&
        (this.searchUtilisateur
          ? secteur.utilsCreation
              .toLowerCase()
              .includes(this.searchUtilisateur.toLowerCase())
          : true)
    );
    this.updatePagination(); // Mettre à jour la pagination après le filtrage
  }

  // Mettre à jour la pagination
  updatePagination(): void {
    this.totalPages = Math.ceil(
      this.filteredSecteurs.length / this.itemsPerPage
    ); // Calculer le nombre total de pages
    const startIndex = (this.currentPage - 1) * this.itemsPerPage; // Index de départ
    const endIndex = startIndex + this.itemsPerPage; // Index de fin
    this.pagedSecteurs = this.filteredSecteurs.slice(startIndex, endIndex); // Extraire les éléments paginés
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

  // Obtenir le libellé du statut en fonction du code
  getStatutLibelle(codeStatut: string): string {
    const statut = this.statuts.find((s) => s.code === codeStatut);
    return statut ? statut.libelle : 'Inconnu';
  }
}
