//import { Injectable } from '@angular/core';
//import { firstValueFrom } from 'rxjs';
//import { BlockchainService } from '../blockchain/blockchain.service';
//import { LoanService, Loan } from '../loan/loan.service';
//import { CurrencyService } from '../currency.service';
//import { TransactionActif } from '../../models/transaction-actif.model';
//import { ethers } from 'ethers';

//// Define the missing Repayment interface
//interface Repayment {
//  amount: number;
//  date: Date;
//  status: 'PENDING' | 'PAID';
//  isWithdrawn?: boolean;
//  withdrawnBy?: 'PME' | 'INVESTOR';
//}

//@Injectable({
//  providedIn: 'root',
//})
//export class WithdrawalService {
//  constructor(
//    private blockchainService: BlockchainService,
//    private loanService: LoanService,
//    private currencyService: CurrencyService
//  ) { }

//  // Check if a loan is withdrawable for an SME
//  isSmeWithdrawable(pret: TransactionActif): boolean {
//    const details = this.parseLoanDetails(pret);
//    return (
//      pret.typeTransaction === 'PRET_ACTIF' &&
//      details.isFunded &&
//      !details.isWithdrawn
//    );
//  }

//  // Check if a loan has withdrawable repayments for an investor
//  hasInvestorWithdrawableRepayments(loan: Loan): boolean {
//    return (
//      loan.repayments?.some((r) => r.status === 'PAID' && !r.isWithdrawn) ||
//      false
//    );
//  }

//  // Calculate withdrawable amount based on context
//  getWithdrawableAmount(context: 'SME' | 'INVESTOR', pretOrLoan: TransactionActif | Loan): number {
//    if (context === 'SME' && 'typeTransaction' in pretOrLoan) {
//      const pret = pretOrLoan as TransactionActif;
//      if (!this.isSmeWithdrawable(pret)) return 0;
//      return pret.montant || 0;
//    } else if (context === 'INVESTOR' && 'repayments' in pretOrLoan) {
//      const loan = pretOrLoan as Loan;
//      if (!this.hasInvestorWithdrawableRepayments(loan)) return 0;
//      return (
//        loan.repayments
//          ?.filter((r) => r.status === 'PAID' && !r.isWithdrawn)
//          .reduce((sum, r) => sum + (r.amount || 0), 0) || 0
//      );
//    }
//    return 0;
//  }

//  // Perform withdrawal (shared logic for both SME and Investor)
//  async withdraw(
//    amountUsd: number,
//    context: 'SME' | 'INVESTOR',
//    loanId: string,
//    connectedAddress: string,
//    pretId?: number
//  ): Promise<{ txHash: string }> {
//    if (amountUsd <= 0) {
//      throw new Error('Montant de retrait invalide');
//    }

//    if (!connectedAddress) {
//      throw new Error('Aucune adresse de wallet connectée');
//    }

//    // Convert USD to ETH
//    const amountInEth = await firstValueFrom(
//      this.currencyService.convertUsdToEth(amountUsd)
//    );
//    if (typeof amountInEth !== 'number' || isNaN(amountInEth) || amountInEth <= 0) {
//      throw new Error('Conversion de montant invalide');
//    }

//    const roundedEthAmount = Number(amountInEth.toFixed(18));
//    const amountInWei = ethers.parseEther(roundedEthAmount.toString());

//    // Check contract balance
//    const contractBalance = await firstValueFrom(this.blockchainService.getContractBalance());
//    if (ethers.parseEther(contractBalance.balanceInEth.toString()) < amountInWei) {
//      throw new Error('Solde du contrat insuffisant');
//    }

//    // Call smart contract's withdraw method
//    const response = await firstValueFrom(
//      this.blockchainService.withdraw(amountInWei.toString())
//    );
//    if (!response.txHash) {
//      throw new Error('Réponse blockchain invalide');
//    }

//    // Update loan/pret status
//    const loan = await firstValueFrom(this.loanService.getLoanById(loanId));
//    if (!loan) {
//      throw new Error('Prêt non trouvé');
//    }

//    loan.repayments = loan.repayments || [];
//    if (context === 'SME' && pretId) {
//      // SME withdrawal: mark all repayments as withdrawn (initial loan amount)
//      loan.repayments.forEach((r: Repayment) => {
//        r.isWithdrawn = true;
//        r.withdrawnBy = 'PME';
//      });
//    } else if (context === 'INVESTOR') {
//      // Investor withdrawal: mark only paid, non-withdrawn repayments
//      loan.repayments
//        .filter((r) => r.status === 'PAID' && !r.isWithdrawn)
//        .forEach((r: Repayment) => {
//          r.isWithdrawn = true;
//          r.withdrawnBy = 'INVESTOR';
//        });
//    }

//    await firstValueFrom(this.loanService.updateLoanStatus(loanId, loan.status));

//    return response;
//  }

//  // Helper to parse loan details from pret
//  private parseLoanDetails(pret: TransactionActif): any {
//    try {
//      const details = JSON.parse(pret.description || '{}');
//      return {
//        ...details,
//        isFunded: details.isFunded || false,
//        isWithdrawn: details.isWithdrawn || false,
//      };
//    } catch {
//      return { isFunded: false, isWithdrawn: false };
//    }
//  }
//}
