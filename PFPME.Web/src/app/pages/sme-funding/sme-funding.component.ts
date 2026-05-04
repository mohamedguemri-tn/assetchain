import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { AssetCardComponent } from '../../components/asset-card/asset-card.component';
import { Actif } from '../../models/actif.model';
import { RouterLink } from '@angular/router';

// Import your Actif interface
@Component({
  selector: 'app-sme-funding',
  standalone: true,
  imports: [CommonModule, AssetCardComponent],
  template: `
    <div class="container mx-auto px-4 py-8">
      <div class="mb-12 text-center">
        <h1 class="text-3xl font-bold mb-4">SME Funding Opportunities</h1>
        <p class="text-gray-600 max-w-2xl mx-auto">
          Support growing businesses while earning competitive returns. Our SME funding opportunities 
          are carefully vetted to ensure quality investment options.
        </p>
      </div>
      <div class="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-8">
        <app-asset-card 
          *ngFor="let asset of smeAssets" 
          [actif]="asset">
        </app-asset-card>
      </div>
    </div>
  `
})
export class SmeFundingComponent {
  // Type the smeAssets array with the Actif interface
  smeAssets: Actif[] = [
   
    //  id: 6,
    //  idPme: 1,
    //  idGarant: 101,
    //  idType: 5,
    //  nom: 'Local Restaurant Chain',
    //  description: 'Expanding successful restaurant business to new locations',
    //  nbrUnite: 40000,
    //  valUnitaire: 20,
    //  statut: 'Active',
    //  dahCreation: new Date(),
    //  utilsCreation: 'Admin',
    //  localisation: 'City Center',
    //  dahModification: new Date(),
    //  utilsModification: 'Admin',
    //},
    //{
    //  id: 7,
    //  idPme: 2,
    //  idGarant: 102,
    //  idType: 5,
    //  nom: 'Software Services Company',
    //  description: 'B2B software provider with established client base',
    //  nbrUnite: 40000,
    //  valUnitaire: 30,
    //  statut: 'Active',
    //  dahCreation: new Date(),
    //  utilsCreation: 'Admin',
    //  localisation: 'Tech Park',
    //  dahModification: new Date(),
    //  utilsModification: 'Admin',
    //}
  ];
}
