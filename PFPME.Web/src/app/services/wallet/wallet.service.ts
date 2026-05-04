import { Injectable } from '@angular/core';
import { ethers } from 'ethers';
import { AssetTokenABI } from '../../contracts/asset-token.abi';
import { AssetTokenAddress } from '../../contracts/contract-address';


@Injectable({
  providedIn: 'root'
})
export class WalletService {
  [x: string]: any;
  getTokenBalance(userAddress: string): string | PromiseLike<string> {
      throw new Error('Method not implemented.');
  }
  mintTokens(userAddress: string, mintAmount: string) {
      throw new Error('Method not implemented.');
  }
  updateDescription(newDescription: string) {
      throw new Error('Method not implemented.');
  }
  private provider: ethers.BrowserProvider | null = null;
  private signer: ethers.JsonRpcSigner | null = null;
  private assetTokenContract: ethers.Contract | null = null;

  constructor() { }
  async connectWallet(): Promise<string> {
    if (typeof window.ethereum === 'undefined') {
      throw new Error('MetaMask is not installed');
    }

    this.provider = new ethers.BrowserProvider(window.ethereum);

    const accounts = await window.ethereum.request({ method: 'eth_requestAccounts' }) as string[];

    if (!accounts || accounts.length === 0) {
      throw new Error('No accounts found. Please unlock MetaMask.');
    }

    this.signer = await this.provider.getSigner();
    this.assetTokenContract = new ethers.Contract(AssetTokenAddress, AssetTokenABI, this.signer);

    return await this.signer.getAddress();
  }


  async getBalance(address: string): Promise<string> {
    if (this.provider) {
      const balance = await this.provider.getBalance(address);
      return ethers.formatEther(balance);
    }
    throw new Error('Provider not initialized');
  }

  //async getTokenBalance(address: string): Promise<string> {
  //  if (this.assetTokenContract) {
  //    const balance = await this.assetTokenContract.balanceOf(address);
  //    return ethers.formatEther(balance);
  //  }
  //  throw new Error('Contract not initialized');
  //}

  //async mintTokens(to: string, amount: string): Promise<void> {
  //  if (this.assetTokenContract && this.signer) {
  //    const amountWei = ethers.parseEther(amount);
  //    const tx = await this.assetTokenContract.mint(to, amountWei);
  //    await tx.wait();
  //    console.log('Tokens minted successfully');
  //  } else {
  //    throw new Error('Contract or signer not initialized');
  //  }
  //}

  //async updateDescription(newDescription: string): Promise<void> {
  //  if (this.assetTokenContract && this.signer) {
  //    const tx = await this.assetTokenContract.updateDescription(newDescription);
  //    await tx.wait();
  //    console.log('Description updated successfully');
  //  } else {
  //    throw new Error('Contract or signer not initialized');
  //  }
  //}
}
