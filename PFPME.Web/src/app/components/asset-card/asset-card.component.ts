import { Component, Input } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Actif } from '../../models/actif.model';

@Component({
  selector: 'app-asset-card',
  standalone: true,
  imports: [CommonModule],
  template: `
    <div *ngIf="actif" class="bg-white rounded-lg shadow-lg p-6 hover:shadow-xl transition-shadow">
      <!-- En-tête avec le nom et le type de l'actif -->
      <div class="flex justify-between items-start">
        <h3 class="text-xl font-semibold">{{ actif.nom }}</h3>
        <span class="bg-blue-100 text-blue-800 px-2 py-1 rounded text-sm">
          {{ actif.typeNavigation?.libelle }}
        </span>
      </div>

      <!-- Description de l'actif -->
      <p class="text-gray-600 mt-2">{{ actif.description }}</p>

      <!-- Détails de l'actif -->
      <div class="mt-4 space-y-2">
        <!-- Valeur de l'actif -->
        <div class="flex justify-between">
          <span class="text-gray-600">Valeur</span>
          <span class="font-medium">{{ actif.valUnitaire }}</span>
        </div>

        <!-- Statut de l'actif -->
        <div class="flex justify-between">
          <span class="text-gray-600">Statut</span>
          <span class="font-medium">{{ actif.statut }}</span>
        </div>

        <!-- Date de création -->
       <div class="flex justify-between">
          <span class="text-gray-600">Date de création</span>
          <span class="font-medium">{{ actif.dahCreation | date }}</span>
        </div>
      </div>

      <!-- Barre de progression (optionnelle) -->
      <div class="mt-4">
        <div class="bg-gray-200 h-2 rounded-full">
          <div
            class="bg-blue-600 h-2 rounded-full"
            [style.width.%]="(actif.valUnitaire / 1000000) * 100">
          </div>
        </div>
        <div class="flex justify-between mt-1 text-sm">
          <span>{{ actif.valUnitaire | currency }} investis</span>
          <span>1 000 000 {{ 'EUR' }} total</span>
        </div>
      </div>

      <!-- Bouton d'action -->
      <button class="w-full mt-6 bg-blue-600 text-white py-2 rounded hover:bg-blue-700 transition-colors">
        Investir
      </button>
    </div>
  `,
})
export class AssetCardComponent {
  @Input() actif!: Actif; 
}
