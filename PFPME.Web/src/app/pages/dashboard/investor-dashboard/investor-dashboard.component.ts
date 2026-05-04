import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { WalletService } from '../../../services/wallet/wallet.service';
import { BlockchainService } from '../../../services/blockchain/blockchain.service';
import { environment } from '../../../../environments/environment';
import { InvestmentService, Investment } from '../../../services/investment/investment.service';
import { LoanService, Loan } from '../../../services/loan/loan.service';
import { PretService } from '../../../services/pret/transactif.service';
import { DialogModule } from 'primeng/dialog';
import { TableModule } from 'primeng/table';
import { ButtonModule } from 'primeng/button';
import { InputTextModule } from 'primeng/inputtext';
import { InputNumberModule } from 'primeng/inputnumber';
import { CalendarModule } from 'primeng/calendar';
import { FormsModule, ReactiveFormsModule, FormBuilder, FormGroup, Validators } from '@angular/forms';
import { ToastModule } from 'primeng/toast';
import { MessageService } from 'primeng/api';
import { CurrencyService } from '../../../services/currency.service';
import { firstValueFrom } from 'rxjs';
import { ethers } from 'ethers';
import { MatSnackBar } from '@angular/material/snack-bar';
import { FormatNumberPipe } from '../../dashboard/pme-dashboard/FormatNumberPipe';

import { DashboardLayoutComponent } from '../../../components/layout/dashboard-layout.component';
import { StatCardComponent } from '../../../components/shared/stat-card/stat-card.component';
import { StatusBadgeComponent } from '../../../components/shared/status-badge/status-badge.component';

@Component({
  selector: 'app-investor-dashboard',
  standalone: true,
  imports: [
    CommonModule,
    TableModule,
    ButtonModule,
    DialogModule,
    InputTextModule,
    InputNumberModule,
    CalendarModule,
    FormsModule,
    ReactiveFormsModule,
    ToastModule,
    FormatNumberPipe,
    DashboardLayoutComponent,
    StatCardComponent,
    StatusBadgeComponent
  ],
  templateUrl: './investor-dashboard.component.html',
  providers: [
    BlockchainService,
    MessageService,
    { provide: 'CONTRACT_ADDRESS', useValue: environment.contractAddress },
    { provide: 'CONTRACT_ABI', useValue: environment.contractABI }
  ]
})
export class InvestorDashboardComponent implements OnInit {
  investments: Investment[] = [];
  loans: Loan[] = [];
  selectedLoan: Loan | null = null;
  displayInvestmentDialog: boolean = false;
  displayLoanDialog: boolean = false;
  displayLoanDetailsDialog: boolean = false;
  displayRepaymentsDialog: boolean = false;
  connectedAddress: string | null = null;
  isBlockchainReady = false;
  contractBalance: string = '0';
  walletBalance: string = '0';
  tokenBalance: number = 0;
  isLoading = false;

  investmentForm: FormGroup;
  loanForm: FormGroup;

  constructor(
    private walletService: WalletService,
    private blockchainService: BlockchainService,
    private investmentService: InvestmentService,
    private loanService: LoanService,
    private pretService: PretService,
    private messageService: MessageService,
    private cdr: ChangeDetectorRef,
    private fb: FormBuilder,
    private snackBar: MatSnackBar,
    private currencyService: CurrencyService
  ) {
    this.investmentForm = this.fb.group({
      id: [null],
      name: ['', Validators.required],
      amount: [0, [Validators.required, Validators.min(0)]],
      returns: [0, [Validators.required, Validators.min(0)]],
      description: [''],
      status: ['Pending'],
      date: [new Date()],
    });

    this.loanForm = this.fb.group({
      id: [null],
      borrower: this.fb.group({
        name: ['', Validators.required],
        type: ['', Validators.required],
        avatar: ['']
      }),
      amount: [0, [Validators.required, Validators.min(0)]],
      interestRate: [0, [Validators.required, Validators.min(0), Validators.max(100)]],
      dueDate: [new Date(), Validators.required],
      description: [''],
      status: ['Pending']
    });
  }

  async ngOnInit(): Promise<void> {
    try {
      await this.connectWallet();
      await this.initializeBlockchain();
      this.getInvestments();
      this.getLoans();
      this.startBalanceUpdates();
    } catch (error) {
      console.error('Initialization error:', error);
      this.messageService.add({
        severity: 'error',
        summary: 'Error',
        detail: 'Initialization error'
      });
    }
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
    setInterval(() => {
      this.updateBalances();
    }, 30000);
  }

  private async initializeBlockchain(): Promise<void> {
    try {
      this.isBlockchainReady = await this.blockchainService.initialize();
      if (this.isBlockchainReady) {
        
      }
    } catch (error) {
      console.error('Blockchain initialization error:', error);
      this.messageService.add({
        severity: 'error',
        summary: 'Error',
        detail: 'Blockchain connection error'
      });
    }
  }

  getInvestments(): void {
    this.investmentService.getInvestments().subscribe({
      next: (investments) => {
        this.investments = investments;
        this.cdr.detectChanges();
      },
      error: (error) => {
        this.handleError(error, 'Fetching investments');
      }
    });
  }

  getLoans(): void {
    this.loanService.getLoans().subscribe({
      next: (loans) => {
        this.loans = loans;
        this.cdr.detectChanges();
      },
      error: (error) => {
        this.handleError(error, 'Fetching loans');
      }
    });
  }

  async depositLoanAmount(loan: Loan): Promise<void> {
    if (!this.connectedAddress) {
      this.messageService.add({
        severity: 'error',
        summary: 'Error',
        detail: 'Please connect your wallet'
      });
      return;
    }

    this.isBlockchainReady = false;
    this.isLoading = true;

    try {
      const loanId = loan.id;
      const pretId = await firstValueFrom(this.loanService.getPretIdFromLoanId(loanId));
      if (isNaN(pretId)) {
        throw new Error('Invalid prêt ID mapping');
      }

      if (!loan.amount || loan.amount <= 0) {
        throw new Error('Invalid loan amount');
      }

      const amountInEth = await firstValueFrom(this.currencyService.convertUsdToEth(loan.amount));
      if (typeof amountInEth !== 'number' || isNaN(amountInEth) || amountInEth <= 0) {
        throw new Error('Currency conversion failed');
      }

      const amountInWei = ethers.parseEther(amountInEth.toString()).toString();
      const currentBalance = parseFloat(this.walletBalance);
      if (currentBalance < amountInEth) {
        throw new Error(`Insufficient balance: ${currentBalance} ETH available, ${amountInEth} ETH required`);
      }

      const response = await firstValueFrom(
        this.blockchainService.sendEthToContract(amountInWei)
      );
      if (!response?.txHash) {
        throw new Error('Invalid blockchain response');
      }

      await firstValueFrom(this.loanService.updateLoanStatus(loanId, 'ACCEPTED'));
      await firstValueFrom(this.pretService.approvePret(pretId, environment.contractAddress));

      const pret = await firstValueFrom(this.pretService.getPretById(pretId));
      if (pret) {
        const details = JSON.parse(pret.description || '{}');
        details.isFunded = true;
        details.isWithdrawn = false;
        pret.description = JSON.stringify(details);
      }

      this.messageService.add({
        severity: 'success',
        summary: 'Success',
        detail: `Deposit of ${amountInEth} ETH completed (TX: ${response.txHash})`
      });

      this.getLoans();
      await this.updateBalances();
    } catch (error: any) {
      console.error('Loan deposit error:', error);
      this.messageService.add({
        severity: 'error',
        summary: 'Error',
        detail: error.message || 'Loan deposit failed. Please try again.'
      });
    } finally {
      this.isBlockchainReady = true;
      this.isLoading = false;
    }
  }

  private handleError(error: any, context: string): void {
    console.error(`Error in ${context}:`, error);
    let errorMessage = 'An error occurred';

    if (error?.error?.message) errorMessage = error.error.message;
    else if (error?.message) errorMessage = error.message;
    else if (error?.reason) errorMessage = error.reason;

    this.messageService.add({
      severity: 'error',
      summary: 'Error',
      detail: `${context} failed: ${errorMessage}`
    });
  }

  getActiveLoans(): number {
    return this.loans.filter(loan => loan.status === 'ACCEPTED').length;
  }

  getPendingLoansCount(): number {
    return this.loans.filter(loan => loan.status === 'PENDING').length;
  }

  openInvestmentDialog(investment?: Investment) {
    if (investment) {
      this.investmentForm.patchValue(investment);
    } else {
      this.investmentForm.reset({
        id: Date.now(),
        name: '',
        amount: 0,
        returns: 0,
        description: '',
        status: 'Pending',
        date: new Date()
      });
    }
    this.displayInvestmentDialog = true;
  }

  openLoanDialog(loan?: Loan) {
    if (loan) {
      this.loanForm.patchValue(loan);
    } else {
      this.loanForm.reset({
        id: Date.now().toString(),
        borrower: {
          name: '',
          type: '',
          avatar: ''
        },
        amount: 0,
        interestRate: 0,
        dueDate: new Date(),
        description: '',
        status: 'Pending'
      });
    }
    this.displayLoanDialog = true;
  }

  saveInvestment() {
    if (this.investmentForm.invalid) {
      this.messageService.add({
        severity: 'error',
        summary: 'Erreur',
        detail: 'Veuillez remplir tous les champs requis'
      });
      return;
    }

    const investmentData = this.investmentForm.value;
    if (investmentData.id) {
      const index = this.investments.findIndex(i => i.id === investmentData.id);
      if (index !== -1) {
        this.investments[index] = investmentData as Investment;
      }
    } else {
      this.investments.push(investmentData as Investment);
    }
    this.displayInvestmentDialog = false;
    this.messageService.add({
      severity: 'success',
      summary: 'Succès',
      detail: `Investissement ${investmentData.id ? 'modifié' : 'ajouté'} avec succès`
    });
  }

  saveLoan() {
    if (this.loanForm.invalid) {
      this.messageService.add({
        severity: 'error',
        summary: 'Erreur',
        detail: 'Veuillez remplir tous les champs requis'
      });
      return;
    }

    const loanData = this.loanForm.value;
    if (loanData.id) {
      const index = this.loans.findIndex(l => l.id === loanData.id);
      if (index !== -1) {
        this.loans[index] = loanData as Loan;
      }
    } else {
      this.loans.push(loanData as Loan);
    }
    this.displayLoanDialog = false;
    this.messageService.add({
      severity: 'success',
      summary: 'Succès',
      detail: `Prêt ${loanData.id ? 'modifié' : 'ajouté'} avec succès`
    });
  }

  deleteInvestment(id: number): void {
    if (confirm('Are you sure you want to delete this investment?')) {
      this.investmentService.deleteInvestment(id).subscribe({
        next: () => {
          this.messageService.add({
            severity: 'success',
            summary: 'Success',
            detail: 'Investment deleted successfully'
          });
          this.getInvestments();
        },
        error: (error) => {
          console.error('Error deleting investment:', error);
          this.messageService.add({
            severity: 'error',
            summary: 'Error',
            detail: 'Error deleting investment'
          });
        }
      });
    }
  }

  getTotalInvested(): number {
    return this.investments.reduce((total, investment) => total + investment.amount, 0);
  }

  getTotalReturns(): number {
    return this.investments.reduce((total, investment) => total + investment.returns, 0);
  }

  getAverageROI(): number {
    if (this.investments.length === 0) return 0;
    const totalROI = this.investments.reduce((total, investment) => {
      return total + (investment.returns / investment.amount * 100);
    }, 0);
    return totalROI / this.investments.length;
  }

  getActiveInvestmentsCount(): number {
    return this.investments.filter(investment => investment.status === 'Active').length;
  }

  showLoanDetails(loan: Loan): void {
    this.selectedLoan = loan;
    this.displayLoanDetailsDialog = true;
  }

  showRepayments(loan: Loan): void {
    this.selectedLoan = loan;
    this.displayRepaymentsDialog = true;
  }

  async refuseLoan(loan: Loan): Promise<void> {
    try {
      const loanId = loan.id;
      const pretId = await firstValueFrom(this.loanService.getPretIdFromLoanId(loanId));
      if (isNaN(pretId)) {
        throw new Error('Invalid prêt ID mapping');
      }

      await firstValueFrom(this.loanService.updateLoanStatus(loanId, 'REFUSED'));

      const pret = await firstValueFrom(this.pretService.getPretById(pretId));
      if (pret) {
        pret.typeTransaction = 'PRET_REJETE';
        const details = JSON.parse(pret.description || '{}');
        details.statut = 'REJETE';
        pret.description = JSON.stringify(details);
        pret.libTypeTransaction = 'Prêt rejeté';
        await firstValueFrom(this.pretService.approvePret(pretId, environment.contractAddress));
      }

      this.messageService.add({
        severity: 'success',
        summary: 'Success',
        detail: 'Loan refused successfully'
      });
      this.getLoans();
    } catch (error) {
      console.error('Error refusing loan:', error);
      this.messageService.add({
        severity: 'error',
        summary: 'Error',
        detail: 'Error refusing loan'
      });
    }
  }

  async reopenLoan(loan: Loan): Promise<void> {
    try {
      const loanId = loan.id;
      const pretId = await firstValueFrom(this.loanService.getPretIdFromLoanId(loanId));
      if (isNaN(pretId)) {
        throw new Error('Invalid prêt ID mapping');
      }

      await firstValueFrom(this.loanService.reopenLoan(loanId));

      const pret = await firstValueFrom(this.pretService.getPretById(pretId));
      if (pret) {
        pret.typeTransaction = 'DEMANDE_PRET';
        const details = JSON.parse(pret.description || '{}');
        details.statut = 'EN_ATTENTE';
        pret.description = JSON.stringify(details);
        pret.libTypeTransaction = 'Demande de prêt';
        await firstValueFrom(this.pretService.approvePret(pretId, environment.contractAddress));
      }

      this.messageService.add({
        severity: 'success',
        summary: 'Success',
        detail: 'Loan reopened successfully'
      });
      this.getLoans();
    } catch (error) {
      console.error('Error reopening loan:', error);
      this.messageService.add({
        severity: 'error',
        summary: 'Error',
        detail: 'Error reopening loan'
      });
    }
  }

  async closeLoan(loan: Loan): Promise<void> {
    try {
      const loanId = loan.id;
      const pretId = await firstValueFrom(this.loanService.getPretIdFromLoanId(loanId));
      if (isNaN(pretId)) {
        throw new Error('Invalid prêt ID mapping');
      }

      await firstValueFrom(this.loanService.closeLoan(loanId));

      const pret = await firstValueFrom(this.pretService.getPretById(pretId));
      if (pret) {
        pret.typeTransaction = 'PRET_REMBOURSE';
        const details = JSON.parse(pret.description || '{}');
        details.statut = 'REMBOURSE';
        pret.description = JSON.stringify(details);
        pret.libTypeTransaction = 'Prêt remboursé';
        await firstValueFrom(this.pretService.approvePret(pretId, environment.contractAddress));
      }

      this.messageService.add({
        severity: 'success',
        summary: 'Success',
        detail: 'Loan closed successfully'
      });
      this.getLoans();
    } catch (error) {
      console.error('Error closing loan:', error);
      this.messageService.add({
        severity: 'error',
        summary: 'Error',
        detail: 'Error closing loan'
      });
    }
  }

  areAllRepaymentsPaid(loan: Loan): boolean {
    return loan.repayments?.every(repayment => repayment.status === 'PAID') || false;
  }

  async withdrawRepayment(loan: Loan): Promise<void> {
    if (!this.connectedAddress) {
      this.messageService.add({
        severity: 'error',
        summary: 'Erreur',
        detail: 'Veuillez connecter votre wallet avant de retirer les fonds.',
      });
      return;
    }

    this.isLoading = true;
    try {
      const loanIdMatch = loan.id.match(/LN-(\d+)/);
      if (!loanIdMatch) {
        throw new Error(`Format d'ID de prêt invalide : ${loan.id}`);
      }

      const paidRepayments = loan.repayments?.filter(r => r.status === 'PAID' && !r.isWithdrawn) || [];
      if (paidRepayments.length === 0) {
        throw new Error('Aucun remboursement payé disponible pour le retrait');
      }

      const totalRepaymentAmountUsd = paidRepayments.reduce((sum, r) => sum + (r.amount || 0), 0);
      if (totalRepaymentAmountUsd <= 0) {
        throw new Error('Montant de remboursement invalide : doit être positif');
      }

      const amountInEth = await firstValueFrom(this.currencyService.convertUsdToEth(totalRepaymentAmountUsd));
      if (typeof amountInEth !== 'number' || isNaN(amountInEth) || amountInEth <= 0) {
        throw new Error('Montant ETH invalide après conversion');
      }

      const contractBalance = await firstValueFrom(this.blockchainService.getContractBalance());
      const contractBalanceEth = parseFloat(ethers.formatEther(contractBalance.balanceInWei));
      if (contractBalanceEth < amountInEth) {
        throw new Error(`Solde du contrat insuffisant : ${contractBalanceEth} ETH disponible, ${amountInEth} ETH requis`);
      }

      const response = await firstValueFrom(this.blockchainService.withdraw(amountInEth.toString()));
      if (!response.txHash) {
        throw new Error('Réponse blockchain invalide : aucun hash de transaction');
      }

      paidRepayments.forEach(r => (r.isWithdrawn = true));
      await firstValueFrom(this.loanService.updateLoan(loan));

      this.getLoans();
      await this.updateBalances();

      this.messageService.add({
        severity: 'success',
        summary: 'Succès',
        detail: `Retrait de ${amountInEth} ETH effectué avec succès (Tx: ${response.txHash})`,
      });
    } catch (error: any) {
      console.error('Erreur lors du retrait:', error);
      this.messageService.add({
        severity: 'error',
        summary: 'Erreur',
        detail: this.extractErrorMessage(error),
      });
    } finally {
      this.isLoading = false;
      this.cdr.detectChanges();
    }
  }

  hasPendingWithdrawals(loan: Loan): boolean {
    return loan.repayments?.some(r => r.status === 'PAID' && !r.isWithdrawn) || false;
  }

  private extractErrorMessage(error: any): string {
    if (error?.error?.message) return error.error.message;
    if (error?.message) return error.message;
    if (error?.reason) return error.reason;
    return 'Unknown error';
  }
}
