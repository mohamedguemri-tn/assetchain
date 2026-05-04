import { CommonModule } from '@angular/common';
import { HttpErrorResponse } from '@angular/common/http';
import { ChangeDetectorRef, Component, OnDestroy, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, FormsModule, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatDialog } from '@angular/material/dialog';
import { MatSnackBar } from '@angular/material/snack-bar';
import { RouterModule } from '@angular/router';
import { STAT_ACTIFS_PME } from '../../../app.constants';
import { Actif } from '../../../models/actif.model';
import { Proprietaire } from '../../../models/proprietaire.model';
import { Statut } from '../../../models/statut.model';
import { TypeActif } from '../../../models/type-actif.model';
import { ActifService } from '../../../services/actif/actif.service';
import { BlockchainService } from '../../../services/blockchain/blockchain.service';
import { StatutService } from '../../../services/parmt-stat/statut.service';
import { ProprietaireService } from '../../../services/proprietaire/proprietaire.service';
import { TypeActifService } from '../../../services/type-actif/type-actif.service';
import { AuthService } from '../../../core/services/auth.service';

import { DashboardLayoutComponent } from '../../../components/layout/dashboard-layout.component';
import { StatCardComponent } from '../../../components/shared/stat-card/stat-card.component';
import { StatusBadgeComponent } from '../../../components/shared/status-badge/status-badge.component';

@Component({
  selector: 'app-garant-dashboard',
  standalone: true,
  imports: [
    ReactiveFormsModule,
    FormsModule,
    CommonModule,
    RouterModule,
    DashboardLayoutComponent,
    StatCardComponent,
    StatusBadgeComponent
  ],
  templateUrl: './garant-dashboard.component.html',
  styleUrls: ['./garant-dashboard.component.css']
})
export class GarantDashboardComponent implements OnInit, OnDestroy {
  actifs: Actif[] = [];
  filteredActifs: Actif[] = [];
  searchQuery: string = '';
  showAddActifModal: boolean = false;
  actifForm: FormGroup;
  statuts: Statut[] = [];
  pmes: Proprietaire[] = [];
  garants: Proprietaire[] = [];
  types: TypeActif[] = [];
  isTokenizing: boolean = false;
  isProcessing: boolean = false;
  isBlockchainReady: boolean = false;
  currentGarantId: number | null = null;
  isDataLoaded: boolean = false;

  constructor(
    private fb: FormBuilder,
    private actifService: ActifService,
    private typeActifService: TypeActifService,
    private statutService: StatutService,
    private cdr: ChangeDetectorRef,
    private proprietaireService: ProprietaireService,
    private snackBar: MatSnackBar,
    private dialog: MatDialog,
    private blockchainService: BlockchainService,
    private authService: AuthService
  ) {
    this.actifForm = this.fb.group({
      idPme: [null, Validators.required],
      idGarant: [null, Validators.required],
      idType: [null, Validators.required],
      idSmartContract: [null],
      nom: ['', [Validators.required]],
      description: [''],
      datAcquisition: [null],
      nbrUnite: [0, [Validators.required, Validators.min(1)]],
      valUnitaire: [0, [Validators.required, Validators.min(0)]],
      localisation: [''],
      statut: ['', Validators.required],
      dahCreation: [new Date().toISOString()],
      utilsCreation: ['Admin']
    });
  }

  async ngOnInit(): Promise<void> {
    if (!this.authService.isAuthenticated()) {
      this.snackBar.open('Vous devez être connecté pour accéder à ce tableau de bord', 'Fermer', { duration: 5000 });
      return;
    }

    const role = this.authService.getRole();
    const proprietaireId = this.authService.getPropritId();

    if (role !== 'GARANT' || !proprietaireId || proprietaireId === '0') {
      this.snackBar.open('Vous devez être connecté en tant que Garant', 'Fermer', { duration: 5000 });
      return;
    }

    this.currentGarantId = parseInt(proprietaireId, 10);
    this.actifForm.patchValue({ idGarant: this.currentGarantId });

    try {
      await Promise.all([
        this.loadStatuts(),
        this.loadPmes(),
        this.loadGarants(),
        this.loadTypes(),
        this.loadActifs()
      ]);
      this.isDataLoaded = true;
    } catch (error) {
      console.error('Initialisation échouée:', error);
      this.snackBar.open('Erreur lors de l\'initialisation', 'Fermer', { duration: 5000 });
    }

    this.cdr.detectChanges();
  }

  ngOnDestroy(): void {}

  private async loadPmes(): Promise<void> {
    return new Promise((resolve, reject) => {
      this.proprietaireService.getAllProprietairesPME().subscribe({
        next: (pmes) => {
          this.pmes = pmes;
          resolve();
        },
        error: (err) => {
          console.error('Erreur lors du chargement des PMEs:', err);
          this.snackBar.open('Erreur lors du chargement des PMEs', 'Fermer', { duration: 5000 });
          reject(err);
        }
      });
    });
  }

  private async loadGarants(): Promise<void> {
    return new Promise((resolve, reject) => {
      this.proprietaireService.getAllProprietaires().subscribe({
        next: (garants) => {
          this.garants = garants;
          resolve();
        },
        error: (err) => {
          console.error('Erreur lors du chargement des garants:', err);
          this.snackBar.open('Erreur lors du chargement des garants', 'Fermer', { duration: 5000 });
          reject(err);
        }
      });
    });
  }

  private async loadTypes(): Promise<void> {
    return new Promise((resolve, reject) => {
      this.typeActifService.getAllTypeActif().subscribe({
        next: (types) => {
          this.types = types;
          resolve();
        },
        error: (err) => {
          console.error('Erreur lors du chargement des types d\'actifs:', err);
          this.snackBar.open('Erreur lors du chargement des types d\'actifs', 'Fermer', { duration: 5000 });
          reject(err);
        }
      });
    });
  }

  private async loadActifs(): Promise<void> {
    return new Promise((resolve, reject) => {
      this.actifService.getAllActif().subscribe({
        next: (actifs) => {
          this.actifs = [...actifs];
          this.filteredActifs = [...actifs];
          this.cdr.detectChanges();
          resolve();
        },
        error: (err) => {
          console.error('Erreur lors du chargement des actifs:', err);
          this.snackBar.open('Erreur lors du chargement des actifs', 'Fermer', { duration: 5000 });
          reject(err);
        }
      });
    });
  }

  private async loadStatuts(): Promise<void> {
    return new Promise((resolve, reject) => {
      this.statutService.getStatutsbyobj(STAT_ACTIFS_PME).subscribe({
        next: (statuts) => {
          this.statuts = statuts;
          resolve();
        },
        error: (err: HttpErrorResponse) => {
          console.error('Erreur lors du chargement des statuts:', err.message);
          this.snackBar.open('Erreur lors du chargement des statuts', 'Fermer', { duration: 5000 });
          reject(err);
        }
      });
    });
  }

  getStatutLibelle(codeStatut: string): string {
    const statut = this.statuts.find(s => s.code === codeStatut);
    return statut ? statut.libelle : 'Inconnu';
  }

  resetForm(): void {
    this.actifForm.reset({
      idPme: null,
      idGarant: this.currentGarantId || null,
      idType: null,
      idSmartContract: null,
      nom: '',
      description: '',
      datAcquisition: null,
      nbrUnite: 1,
      valUnitaire: 0,
      localisation: '',
      statut: '',
      dahCreation: new Date().toISOString(),
      utilsCreation: 'Admin'
    });
    this.cdr.detectChanges();
  }

  onSubmit(): void {
    if (this.actifForm.valid && this.currentGarantId) {
      this.isProcessing = true;
      const actifData: Actif = {
        ...this.actifForm.value,
        idGarant: this.currentGarantId
      };

      this.actifService.addActif(actifData).subscribe({
        next: () => {
          this.snackBar.open('Actif ajouté avec succès', 'Fermer', { duration: 5000 });
          this.showAddActifModal = false;
          this.loadActifs();
          this.resetForm();
          this.isProcessing = false;
        },
        error: (err) => {
          console.error('Erreur lors de l\'ajout de l\'actif:', err);
          this.snackBar.open('Erreur lors de l\'ajout de l\'actif: ' + (err.message || 'Erreur inconnue'), 'Fermer', { duration: 5000 });
          this.isProcessing = false;
        }
      });
    } else {
      let errorMessage = 'Veuillez vérifier les champs suivants : ';
      if (!this.currentGarantId) {
        errorMessage += 'Vous devez être connecté en tant que Garant. ';
      }
      if (!this.actifForm.valid) {
        errorMessage += 'Tous les champs requis doivent être remplis correctement.';
      }
      this.snackBar.open(errorMessage, 'Fermer', { duration: 5000 });
    }
  }
}
