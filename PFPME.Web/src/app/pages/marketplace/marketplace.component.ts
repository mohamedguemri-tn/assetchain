import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { AssetCardComponent } from '../../components/asset-card/asset-card.component';

@Component({
  selector: 'app-marketplace',
  standalone: true,
  imports: [CommonModule, AssetCardComponent],
  template: `
    <div class="container mx-auto px-4 py-8">
      <h1 class="text-3xl font-bold mb-6">Investment Marketplace</h1>
      <div class="mb-8">
       
        
      </div>
      <div class="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-8">
        <app-asset-card *ngFor="let asset of marketplaceAssets" ></app-asset-card>
      </div>
    </div>
  `
})
export class MarketplaceComponent {
  marketplaceAssets = [
    {
      id: '4',
      name: 'Retail Complex',
      description: 'Multi-tenant retail property in a growing suburban area',
      totalValue: 8000000,
      tokenPrice: 200,
      totalTokens: 40000,
      availableTokens: 28000,
      category: 'RealEstate',
      expectedReturn: 10,
      duration: 60,
      risk: 'Low'
    },
    {
      id: '5',
      name: 'E-commerce Platform',
      description: 'Expanding online marketplace with proven growth',
      totalValue: 1500000,
      tokenPrice: 25,
      totalTokens: 60000,
      availableTokens: 45000,
      category: 'SME',
      expectedReturn: 18,
      duration: 24,
      risk: 'High'
    }
  ];
}
