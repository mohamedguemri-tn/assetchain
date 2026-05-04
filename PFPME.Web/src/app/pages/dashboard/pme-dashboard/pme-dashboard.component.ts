import { Component, OnInit, ChangeDetectorRef, ChangeDetectionStrategy } from '@angular/core';
import { FormBuilder, FormGroup, FormsModule, ReactiveFormsModule, Validators } from '@angular/forms';
import { Actif } from '../../../models/actif.model';
import { ActifService } from '../../../services/actif/actif.service';
import { WalletService } from '../../../services/wallet/wallet.service';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { HttpErrorResponse } from '@angular/common/http';
import { STAT_ACTIFS_PME } from '../../../app.constants';
import { Statut } from '../../../models/statut.model';
import { StatutService } from '../../../services/parmt-stat/statut.service';
import { Proprietaire } from '../../../models/proprietaire.model';
import { MatDialog } from '@angular/material/dialog';
import { TypeActif } from '../../../models/type-actif.model';
import { TypeActifService } from '../../../services/type-actif/type-actif.service';
import { ProprietaireService } from '../../../services/proprietaire/proprietaire.service';
import { BlockchainService } from '../../../services/blockchain/blockchain.service';
import { environment } from '../../../../environments/environment';
import { TokenizeConfirmationComponent } from '../../pme-dashboard/tokenize-confirmation/tokenize-confirmation.component';
import { firstValueFrom } from 'rxjs';
import { AuthService } from '../../../core/services/auth.service';
import { forkJoin } from 'rxjs';
import { CurrencyService } from '../../../services/currency.service';
import { ethers } from 'ethers';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';

import { DashboardLayoutComponent } from '../../../components/layout/dashboard-layout.component';
import { StatCardComponent } from '../../../components/shared/stat-card/stat-card.component';
import { StatusBadgeComponent } from '../../../components/shared/status-badge/status-badge.component';

@Component({
  selector: 'app-pme-dashboard',
  standalone: true,
  imports: [
    ReactiveFormsModule,
    FormsModule,
    CommonModule,
    RouterModule,
    MatSnackBarModule,
    DashboardLayoutComponent,
    StatCardComponent,
    StatusBadgeComponent
  ],
  templateUrl: './pme-dashboard.component.html',
  styleUrls: ['./pme-dashboard.component.css'],
  changeDetection: ChangeDetectionStrategy.OnPush,
  providers: [
    BlockchainService,
    { provide: 'CONTRACT_ADDRESS', useValue: environment.contractAddress },
    { provide: 'CONTRACT_ABI', useValue: environment.contractABI }
  ]
})
export class PmeDashboardComponent implements OnInit {
  isApproved: boolean = false;
  isLoading: boolean = true;
  actifs: Actif[] = [];
  filteredActifs: Actif[] = [];
  paginatedActifs: Actif[] = [];
  searchQuery: string = '';
  showAddActifModal: boolean = false;
  actifForm: FormGroup;
  connectedAddress: string | null = null;
  statuts: Statut[] = [];
  pmes: Proprietaire[] = [];
  garants: Proprietaire[] = [];
  types: TypeActif[] = [];
  isTokenizing: boolean = false;
  isProcessing: boolean = false;
  isBlockchainReady: boolean = false;
  currentPmeId: number | null = null;
  // Propriétés pour les cartes statistiques
  totalValeurActifs: number = 0;
  evolutionValeurMensuelle: number = 5.2;
  actifsTokenises: Actif[] = [];
  totalPretsActifs: number = 89450;
  pourcentageUtilisationCapacite: number = 65;
  rendementMoyen: number = 0.085;
  evolutionRendement: number = 1.2;
  // Propriétés pour la pagination
  currentPage: number = 1;
  itemsPerPage: number = 5;
  itemsPerPageOptions: number[] = [5, 10, 20, 50];
  totalItems: number = 0;

  constructor(
    private fb: FormBuilder,
    private actifService: ActifService,
    private typeActifService: TypeActifService,
    private walletService: WalletService,
    private statutService: StatutService,
    private cdr: ChangeDetectorRef,
    private proprietaireService: ProprietaireService,
    private dialog: MatDialog,
    private blockchainService: BlockchainService,
    private authService: AuthService,
    private currencyService: CurrencyService,
    private snackBar: MatSnackBar
  ) {
    this.actifForm = this.fb.group({
      idPme: [null, Validators.required],
      idGarant: [0, Validators.required],
      idType: [0, Validators.required],
      idSmartContract: [null],
      nom: ['', Validators.required],
      description: [''],
      datAcquisition: [null],
      nbrUnite: [0, Validators.required],
      valUnitaire: [0, Validators.required],
      localisation: [''],
      statut: ['', Validators.required],
      dahCreation: [new Date().toISOString()],
      utilsCreation: ['Admin'],
    });
  }

  async ngOnInit(): Promise<void> {
    try {
      this.currentPmeId = parseInt(this.authService.getPropritId() || '0', 10);
      this.actifForm.patchValue({ idPme: this.currentPmeId, idGarant: this.currentPmeId });
      await this.checkPmeApproval();
      await this.loadStatuts();
      await this.loadPmes();
      await this.loadGarants();
      await this.loadTypes();
      await this.connectWallet();
      await this.initializeBlockchain();
      if (this.currentPmeId) {
        await this.loadActifs();
      } else {
        console.error('Cannot load actifs: currentPmeId is not set');
        this.snackBar.open('Impossible de charger les actifs : ID PME non défini', 'Fermer', { duration: 5000 });
      }
    } catch (error) {
      console.error('Initialisation failed:', error);
      this.snackBar.open(
        'Erreur lors de l\'initialisation: ' + (error instanceof Error ? error.message : 'Unknown error'),
        'Fermer',
        { duration: 5000 }
      );
      this.isLoading = false;
      this.cdr.detectChanges();
    }
  }

  private async checkPmeApproval(): Promise<void> {
    return new Promise((resolve, reject) => {
      if (!this.currentPmeId) {
        this.isApproved = false;
        this.isLoading = false;
        this.snackBar.open('Erreur : ID PME non défini', 'Fermer', { duration: 5000 });
        this.cdr.detectChanges();
        reject(new Error('currentPmeId is not set'));
        return;
      }
      this.proprietaireService.getProprietaireById(this.currentPmeId).subscribe({
        next: (pme) => {
          console.log('PME Response:', pme);
          this.isApproved = pme && typeof pme.isApproved !== 'undefined' ? pme.isApproved === true : false;
          if (!this.isApproved) {
            this.snackBar.open(
              "L'administrateur n'a pas encore approuvé cette entreprise. Veuillez réessayer plus tard.",
              'Fermer',
              { duration: 8000 }
            );
          }
          this.isLoading = false;
          this.cdr.detectChanges();
          resolve();
        },
        error: (err: HttpErrorResponse) => {
          console.error('Erreur lors de la récupération de la PME:', err);
          this.isApproved = false;
          this.isLoading = false;
          this.snackBar.open('Erreur lors de la vérification de l\'approbation PME', 'Fermer', { duration: 5000 });
          this.cdr.detectChanges();
          reject(err);
        }
      });
    });
  }

  private async loadActifs(): Promise<void> {
    if (!this.currentPmeId) {
      console.error('currentPmeId is not set');
      this.snackBar.open('Erreur : ID PME non défini', 'Fermer', { duration: 5000 });
      return;
    }
    this.actifService.getAllActifpme(this.currentPmeId).subscribe({
      next: (actifs) => {
        this.actifs = [...actifs];
        this.filteredActifs = [...actifs];
        this.calculateStats();
        this.updatePaginatedActifs();
        console.log('loadActifs: paginatedActifs initialisé avec', this.paginatedActifs.length, 'éléments');
        this.cdr.detectChanges();
      },
      error: (err: HttpErrorResponse) => {
        console.error('Erreur lors du chargement des actifs:', err);
        this.snackBar.open(`Erreur lors du chargement des actifs: ${err.message}`, 'Fermer', { duration: 5000 });
      }
    });
  }

  calculateStats(): void {
    this.totalValeurActifs = this.actifs.reduce((sum, actif) => sum + (actif.valUnitaire * actif.nbrUnite), 0);
    this.actifsTokenises = this.actifs.filter(actif => actif.statut === 'ATO');
    if (this.actifsTokenises.length > 0) {
      const totalRendement = this.actifsTokenises.reduce((sum) => sum + 0.08, 0);
      this.rendementMoyen = totalRendement / this.actifsTokenises.length;
    }
  }

  changeItemsPerPage(newSize: number): void {
    this.itemsPerPage = newSize;
    this.currentPage = 1;
    this.updatePaginatedActifs();
  }

  updatePaginatedActifs(): void {
    this.totalItems = this.filteredActifs.length;
    if (this.totalItems === 0) {
      this.paginatedActifs = [];
      this.currentPage = 1;
      this.cdr.markForCheck();
      return;
    }
    if (this.currentPage < 1 || (this.currentPage - 1) * this.itemsPerPage >= this.totalItems) {
      this.currentPage = 1;
    }
    const startIndex = (this.currentPage - 1) * this.itemsPerPage;
    const endIndex = Math.min(startIndex + this.itemsPerPage, this.totalItems);
    if (startIndex >= 0 && startIndex < this.filteredActifs.length) {
      this.paginatedActifs = this.filteredActifs.slice(startIndex, endIndex);
      console.log(`Page ${this.currentPage}: Affichage des éléments ${startIndex + 1} à ${endIndex} sur ${this.totalItems}`);
    } else {
      this.currentPage = 1;
      this.paginatedActifs = this.filteredActifs.slice(0, this.itemsPerPage);
      console.log(`Réinitialisation à la page 1: Affichage des éléments 1 à ${Math.min(this.itemsPerPage, this.totalItems)} sur ${this.totalItems}`);
    }
    this.cdr.detectChanges();
  }

  filterActifs(): void {
    this.filteredActifs = this.actifs.filter(actif =>
      actif.nom.toLowerCase().includes(this.searchQuery.toLowerCase()) ||
      actif.description?.toLowerCase().includes(this.searchQuery.toLowerCase())
    );
    this.currentPage = 1;
    this.updatePaginatedActifs();
  }

  previousPage(): void {
    if (this.currentPage > 1) {
      this.currentPage--;
      this.updatePaginatedActifs();
      console.log(`Navigation vers la page précédente: ${this.currentPage}`);
    }
  }

  nextPage(): void {
    const totalPages = this.getTotalPages();
    if (this.currentPage < totalPages) {
      this.currentPage++;
      this.updatePaginatedActifs();
      console.log(`Navigation vers la page suivante: ${this.currentPage}`);
    }
  }

  goToPage(page: number): void {
    const totalPages = this.getTotalPages();
    if (page >= 1 && page <= totalPages && page !== this.currentPage) {
      this.currentPage = page;
      this.updatePaginatedActifs();
      console.log(`Navigation directe vers la page: ${this.currentPage}`);
    }
  }

  getPages(): number[] {
    const totalPages = this.getTotalPages();
    const maxVisiblePages = 5;
    if (totalPages <= maxVisiblePages) {
      return Array.from({ length: totalPages }, (_, i) => i + 1);
    }
    let startPage = Math.max(1, this.currentPage - Math.floor(maxVisiblePages / 2));
    let endPage = startPage + maxVisiblePages - 1;
    if (endPage > totalPages) {
      endPage = totalPages;
      startPage = Math.max(1, endPage - maxVisiblePages + 1);
    }
    return Array.from({ length: endPage - startPage + 1 }, (_, i) => startPage + i);
  }

  getTotalPages(): number {
    return Math.max(1, Math.ceil(this.totalItems / this.itemsPerPage));
  }

  getCurrentRange(): string {
    const startItem = (this.currentPage - 1) * this.itemsPerPage + 1;
    const endItem = Math.min(startItem + this.itemsPerPage - 1, this.totalItems);
    return `${startItem}-${endItem} sur ${this.totalItems}`;
  }

  private async loadPmes(): Promise<void> {
    this.proprietaireService.getAllProprietairesPME().subscribe({
      next: (pmes) => {
        this.pmes = pmes;
        this.cdr.detectChanges();
      },
      error: (err) => {
        console.error('Erreur lors du chargement des PMEs:', err);
        this.snackBar.open('Une erreur est survenue lors du chargement des PMEs.', 'Fermer', { duration: 5000 });
      }
    });
  }

  private loadGarants(): void {
    forkJoin({
      pmes: this.proprietaireService.getAllProprietairesPME(),
      garants: this.proprietaireService.getAllProprietairesGarants()
    }).subscribe({
      next: (result) => {
        this.garants = result.garants;
        this.pmes = result.pmes;
        this.cdr.detectChanges();
      },
      error: (err) => {
        console.error('Erreur combinée:', err);
        this.snackBar.open('Erreur lors du chargement des données PME et garants', 'Fermer', { duration: 5000 });
      }
    });
  }

  private async loadTypes(): Promise<void> {
    this.typeActifService.getAllTypeActif().subscribe({
      next: (types) => {
        this.types = types;
        this.cdr.detectChanges();
      },
      error: (err) => {
        console.error('Erreur lors du chargement des types d\'actifs:', err);
        this.snackBar.open('Une erreur est survenue lors du chargement des types d\'actifs.', 'Fermer', { duration: 5000 });
      }
    });
  }

  private loadStatuts(): void {
    this.statutService.getStatutsbyobj(STAT_ACTIFS_PME).subscribe({
      next: (statuts) => {
        this.statuts = statuts;
        this.cdr.detectChanges();
      },
      error: (err: HttpErrorResponse) => {
        console.error('Erreur lors du chargement des statuts:', err.message);
        this.snackBar.open('Erreur lors du chargement des statuts', 'Fermer', { duration: 5000 });
      }
    });
  }

  getStatutLibelle(codeStatut: string): string {
    const statut = this.statuts.find(s => s.code === codeStatut);
    return statut ? statut.libelle : 'Inconnu';
  }

  async connectWallet(): Promise<void> {
    try {
      this.connectedAddress = await this.walletService.connectWallet();
      if (!ethers.isAddress(this.connectedAddress)) {
        throw new Error(`Invalid wallet address: ${this.connectedAddress}`);
      }
      console.log('[connectWallet] Connected address:', this.connectedAddress);
      this.cdr.detectChanges();
    } catch (error) {
      console.error('[connectWallet] Error:', error);
      this.snackBar.open(
        error instanceof Error && error.message.includes('network does not support ENS')
          ? 'Réseau non compatible avec ENS. Veuillez utiliser une adresse Ethereum valide.'
          : 'Erreur de connexion au wallet. Assurez-vous que MetaMask est installé.',
        'Fermer',
        { duration: 5000 }
      );
      this.connectedAddress = null;
      this.cdr.detectChanges();
    }
  }

  deleteActif(actif: Actif): void {
    if (confirm('Êtes-vous sûr de vouloir supprimer cet actif ?')) {
      this.actifService.deleteActif(actif.id).subscribe({
        next: () => {
          this.actifs = this.actifs.filter(a => a.id !== actif.id);
          this.filteredActifs = [...this.actifs];
          this.calculateStats();
          this.updatePaginatedActifs();
          this.cdr.detectChanges();
          this.snackBar.open('Actif supprimé avec succès.', 'Fermer', { duration: 5000 });
        },
        error: (err) => {
          console.error('Erreur lors de la suppression:', err);
          this.snackBar.open('Une erreur est survenue lors de la suppression de l\'actif.', 'Fermer', { duration: 5000 });
        }
      });
    }
  }

  editActif(actif: Actif): void {
    this.resetForm();
    if (!this.actifForm.contains('id')) {
      this.actifForm.addControl('id', this.fb.control(null));
    }
    this.actifForm.patchValue({
      ...actif,
      id: actif.id,
      idGarant: actif.idGarant || this.currentPmeId
    });
    this.showAddActifModal = true;
    this.cdr.detectChanges();
  }

  resetForm(): void {
    this.actifForm.reset({
      idPme: this.currentPmeId || 0,
      idGarant: this.currentPmeId || 0,
      idType: 0,
      idSmartContract: null,
      nom: '',
      description: '',
      datAcquisition: null,
      nbrUnite: 0,
      valUnitaire: 0,
      localisation: '',
      statut: '',
      dahCreation: new Date().toISOString(),
      utilsCreation: 'Admin'
    });
  }

  onSubmit(): void {
    console.log('[onSubmit] Form value:', this.actifForm.value, 'Valid:', this.actifForm.valid);
    if (this.actifForm.valid) {
      if (!this.currentPmeId) {
        console.error('[onSubmit] currentPmeId is not set');
        this.snackBar.open('Erreur : ID PME non défini', 'Fermer', { duration: 5000 });
        return;
      }
      const formValue = this.actifForm.value;
      const actif: Actif = {
        ...formValue,
        id: formValue.id,
        idPme: this.currentPmeId,
        idGarant: formValue.idGarant && formValue.idGarant !== 0 ? Number(formValue.idGarant) : this.currentPmeId,
        idType: Number(formValue.idType),
        idSmartContract: formValue.idSmartContract ? Number(formValue.idSmartContract) : null,
        nbrUnite: Number(formValue.nbrUnite),
        valUnitaire: Number(formValue.valUnitaire),
        statut: formValue.statut || 'DIS',
      };
      console.log('[onSubmit] Constructed actif:', actif);
      const isEditMode = !!actif.id && actif.id > 0;
      if (isEditMode) {
        console.log('[onSubmit] Updating actif ID:', actif.id);
        this.actifService.updateActif(actif).subscribe({
          next: (updatedActif) => {
            console.log('[onSubmit] Actif updated:', updatedActif);
            const index = this.actifs.findIndex(a => a.id === updatedActif.id);
            if (index !== -1) {
              this.actifs[index] = updatedActif;
              this.filteredActifs = [...this.actifs];
            }
            this.showAddActifModal = false;
            this.actifForm.reset();
            this.calculateStats();
            this.updatePaginatedActifs();
            this.cdr.detectChanges();
            this.snackBar.open('Actif modifié avec succès', 'Fermer', { duration: 5000 });
          },
          error: (err: HttpErrorResponse) => {
            console.error('[onSubmit] Update error:', err.status, err.message, err.error);
            this.snackBar.open(`Erreur lors de la modification: ${err.message || err.error || 'Erreur inconnue'}`, 'Fermer', { duration: 5000 });
          }
        });
      } else {
        console.log('[onSubmit] Adding new actif');
        this.actifService.addActif(actif).subscribe({
          next: (newActif) => {
            console.log('[onSubmit] Actif added:', newActif);
            this.actifs = [newActif, ...this.actifs];
            this.filteredActifs = [...this.actifs];
            this.showAddActifModal = false;
            this.actifForm.reset();
            this.calculateStats();
            this.updatePaginatedActifs();
            this.cdr.detectChanges();
            this.snackBar.open('Actif ajouté avec succès', 'Fermer', { duration: 5000 });
          },
          error: (err: HttpErrorResponse) => {
            console.error('[onSubmit] Add error:', err.status, err.message, err.error);
            this.snackBar.open(`Erreur lors de l'ajout: ${err.message || err.error || 'Erreur inconnue'}`, 'Fermer', { duration: 5000 });
          }
        });
      }
    } else {
      console.error('[onSubmit] Form is invalid');
      Object.keys(this.actifForm.controls).forEach(key => {
        const control = this.actifForm.get(key);
        if (control?.invalid) {
          console.error(`[onSubmit] Field ${key} is invalid:`, control.errors);
        }
      });
      this.snackBar.open('Veuillez remplir tous les champs obligatoires correctement', 'Fermer', { duration: 5000 });
    }
  }

  private async initializeBlockchain(): Promise<void> {
    try {
      this.isBlockchainReady = await this.blockchainService.initialize();
      this.cdr.detectChanges();
    } catch (error) {
      console.error('[initializeBlockchain] Error:', error);
      this.snackBar.open(
        'Erreur connexion blockchain: ' + (error instanceof Error ? error.message : 'Unknown error'),
        'Fermer',
        { duration: 5000 }
      );
    }
  }

  async onTokenize(actif: Actif): Promise<void> {
    if (this.isProcessing || !this.connectedAddress) {
      this.snackBar.open('Veuillez connecter votre wallet avant de tokeniser.', 'Fermer', { duration: 5000 });
      return;
    }
    if (!ethers.isAddress(this.connectedAddress)) {
      this.snackBar.open('Adresse de wallet invalide.', 'Fermer', { duration: 5000 });
      return;
    }
    if (!this.isBlockchainReady) {
      this.snackBar.open('La connexion à la blockchain n\'est pas prête.', 'Fermer', { duration: 5000 });
      return;
    }
    if (actif.statut === 'ATO') {
      this.snackBar.open('Cet actif est déjà tokenisé', 'Fermer', { duration: 5000 });
      return;
    }
    const tokenizeAction = async () => {
      const totalUsdValue = actif.valUnitaire * actif.nbrUnite;
      if (!Number.isFinite(totalUsdValue) || totalUsdValue <= 0) {
        throw new Error('Valeur USD de l\'actif invalide');
      }
      let ethAmount: number;
      try {
        ethAmount = await firstValueFrom(this.currencyService.convertUsdToEth(totalUsdValue));
      } catch {
        throw new Error('Échec de la conversion USD/ETH');
      }
      const weiAmount = ethers.parseEther(ethAmount.toFixed(18)).toString();
      let walletBalance: string;
      try {
        walletBalance = await this.walletService.getBalance(this.connectedAddress!);
      } catch {
        throw new Error('Échec de la vérification du solde');
      }
      const walletBalanceEth = Number(walletBalance);
      if (walletBalanceEth < ethAmount) {
        throw new Error(`Solde insuffisant : ${walletBalanceEth} ETH disponible`);
      }
      let result: { transactionHash: string };
      try {
        result = await firstValueFrom(this.blockchainService.tokenizeAsset(actif.id, weiAmount));
      } catch {
        throw new Error('Échec de la tokenisation');
      }
      const updateData: Actif = {
        id: actif.id,
        idPme: actif.idPme,
        idGarant: actif.idGarant,
        idType: actif.idType,
        nom: actif.nom,
        nbrUnite: actif.nbrUnite,
        valUnitaire: actif.valUnitaire,
        statut: 'ATO',
        dahCreation: actif.dahCreation,
        utilsCreation: actif.utilsCreation,
        peutEtreVisualise: actif.peutEtreVisualise,
        peutEtreModifie: actif.peutEtreModifie,
        peutEtreSupprime: actif.peutEtreSupprime,
        libelleStatut: 'Tokenisé',
        idSmartContract: actif.idSmartContract,
        description: actif.description,
        datAcquisition: actif.datAcquisition,
        localisation: actif.localisation,
        dahModification: new Date(),
        utilsModification: 'System',
        pmeNavigation: actif.pmeNavigation,
        garantNavigation: actif.garantNavigation,
        typeNavigation: actif.typeNavigation,
        statutNavigation: actif.statutNavigation,
        smartContractNavigation: actif.smartContractNavigation
      };
      try {
        await firstValueFrom(this.actifService.updateActif(updateData));
      } catch {
        throw new Error('Échec de la mise à jour de l\'actif');
      }
      return { transactionHash: result.transactionHash, updatedActif: { ...updateData, idSmartContract: environment.contractAddress } };
    };
    const dialogRef = this.dialog.open(TokenizeConfirmationComponent, {
      width: '500px',
      data: { actifName: actif.nom, tokenizeAction }
    });
    this.isProcessing = true;
    try {
      const dialogResult = await firstValueFrom(dialogRef.afterClosed());
      if (dialogResult && dialogResult.confirmed) {
        const { transactionHash, updatedActif } = dialogResult.result;
        const index = this.actifs.findIndex(a => a.id === actif.id);
        if (index !== -1) {
          this.actifs[index] = updatedActif;
          this.filteredActifs = [...this.actifs];
          this.calculateStats();
          this.updatePaginatedActifs();
          this.cdr.detectChanges();
        }
        this.snackBar.open(`Tokenisation réussie ! TX: ${transactionHash}`, 'Fermer', { duration: 5000 });
      } else {
        this.snackBar.open('Tokenisation annulée', 'Fermer', { duration: 5000 });
      }
    } catch (error) {
      console.error('[onTokenize] Error during tokenization:', error);
      this.snackBar.open(
        error instanceof Error ? `Échec : ${error.message}` : 'Échec : Erreur technique',
        'Fermer',
        { duration: 5000 }
      );
    } finally {
      this.isProcessing = false;
      this.cdr.detectChanges();
    }
  }

  async getGasPrice(): Promise<bigint> {
    return BigInt(20000000000); // Fixed gas price of 20 Gwei
  }

  async viewAssetDetails(assetId: number): Promise<void> {
    try {
      const response = await firstValueFrom(this.blockchainService.getAssetDetails(assetId));
      const tokenAmount = this.extractValue(response.tokenAmount);
      const id = this.extractValue(response.id);
      const message = `
        Détails de l'actif #${id}
        Valeur: ${response.valueInEth} ETH
        Propriétaire: ${this.formatAddress(response.owner)}
        Statut: ${response.isTokenized ? 'Tokenisé' : 'Non tokenisé'}
        Tokens: ${tokenAmount}
        Détails techniques:
        - Pair: ${response.tokenAmount.isEven}
        - Signe: ${response.tokenAmount.sign}
      `;
      this.snackBar.open(message, 'Fermer', { duration: 7000 });
    } catch (error) {
      console.error('[viewAssetDetails] Error:', error);
      this.snackBar.open(
        `Erreur: ${error instanceof Error ? error.message : 'Inconnue'}`,
        'Fermer',
        { duration: 5000 }
      );
    }
  }

  private formatAddress(address: string): string {
    return address.startsWith('0x')
      ? `${address.substring(0, 6)}...${address.substring(address.length - 4)}`
      : address;
  }

  private extractValue(obj: any): string {
    if (obj?._hex) return BigInt(obj._hex).toString();
    if (obj?.value !== undefined) return obj.value.toString();
    for (const key in obj) {
      if (typeof obj[key] === 'number') {
        return obj[key].toString();
      }
    }
    return '0';
  }
}