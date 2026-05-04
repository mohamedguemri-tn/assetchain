import { Component, OnInit, OnDestroy, ChangeDetectorRef } from '@angular/core';
import { FormBuilder, FormGroup, Validators, FormControl, ReactiveFormsModule, FormsModule } from '@angular/forms';
import { MatSnackBar } from '@angular/material/snack-bar';
import { Actif } from '../../../../models/actif.model';
import { STAT_TRANST_ACTIF } from '../../../../app.constants';
import { Statut } from '../../../../models/statut.model';
import { ActifService } from '../../../../services/actif/actif.service';
import { StatutService } from '../../../../services/parmt-stat/statut.service';
import { WalletService } from '../../../../services/wallet/wallet.service';
import { PretService } from '../../../../services/pret/transactif.service';
import { BlockchainService } from '../../../../services/blockchain/blockchain.service';
import { FormatNumberPipe } from '../FormatNumberPipe';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { firstValueFrom, Subscription, interval, Subject } from 'rxjs';
import { HttpErrorResponse } from '@angular/common/http';
import { Loan, LoanService } from '../../../../services/loan/loan.service';
import { TransactionActif } from '../../../../models/transaction-actif.model';
import { CurrencyService } from '../../../../services/currency.service';
import { ethers } from 'ethers';

@Component({
  selector: 'app-pret',
  templateUrl: './pret.component.html',
  standalone: true,
  imports: [CommonModule, RouterModule, ReactiveFormsModule, FormsModule, FormatNumberPipe],
})
export class PretComponent implements OnInit, OnDestroy {
  prets: TransactionActif[] = [];
  filteredPrets: TransactionActif[] = [];
  connectedAddress: string | null = null;
  tokenizedAssets: Actif[] = [];
  statuts: Statut[] = [];
  walletBalance: string = '0';
  contractBalance: string = '0';
  tokenBalance: number = 0;
  isLoading = false;

  showLoanRequestModal = false;
  showRepaymentModa = false;
  showHistoryModal = false;
  selectedPret: TransactionActif | null = null;
  repaymentHistory: any[] = []; // Utilisation de any[] pour correspondre à la structure de repayments

  loanForm: FormGroup;
  searchControl: FormControl;
  repaymentForm: FormGroup;

  activeLoansCount = 0;
  totalLoanAmount = 0;
  defaultRate = 2.5;
  loanGrowthRate = 8.3;
  averageInterestRate = 7.2;

  private updateInterval?: Subscription;
  private refreshSubject = new Subject<void>();
  private repaymentCounter: number = 0;

  constructor(
    private fb: FormBuilder,
    private pretService: PretService,
    private actifService: ActifService,
    private statutService: StatutService,
    private walletService: WalletService,
    private blockchainService: BlockchainService,
    private loanService: LoanService,
    private snackBar: MatSnackBar,
    private currencyService: CurrencyService,
    private cdr: ChangeDetectorRef
  ) {
    this.searchControl = new FormControl({ value: '', disabled: this.isLoading });

    this.loanForm = this.fb.group({
      amount: [{ value: 0, disabled: this.isLoading }, [Validators.required, Validators.min(1)]],
      duration: [{ value: 6, disabled: this.isLoading }, [Validators.required, Validators.min(1), Validators.max(36)]],
      interestRate: [{ value: 5, disabled: this.isLoading }, [Validators.required, Validators.min(1), Validators.max(20)]],
      collateral: [{ value: null, disabled: this.isLoading }, Validators.required],
    });

    this.repaymentForm = this.fb.group({
      amount: [{ value: 0, disabled: this.isLoading }, [Validators.required, Validators.min(0)]],
    });
  }

  private updateFormStates(): void {
    const action = this.isLoading ? 'disable' : 'enable';
    this.loanForm[action]();
    this.searchControl[action]();
    this.repaymentForm[action]();
  }

  async ngOnInit(): Promise<void> {
    this.isLoading = true;
    this.updateFormStates();
    try {
      await this.loadData();
      await this.connectWallet();
      this.loadStatuts();
      this.startBalanceUpdates();
      this.pollLoanUpdates();
      this.setupRefreshListener();
      this.pretService.pretStatusUpdated$.subscribe(pretId => {
        console.log(`Pret ${pretId} status updated, refreshing prets`);
        this.refreshLoanData();
      });
      await this.initializeRepaymentCounter();
    } catch (error) {
      this.snackBar.open('Erreur lors de l\'initialisation', 'Fermer', { duration: 5000 });
      console.error(error);
    } finally {
      this.isLoading = false;
      this.updateFormStates();
    }
  }

  async initializeRepaymentCounter(): Promise<void> {
    try {
      let maxId = 0;
      const maxAttempts = 1000;
      for (let i = 1; i <= maxAttempts; i++) {
        try {
          const repayment = await firstValueFrom(this.blockchainService.getRepayment(i));
          console.log(`[RepaymentCounter] ID ${i}:`, repayment);
          if (repayment && repayment.isPaid) {
            maxId = i;
          } else {
            console.log(`[RepaymentCounter] ID ${i} is unpaid or not found, stopping search`);
            break;
          }
        } catch (error) {
          console.log(`[RepaymentCounter] ID ${i} error:`, error);
          break;
        }
      }
      this.repaymentCounter = maxId;
      console.log(`[RepaymentCounter] Initialized repaymentCounter to ${this.repaymentCounter}`);
    } catch (error) {
      console.error('[RepaymentCounter] Error initializing repaymentCounter:', error);
      this.repaymentCounter = 0;
    }
  }

  ngOnDestroy(): void {
    this.updateInterval?.unsubscribe();
  }

  async loadData(): Promise<void> {
    try {
      const [prets, loans] = await Promise.all([
        firstValueFrom(this.pretService.getAllPrets()),
        firstValueFrom(this.loanService.getLoans())
      ]);

      this.prets = prets.map(pret => {
        const loanMatch = loans.find(loan => loan.id === `LN-${pret.id}`);
        if (loanMatch) {
          const updatedPret = { ...pret };
          this.syncLoanStatus(updatedPret, loanMatch);
          return updatedPret;
        }
        return pret;
      });

      this.filteredPrets = [...this.prets];
      this.tokenizedAssets = await firstValueFrom(this.actifService.getAllActif());
      this.calculateStats();
    } catch (error) {
      console.error('Erreur lors du chargement des données:', error);
      this.snackBar.open('Erreur lors du chargement des données', 'Fermer', { duration: 5000 });
    }
  }

  private mapLoanStatusToPretType(status: string): string {
    switch (status) {
      case 'PENDING': return 'DEMANDE_PRET';
      case 'ACCEPTED': return 'PRET_ACTIF';
      case 'REFUSED': return 'PRET_REJETE';
      case 'CLOSED': return 'PRET_REMBOURSE';
      default: return 'DEMANDE_PRET';
    }
  }

  private syncLoanStatus(pret: TransactionActif, loan: Loan): void {
    const details = this.getLoanDetails(pret);
    details.isFunded = loan.status === 'ACCEPTED';
    details.isWithdrawn = loan.repayments?.some(r => r.isWithdrawn) || details.isWithdrawn || false;
    details.statut = loan.status === 'ACCEPTED' ? 'APPROUVE' : details.statut || 'EN_ATTENTE';
    pret.description = JSON.stringify(details);
    pret.typeTransaction = this.mapLoanStatusToPretType(loan.status);
    pret.libTypeTransaction = this.getStatusLabel(pret.typeTransaction);
  }

  async connectWallet(): Promise<void> {
    try {
      this.connectedAddress = await this.walletService.connectWallet();
      if (this.connectedAddress) {
        await this.updateBalances();
      }
    } catch (error) {
      this.snackBar.open('Erreur de connexion au wallet', 'Fermer', { duration: 5000 });
      console.error(error);
    }
  }

  async updateBalances(): Promise<void> {
    if (!this.connectedAddress) return;
    try {
      const [walletBalance, contractBalance, tokenBalance] = await Promise.all([
        this.walletService.getBalance(this.connectedAddress),
        firstValueFrom(this.blockchainService.getContractBalance()),
        firstValueFrom(this.blockchainService.getTokenBalance(this.connectedAddress))
      ]);
      this.walletBalance = walletBalance;
      this.contractBalance = ethers.formatEther(contractBalance.balanceInWei);
      this.tokenBalance = Number(tokenBalance.balance);
      this.cdr.detectChanges();
    } catch (error) {
      console.error('Erreur mise à jour soldes:', error);
    }
  }

  startBalanceUpdates(): void {
  
    // Créer un nouveau intervalle (mise à jour toutes les 5 secondes)
    this.updateInterval = interval(3000).subscribe(async () => {
      await this.updateBalances();
    });

    console.log('Mise à jour automatique des soldes démarrée');
  }

  calculateStats(): void {
    this.activeLoansCount = this.prets.filter((p) => p.typeTransaction === 'PRET_ACTIF').length;
    this.totalLoanAmount = this.prets.reduce((sum, pret) => sum + (pret.montant || 0), 0);
    if (this.prets.length > 0) {
      this.averageInterestRate =
        this.prets.reduce((sum, pret) => sum + (this.getLoanDetails(pret).taux || 0), 0) /
        this.prets.length;
    }
  }

  filterPrets(): void {
    const query = this.searchControl.value?.toLowerCase() || '';
    if (!query) {
      this.filteredPrets = [...this.prets];
      return;
    }
    this.filteredPrets = this.prets.filter(
      (pret) =>
        pret.id?.toString().includes(query) ||
        pret.montant?.toString().includes(query) ||
        this.getStatusLabel(pret.typeTransaction).toLowerCase().includes(query)
    );
  }

  getLoanDetails(pret: TransactionActif): any {
    if (!pret) return {};
    try {
      const details = JSON.parse(pret.description || '{}');
      const repaidAmount = details.repaidAmount || 0;
      const totalAmount = pret.montant || 0;
      return {
        ...details,
        duree: details.duree || 0,
        taux: details.taux || 0,
        amountInEth: details.amountInEth || 0,
        isFunded: details.isFunded || false,
        isWithdrawn: details.isWithdrawn || false,
        repaidAmount: repaidAmount,
        statut: details.statut || 'PENDING',
        isFullyRepaid: repaidAmount >= totalAmount
      };
    } catch (error) {
      console.error('Erreur lors du parsing de description:', error, pret.description);
      return { duree: 0, taux: 0, isFunded: false, isWithdrawn: false, repaidAmount: 0, statut: 'PENDING', isFullyRepaid: false };
    }
  }

  getStatusLabel(status: string | undefined): string {
    if (!status) return 'N/A';
    const statut = this.statuts.find((s) => s.code === status);
    return statut?.libelle || status;
  }

  getStatusClass(status: string | undefined): string {
    if (!status) return 'bg-gray-100 text-gray-800';
    switch (status) {
      case 'PRET_ACTIF': return 'bg-blue-100 text-blue-800';
      case 'DEMANDE_PRET': return 'bg-yellow-100 text-yellow-800';
      case 'PRET_REMBOURSE': return 'bg-green-100 text-green-800';
      case 'PRET_REJETE': return 'bg-red-100 text-red-800';
      default: return 'bg-gray-100 text-gray-800';
    }
  }

  editLoan(pret: TransactionActif): void {
    if (pret.typeTransaction !== 'DEMANDE_PRET') {
      this.snackBar.open('Seul un prêt en attente peut être modifié.', 'Fermer', { duration: 5000 });
      return;
    }
    this.resetForm();
    const details = this.getLoanDetails(pret);
    if (!this.loanForm.contains('id')) {
      this.loanForm.addControl('id', this.fb.control(null));
    }
    this.loanForm.patchValue({
      id: pret.id,
      amount: pret.montant,
      duration: details.duree,
      interestRate: details.taux,
      collateral: details.garanties?.[0] || pret.idActif || null,
    });
    this.showLoanRequestModal = true;
  }

  resetForm(): void {
    this.loanForm.reset({
      amount: 0,
      duration: 6,
      interestRate: 5,
      collateral: null,
    });
    if (this.loanForm.contains('id')) {
      this.loanForm.removeControl('id');
    }
  }

  async requestLoan(): Promise<void> {
    this.loanForm.markAllAsTouched();
    if (this.loanForm.invalid) {
      this.snackBar.open('Veuillez remplir tous les champs correctement', 'Fermer', { duration: 5000 });
      return;
    }

    if (!this.connectedAddress) {
      this.snackBar.open('Veuillez connecter votre wallet', 'Fermer', { duration: 5000 });
      return;
    }

    const formData = this.loanForm.value;
    const selectedActif = this.tokenizedAssets.find(a => String(a.id) === String(formData.collateral));
    if (!selectedActif) {
      this.snackBar.open('L\'actif sélectionné n\'a pas été trouvé', 'Fermer', { duration: 5000 });
      return;
    }

    if (formData.amount > selectedActif.valUnitaire) {
      this.snackBar.open(
        `Le montant demandé (${formData.amount} $) dépasse la valeur de l'actif de garantie (${selectedActif.valUnitaire} $).`,
        'Fermer',
        { 
        duration: 5000,
        panelClass: ['error-snackbar'] // This applies the 'error-snackbar' class to the snackbar container
       }

      );
      return;
    }

    this.isLoading = true;
    this.updateFormStates();
    try {
      const ethAmount = await firstValueFrom(this.currencyService.convertUsdToEth(formData.amount));
      const weiAmount = ethers.parseEther(ethAmount.toString());

      const newPret = await firstValueFrom(
        this.pretService.createPret({
          montant: formData.amount,
          dureeMois: formData.duration,
          taux: formData.interestRate,
          idActif: formData.collateral,
          garantiesIds: [formData.collateral],
          emetteurWallet: this.connectedAddress || '',
        })
      );

      if (newPret) {
        newPret.description = JSON.stringify({
          duree: formData.duration,
          taux: formData.interestRate,
          garanties: [formData.collateral],
          amountInEth: ethAmount,
          isFunded: false,
          isWithdrawn: false,
          repaidAmount: 0,
          statut: 'PENDING',
        });

        const existingPretIndex = this.prets.findIndex(p => p.id === newPret.id);
        if (existingPretIndex === -1) {
          this.prets.push(newPret);
        } else {
          this.prets[existingPretIndex] = newPret;
        }

        this.filteredPrets = [...this.prets];
        this.calculateStats();

        const dueDate = new Date();
        dueDate.setMonth(dueDate.getMonth() + formData.duration);
        const loan: Loan = {
          id: `LN-${newPret.id}`,
          borrower: {
            id: `B-${newPret.id}`,
            name: selectedActif.nom || `PME-${newPret.id}`,
            type: 'MA_PME',
            avatar: `https://ui-avatars.com/api/?name=${selectedActif.nom || `PME-${newPret.id}`}`,
          },
          amount: formData.amount,
          interestRate: formData.interestRate,
          dueDate: dueDate,
          status: 'PENDING',
          description: `Prêt garanti par ${selectedActif.nom}`,
          repayments: [],
        };

        const existingLoan = await firstValueFrom(this.loanService.getLoanById(loan.id));
        if (!existingLoan) {
          await firstValueFrom(this.loanService.addLoan(loan));
        }

        this.showLoanRequestModal = false;
        this.resetForm();
        this.snackBar.open('Demande de prêt créée avec succès', 'Fermer', { duration: 3000 });
      }
    } catch (error) {
      console.error('Detailed error during loan creation:', error);
      let errorMessage = 'Erreur lors de la création du prêt';
      if (error instanceof HttpErrorResponse) {
        errorMessage += `: ${error.status} - ${error.message}`;
      } else if (error instanceof Error) {
        errorMessage += `: ${error.message}`;
      }
      this.snackBar.open(errorMessage, 'Fermer', { duration: 5000 });
    } finally {
      this.isLoading = false;
      this.updateFormStates();
    }
  }

  showRepaymentHistory(pret: TransactionActif): void {
    this.selectedPret = pret;
    const details = JSON.parse(pret.description || '{}');
    this.repaymentHistory = details.repayments || [];
    console.log('[showRepaymentHistory] Repayment history for pret', pret.id, ':', this.repaymentHistory); // Débogage
    this.showHistoryModal = true;
  }

  async processRepayment(): Promise<void> {
    if (!this.selectedPret || !this.selectedPret.id) {
      console.error('[Repayment] selectedPret is null or missing id:', this.selectedPret);
      this.snackBar.open('Aucun prêt sélectionné', 'Fermer', { duration: 5000 });
      return;
    }

    if (this.repaymentForm.invalid) {
      console.error('[Repayment] Invalid form:', this.repaymentForm.value, this.repaymentForm.errors);
      this.snackBar.open('Formulaire de remboursement invalide', 'Fermer', { duration: 5000 });
      return;
    }

    const repaymentAmount = this.repaymentForm.value.amount;
    const remainingAmount = this.getRemainingAmount(this.selectedPret);
    if (repaymentAmount > remainingAmount) {
      console.error('[Repayment] Repayment amount exceeds remaining:', { repaymentAmount, remainingAmount });
      this.snackBar.open('Le montant dépasse le solde restant', 'Fermer', { duration: 5000 });
      return;
    }

    if (!this.connectedAddress || !ethers.isAddress(this.connectedAddress)) {
      console.error('[Repayment] Invalid or missing connectedAddress:', this.connectedAddress);
      this.snackBar.open('Veuillez connecter un wallet valide', 'Fermer', { duration: 5000 });
      return;
    }

    const pretInList = this.prets.find(p => p.id === this.selectedPret?.id);
    if (!pretInList) {
      console.error('[Repayment] selectedPret not found in prets:', this.selectedPret.id);
      this.snackBar.open('Prêt sélectionné non trouvé dans la liste', 'Fermer', { duration: 5000 });
      return;
    }

    this.isLoading = true;
    this.updateFormStates();
    let txHash: string = 'unknown';

    try {
      const loanId = `LN-${this.selectedPret.id}`;
      console.log(`[Repayment] Processing repayment for loanId: ${loanId}, pretId: ${this.selectedPret.id}`);

      // Fetch pretId
      let pretId: number;
      try {
        pretId = await firstValueFrom(this.loanService.getPretIdFromLoanId(loanId));
        console.log(`[Repayment] Retrieved pretId: ${pretId}`);
        if (!pretId || pretId <= 0) {
          throw new Error('ID du prêt invalide');
        }
      } catch (error) {
        console.error('[Repayment] Error fetching pretId:', error);
        throw new Error('Impossible de récupérer l\'ID du prêt');
      }

      // Verify loan exists
      let loan: Loan | undefined;
      try {
        loan = await firstValueFrom(this.loanService.getLoanById(loanId));
        if (!loan) {
          console.error('[Repayment] Loan not found for loanId:', loanId);
          throw new Error('Prêt non trouvé dans le système');
        }
        console.log(`[Repayment] Retrieved loan:`, loan);
      } catch (error) {
        console.error('[Repayment] Error fetching loan:', error);
        throw new Error('Erreur lors de la récupération du prêt');
      }

      // Generate repaymentId
      let repaymentId: number;
      try {
        repaymentId = await this.generateRepaymentId();
        console.log(`[Repayment] Generated repaymentId: ${repaymentId}`);
      } catch (error) {
        console.error('[Repayment] Error generating repaymentId:', error);
        throw new Error('Échec de la génération de l\'ID de remboursement');
      }

      // Convert USD to ETH
      let ethAmount: number;
      try {
        ethAmount = await firstValueFrom(this.currencyService.convertUsdToEth(repaymentAmount));
        console.log(`[Repayment] Converted ${repaymentAmount} USD to ${ethAmount} ETH`);
      } catch (error) {
        console.error('[Repayment] Error converting USD to ETH:', error);
        throw new Error('Échec de la conversion USD/ETH');
      }
      const roundedEthAmount = Number.isFinite(ethAmount) ? Number(ethAmount.toFixed(18)) : 0;
      if (roundedEthAmount <= 0) {
        console.error('[Repayment] Invalid ETH amount:', roundedEthAmount);
        throw new Error('Montant de remboursement invalide après conversion');
      }

      // Check wallet balance
      const weiAmount = ethers.parseEther(roundedEthAmount.toString());
      const currentBalanceWei = ethers.parseEther(this.walletBalance);
      const estimatedGasPrice = ethers.parseUnits('20', 'gwei');
      const estimatedGasLimit = BigInt(300000);
      const estimatedGasCost = estimatedGasPrice * estimatedGasLimit;
      const totalCostWei = weiAmount + estimatedGasCost;
      console.log(`[Repayment] Balance check: Wallet=${this.walletBalance} ETH, Required=${ethers.formatEther(totalCostWei)} ETH`);

      if (currentBalanceWei < totalCostWei) {
        console.error('[Repayment] Insufficient balance:', { walletBalance: this.walletBalance, required: ethers.formatEther(totalCostWei) });
        throw new Error(`Solde insuffisant : ${this.walletBalance} ETH disponible, ${ethers.formatEther(totalCostWei)} ETH requis`);
      }

      // Execute blockchain repayment
      let response: { txHash?: string; transactionHash?: string };
      try {
        console.log(`[Repayment] Sending to backend: { LoanId: ${pretId}, RepaymentId: ${repaymentId}, EthAmount: ${roundedEthAmount} }`);
        response = await firstValueFrom(
          this.blockchainService.repayLoan(pretId, repaymentId, roundedEthAmount.toString())
        );
        console.log(`[Repayment] Backend response:`, response);

        // Verify transaction receipt
        try {
          const provider = new ethers.JsonRpcProvider('http://127.0.0.1:7545');
          const txReceipt = await provider.getTransactionReceipt(response.txHash || response.transactionHash || '');
          if (txReceipt && txReceipt.status === 1) {
            console.log(`[Repayment] Transaction confirmed:`, txReceipt);
          } else {
            console.warn('[Repayment] Transaction failed or not found:', txReceipt);
          }
        } catch (receiptError) {
          console.error('[Repayment] Error fetching transaction receipt:', receiptError);
        }
      } catch (error: any) {
        console.error('[Repayment] Blockchain repayLoan error:', error);
        console.error('[Repayment] Error details:', {
          message: error.message,
          reason: error.reason,
          code: error.code,
          data: error.data
        });
        throw new Error(`Échec de la transaction blockchain: ${error.message || 'Erreur inconnue'}`);
      }

      // Normalize transaction hash
      txHash = response.txHash || response.transactionHash || 'unknown';
      if (txHash === 'unknown') {
        console.warn('[Repayment] Transaction hash missing in response:', response);
      }

      // Show success message
      this.snackBar.open(`Remboursement de ${repaymentAmount} $ effectué avec succès (Tx: ${txHash})`, 'Fermer', { duration: 3000 });

      // Create repayment record
      let updatedPret: TransactionActif | null = null;
      try {
        updatedPret = await firstValueFrom(
          this.pretService.createRemboursement(this.selectedPret.id, repaymentAmount)
        );
        console.log(`[Repayment] Updated pret with repayment:`, updatedPret);
      } catch (error) {
        console.error('[Repayment] Error creating repayment record:', error);
        this.snackBar.open('Échec de la mise à jour locale du remboursement', 'Fermer', { duration: 5000 });
      }

      // Update pret in UI
      const index = this.prets.findIndex((p) => p.id === this.selectedPret?.id);
      if (index !== -1 && updatedPret) {
        try {
          this.prets[index] = updatedPret;
          if (this.getRemainingAmount(this.prets[index]) <= 0) {
            this.prets[index].typeTransaction = 'PRET_REMBOURSE';
            try {
              await firstValueFrom(this.loanService.updateLoanStatus(`LN-${this.prets[index].id}`, 'CLOSED'));
              console.log(`[Repayment] Updated loan status to CLOSED for loanId: LN-${this.prets[index].id}`);
            } catch (error) {
              console.error('[Repayment] Error updating loan status:', error);
              this.snackBar.open('Échec de la mise à jour du statut du prêt', 'Fermer', { duration: 5000 });
            }
          }
          this.filteredPrets = [...this.prets];
        } catch (error) {
          console.error('[Repayment] Error updating pret details:', error);
          this.snackBar.open('Échec de la mise à jour de l\'interface', 'Fermer', { duration: 5000 });
        }
      } else {
        console.warn('[Repayment] Pret not found in prets array:', this.selectedPret?.id);
        this.snackBar.open('Prêt non trouvé dans la liste', 'Fermer', { duration: 5000 });
      }

      try {
        const loan = await firstValueFrom(this.loanService.getLoanById(loanId));
        if (loan) {
          loan.repayments = loan.repayments || [];
          loan.repayments.push({
            amount: repaymentAmount,
            date: new Date(),
            status: 'PAID',
            isWithdrawn: false,
          });
          await firstValueFrom(this.loanService.updateLoan(loan));
          console.log(`[Repayment] Updated loan with new repayment:`, loan);
        } else {
          console.warn('[Repayment] Loan not found for loanId:', loanId);
          this.snackBar.open('Prêt non trouvé pour mise à jour', 'Fermer', { duration: 5000 });
        }
      } catch (error) {
        console.error('[Repayment] Error updating loan in loanService:', error);
        this.snackBar.open('Échec de la mise à jour des données du prêt', 'Fermer', { duration: 5000 });
      }

      // Update balances and stats
      try {
        await this.updateBalances();
        this.calculateStats();
      } catch (error) {
        console.error('[Repayment] Error updating balances or stats:', error);
        this.snackBar.open('Échec de la mise à jour des soldes', 'Fermer', { duration: 5000 });
      }

      // Rafraîchir les données des prêts pour refléter les changements
      await this.refreshLoanData();

      // Finalize UI
      this.showRepaymentModa = false;
      this.selectedPret = null;
    } catch (error) {
      console.error('[Repayment] Global error:', error);
      this.snackBar.open(`Erreur lors du remboursement: ${error instanceof Error ? error.message : 'Erreur inconnue'}`, 'Fermer', { duration: 5000 });
    } finally {
      this.isLoading = false;
      this.updateFormStates();
      this.cdr.detectChanges();
    }
  }

  async generateRepaymentId(): Promise<number> {
    let attempts = 0;
    const maxAttempts = 1000;
    do {
      this.repaymentCounter++;
      const repaymentId = this.repaymentCounter;
      attempts++;
      console.log(`[Repayment] Attempt ${attempts}: Trying repaymentId ${repaymentId}`);
      try {
        const existingRepayment = await firstValueFrom(this.blockchainService.getRepayment(repaymentId));
        console.log(`[Repayment] Repayment ID ${repaymentId} response:`, existingRepayment);
        if (existingRepayment?.isPaid) {
          console.log(`[Repayment] Repayment ID ${repaymentId} already used`);
          continue;
        }
        return repaymentId;
      } catch (error) {
        console.log(`[Repayment] Repayment ID ${repaymentId} not found, assuming available:`, error);
        return repaymentId;
      }
    } while (attempts < maxAttempts);

    console.error('[Repayment] Max attempts reached for repaymentId');
    throw new Error('Impossible de trouver un repaymentId disponible');
  }

  getRemainingAmount(pret: TransactionActif): number {
    const details = this.getLoanDetails(pret);
    console.log('[getRemainingAmount] Pret', pret.id, 'montant:', pret.montant, 'repaidAmount:', details.repaidAmount); // Débogage
    return (pret.montant || 0) - (details.repaidAmount || 0);
  }

  canRepayLoan(pret: TransactionActif): boolean {
    const details = this.getLoanDetails(pret);
    const isEligible = pret.typeTransaction === 'PRET_ACTIF' && details.isFunded && details.isWithdrawn && !details.isFullyRepaid;
    console.log(`[canRepayLoan] Pret ${pret.id}: Eligible=${isEligible}, Details=`, details);
    return isEligible;
  }

  private loadStatuts(): void {
    this.statutService.getStatutsbyobj(STAT_TRANST_ACTIF).subscribe({
      next: (statuts) => {
        this.statuts = statuts;
      },
      error: (err: HttpErrorResponse) => {
        console.error('Erreur lors du chargement des statuts:', err.message);
        this.snackBar.open('Erreur lors du chargement des statuts', 'Fermer', { duration: 5000 });
      },
    });
  }

  deletePret(pret: TransactionActif): void {
    if (pret.typeTransaction !== 'DEMANDE_PRET') {
      this.snackBar.open('Seul un prêt en attente peut être supprimé.', 'Fermer', { duration: 5000 });
      return;
    }
    if (confirm('Êtes-vous sûr de vouloir supprimer ce prêt ?')) {
      this.isLoading = true;
      this.pretService.deletePret(pret.id).subscribe({
        next: () => {
          this.prets = this.prets.filter((p) => p.id !== pret.id);
          this.filteredPrets = this.filteredPrets.filter((p) => p.id !== pret.id);
          this.calculateStats();
          this.snackBar.open('Prêt supprimé avec succès', 'Fermer', { duration: 3000 });
        },
        error: (err) => {
          this.snackBar.open('Erreur lors de la suppression', 'Fermer', { duration: 5000 });
          console.error(err);
        },
        complete: () => {
          this.isLoading = false;
        },
      });
    }
  }

  getMontantTotal(): number {
    return this.prets
      .filter((pret) => pret.typeTransaction !== 'REMBOURSEMENT')
      .reduce((sum, pret) => sum + (pret.montant || 0), 0);
  }

  getPretEnAttente(): number {
    return this.prets.filter((pret) => pret.typeTransaction === 'DEMANDE_PRET').length;
  }

  openPretForm(): void {
    this.resetForm();
    this.showLoanRequestModal = true;
  }

  isWithdrawable(pret: TransactionActif): boolean {
    const details = this.getLoanDetails(pret);
    const isEligible = pret.typeTransaction === 'PRET_ACTIF' &&
      details.isFunded &&
      !details.isWithdrawn &&
      (details.repaidAmount || 0) === 0; // Ajout de la vérification
    console.log(`[isWithdrawable] Pret ${pret.id}: Eligible=${isEligible}, Details=`, details);
    return isEligible;
  }

  async withdrawFunds(pret: TransactionActif): Promise<void> {
    if (!this.connectedAddress) {
      this.snackBar.open('Connectez votre wallet', 'Fermer', { duration: 5000 });
      return;
    }

    if (!this.isWithdrawable(pret)) {
      this.snackBar.open('Le prêt n\'est pas encore disponible pour retrait.', 'Fermer', { duration: 5000 });
      return;
    }

    this.isLoading = true;
    this.updateFormStates();
    try {
      const loanId = `LN-${pret.id}`;
      const pretId = await firstValueFrom(this.loanService.getPretIdFromLoanId(loanId));
      const loan = await firstValueFrom(this.loanService.getLoanById(loanId));

      if (!loan || loan.status !== 'ACCEPTED') {
        throw new Error('Prêt non approuvé');
      }

      const ethAmount = await firstValueFrom(this.currencyService.convertUsdToEth(pret.montant));
      const roundedEthAmount = Number(ethAmount.toFixed(18));
      console.log(`[Withdraw] Pret ID: ${pret.id}, pretId: ${pretId}, montant: ${pret.montant} USD, ethAmount: ${roundedEthAmount} ETH`);

      const weiAmount = ethers.parseEther(roundedEthAmount.toString());
      console.log(`[Withdraw] weiAmount: ${weiAmount.toString()} Wei`);

      const contractBalance = await firstValueFrom(this.blockchainService.getContractBalance());
      const contractBalanceEth = parseFloat(ethers.formatEther(contractBalance.balanceInWei || '0'));
      console.log(`[Withdraw] Contract balance: ${contractBalanceEth} ETH, requested: ${roundedEthAmount} ETH`);

      if (contractBalanceEth < roundedEthAmount) {
        throw new Error(`Solde du contrat insuffisant : ${contractBalanceEth} ETH disponible, ${roundedEthAmount} ETH requis`);
      }

      console.log(`[Withdraw] Sending to backend: { pretId: ${pretId}, amount: ${weiAmount.toString()} }`);
      const response = await firstValueFrom(
        this.blockchainService.withdraw(roundedEthAmount.toString())
      );
      console.log(`[Withdraw] Backend response:`, response);

      const details = this.getLoanDetails(pret);
      details.isWithdrawn = true;
      pret.description = JSON.stringify(details);
      this.prets = this.prets.map(p => (p.id === pret.id ? pret : p));
      this.filteredPrets = [...this.prets];

      if (loan) {
        loan.repayments = loan.repayments || [];
        loan.repayments = loan.repayments.map(r => ({ ...r, isWithdrawn: r.isWithdrawn || false }));
        await firstValueFrom(this.loanService.updateLoan(loan));
      }

      await this.updateBalances();
      this.snackBar.open(`Retrait de ${roundedEthAmount} ETH effectué avec succès (Tx: ${response.transactionHash})`, 'Fermer', { duration: 3000 });
    } catch (error) {
      console.error('[Withdraw] Erreur lors du retrait:', error);
      let errorMessage = 'Erreur lors du retrait des fonds';
      if (error instanceof Error) {
        errorMessage += `: ${error.message}`;
      }
      this.snackBar.open(errorMessage, 'Fermer', { duration: 5000 });
    } finally {
      this.isLoading = false;
      this.updateFormStates();
    }
  }

  private async refreshLoanData(): Promise<void> {
    try {
      const updatedLoans = await firstValueFrom(this.loanService.getLoans());
      updatedLoans.forEach((loan) => {
        const pretIdMatch = loan.id.match(/LN-(\d+)/);
        if (pretIdMatch) {
          const pretId = parseInt(pretIdMatch[1], 10);
          const pretIndex = this.prets.findIndex(p => p.id === pretId);
          if (pretIndex !== -1) {
            const pret = this.prets[pretIndex];
            this.syncLoanStatus(pret, loan);
            this.prets[pretIndex] = pret;
            console.log(`[refreshLoanData] Updated pret ${pretId} with status ${pret.typeTransaction}`); // Débogage
          }
        }
      });
      this.filteredPrets = [...this.prets];
      this.calculateStats();
      this.cdr.detectChanges();
    } catch (err) {
      console.error('Erreur lors de la mise à jour des prêts:', err);
    }
  }

  private pollLoanUpdates(): void {
    if (this.updateInterval) this.updateInterval.unsubscribe();
    this.updateInterval = interval(5000).subscribe(() => {
      this.refreshLoanData().catch(err => {
        console.error('Erreur lors de la mise à jour des prêts:', err);
      });
    });
  }

  private setupRefreshListener(): void {
    this.refreshSubject.subscribe(() => {
      this.refreshLoanData().catch(err => {
        console.error('Erreur lors du rafraîchissement manuel:', err);
      });
    });
  }

  public triggerRefresh(): void {
    this.refreshSubject.next();
  }
}
