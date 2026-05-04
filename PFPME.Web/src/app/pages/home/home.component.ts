import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { AssetCardComponent } from '../../components/asset-card/asset-card.component';
import { RouterModule } from '@angular/router';
import { Actif } from '../../models/actif.model';
import { ActifService } from '../../services/actif/actif.service';
import { TestimonialComponent } from '../../components/testimonial.component';
import { FeaturesCardComponent } from '../../components/features-card.component';

@Component({
  selector: 'app-home',
  standalone: true,
  imports: [CommonModule, AssetCardComponent, RouterModule,TestimonialComponent,FeaturesCardComponent],
  templateUrl: './home.component.html',
  styleUrl: './home.component.css',
})


export class HomeComponent implements OnInit {
  featuredAssets: Actif[] = [];
  errorMessage: string | null = null; // Message d'erreur

  constructor(private actifService: ActifService) { }

  ngOnInit(): void {
    this.loadFeaturedAssets();
  }

  loadFeaturedAssets(): void {
    this.actifService.getAllActif().subscribe({
      next: (data) => {
        this.featuredAssets = data; // Stockez les actifs récupérés
      },
      error: (error) => {
        console.error('Erreur lors de la récupération des actifs', error);
        this.errorMessage = "Une erreur s'est produite lors du chargement des actifs. Veuillez réessayer plus tard.";
      },
    });
  }
}
//export class HomeComponent  {

//  featuredAssets: Actif[] = [];
////  featuredAssets = [{ // Liste des actifs à afficher
////  id: 1,
////  idPme: 101,
////  idGarant: 201,
////  idType: 301,
////  idSmartContract: 401,
////  nom: 'Premium Office Space',
////  description: 'High-yield commercial real estate investment in prime location',
////  datAcquisition: new Date('2023-01-01'),
////  nbrUnite: 50000,
////  valUnitaire: 100,
////  localisation: 'New York, USA',
////  statut: 'Active',
////  dahCreation: new Date('2023-01-01'),
////  utilsCreation: 'Admin',
////  peutEtreVisualise: true,
////  peutEtreModifie: true,
////  peutEtreSupprime: false,
////  pmeNavigation: {
////    id: 101,
////    nom: 'Real Estate Inc.', // Assurez-vous que cette propriété est définie dans l'interface Proprietaire
////    description: 'A leading real estate company',
////  },
////  garantNavigation: {
////    id: 201,
////    nom: 'Guarantor Corp.', // Assurez-vous que cette propriété est définie dans l'interface Proprietaire
////    description: 'A trusted guarantor',
////  },
////  typeNavigation: {
////    id: 301,
////    libelle: 'Real Estate', // Assurez-vous que cette propriété est définie dans l'interface TypeActif
////    code: 'RE', // Exemple de propriété supplémentaire
////    objetGroup: 'Commercial', // Exemple de propriété supplémentaire
////    dahCreation: new Date('2023-01-01'), // Exemple de propriété supplémentaire
////    utilsCreation: 'Admin', // Exemple de propriété supplémentaire
////  },
////  statutNavigation: {
////    id: 1,
////    libelle: 'Active', // Assurez-vous que cette propriété est définie dans l'interface Statut
////  },
////  smartContractNavigation: {
////    id: 401,
////    nom: 'Smart Contract for Premium Office Space', // Assurez-vous que cette propriété est définie dans l'interface SmartContract
////  },
////},
    
// // ];

//  constructor(private actifService: ActifService) {} // Injectez le service

//  ngOnInit(): void {
//    this.loadFeaturedAssets(); // Chargez les actifs au démarrage du composant
//  }

//  loadFeaturedAssets(): void {
//    this.actifService.getAllActif().subscribe({
//      next: (data) => {
//        this.featuredAssets = data; // Stockez les actifs récupérés
//      },
//      error: (error) => {
//        console.error('Erreur lors de la récupération des actifs', error);
//      },
//    });
//  }
//}
