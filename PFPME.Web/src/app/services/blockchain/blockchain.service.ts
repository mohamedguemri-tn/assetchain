import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { map, Observable } from 'rxjs';
import { ethers } from 'ethers';
import { environment } from '../../../environments/environment';

/**
 * BlockchainService handles connection to Ethereum via ethers.js,
 * contract initialization, deployment, asset tokenization, loan repayment,
 * and balance queries.
 */
@Injectable({ providedIn: 'root' })
export class BlockchainService {
  private apiUrl = "http://localhost:5171/api"; // URL de  API backend

  // ethers.js provider for read-only RPC calls
  private provider!: ethers.BrowserProvider;
  // Signer for sending transactions
  private signer!: ethers.Signer;
  // Primary smart contract instance
  public contract!: ethers.Contract;

  // Flag indicating service initialization
  public isInitialized = false;

  constructor(private http: HttpClient) {
    // Empty constructor: actual setup happens in initialize()
  }



  /**
   * Initializes ethers provider, signer, and contract instances.
   * Checks for Ethereum provider and deployed contract code.
   * @returns true if initialization succeeded
   */
  // Initialisation de la connexion Ethereum
  async initialize(): Promise<boolean> {
    // Ensure browser wallet is available
    if (!window.ethereum) {
      console.error("MetaMask n'est pas installé !");
      return false;
    }
    try {
      // Create a provider and signer from window.ethereum
      const provider = new ethers.BrowserProvider(window.ethereum);
      await provider.send("eth_requestAccounts", []);
      return true;
    } catch (error) {
      console.error("Erreur de connexion à MetaMask :", error);
      return false;
    }
  }

  /**
  * Sends ETH to the contract to tokenize an asset.
  * Parses the AssetTokenized event to return tokenId.
  * @param Id Numeric ID of the asset in your database
  */
  // Tokenisation d'un actif
  tokenizeAsset(assetId: number, ethAmount: string): Observable<{ transactionHash: string }> {
    return this.http.post<{ transactionHash: string }>(
      `${this.apiUrl}/token/tokenize`,
      { AssetId: assetId, EthAmount: ethAmount }
    );
  }


  /**
   * Calls repayLoan on the contract, formatting inputs and handling gas.
   */
  // Remboursement d'un prêt
  repayLoan(loanId: number, repaymentId: number, ethAmount: string): Observable<any> {
    return this.http.post(
      `${this.apiUrl}/token/repay`,
      { LoanId: loanId, RepaymentId: repaymentId, EthAmount: parseFloat(ethAmount) }
    );
  }

  // Retrait de fonds (admin)
  withdraw( amountInEth: string): Observable<any> {
    const amountInWei = ethers.parseEther(amountInEth).toString();
    return this.http.post(
      `${this.apiUrl}/token/withdraw`,
      {  amount: amountInWei }
    );
  }

  // Récupération des détails d'un actif
  private extractNumberValue(bnObject: any): string {
    // Vérifie si c'est un objet BigNumber (compatible ethers.js/web3.js)
    if (bnObject?._hex) {
      return BigInt(bnObject._hex).toString();
    }
    // Si l'objet a une méthode toString()
    if (typeof bnObject?.toString === 'function') {
      return bnObject.toString();
    }
    // Cas par défaut
    return bnObject ? String(bnObject) : '0';
  }
  getAssetDetails(assetId: number): Observable<any> {
    return this.http.get<any>(`${this.apiUrl}/token/asset/${assetId}`).pipe(
      map((response: {
        id: any,
        valueInEth: number,
        owner: string,
        isTokenized: boolean,
        tokenAmount: any
      }) => ({
        id: this.extractNumberValue(response.id),
        valueInEth: response.valueInEth,
        owner: response.owner,
        isTokenized: response.isTokenized,
        tokenAmount: this.extractNumberValue(response.tokenAmount)
      }))
    );
  }
 
  private formatBigNumber(bn: any): string {
    if (!bn) return '0';
    // Gère à la fois les objets BigNumber et les strings/numbers
    if (bn.toString) return bn.toString();
    return bn.toString ? bn.toString() : String(bn);
  }

  /**
   * Fetches repayment details from the contract and converts types.
   */
  // Récupération des détails d'un remboursement
  getRepayment(repaymentId: number): Observable<any> {
    return this.http.get(`${this.apiUrl}/token/repayment/${repaymentId}`);
  }

  /**
   * Returns the ETH balance of the contract in human-readable units.
   */
  // Solde du contrat
  getContractBalance(): Observable<any> {
    return this.http.get(`${this.apiUrl}/token/getContractBalance`);
  }
  /**
  * Get token balance (ERC20) for a specific address
  * @param address Ethereum wallet address
  * @returns Observable with balance in string format
  */
  // Solde de tokens ERC-20
  getTokenBalance(address: string): Observable<{ balance: string }> {
    return this.http.get<{ balance: string }>(
      `${this.apiUrl}/token/balance/${address}`
    );
  }
  // Transfert d'ETH vers le contrat
  sendEthToContract(ethAmount: string): Observable<any> {
    return this.http.post(
      `${this.apiUrl}/token/receive`,
      { EthAmount: ethAmount }
    );
  }
}
