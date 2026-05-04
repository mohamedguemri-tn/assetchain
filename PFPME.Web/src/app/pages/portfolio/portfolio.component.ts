import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink, RouterModule } from '@angular/router';

@Component({
  selector: 'app-portfolio',
  standalone: true,
  imports: [CommonModule,RouterModule],
  template:
    `<div class="container mx-auto px-4 py-8">
      <h1 class="text-3xl font-bold mb-6">Your Investment Portfolio</h1>
      <div class="bg-white rounded-lg shadow-lg p-6">
        <div class="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-4 gap-4">
          <div class="p-4 bg-blue-50 rounded-lg">
            <h3 class="text-lg font-semibold text-blue-900">Total Investment</h3>
            <p class="text-2xl font-bold text-blue-600">$25,000</p>
          </div>
          <div class="p-4 bg-green-50 rounded-lg">
            <h3 class="text-lg font-semibold text-green-900">Total Returns</h3>
            <p class="text-2xl font-bold text-green-600">$3,250</p>
          </div>
          <div class="p-4 bg-purple-50 rounded-lg">
            <h3 class="text-lg font-semibold text-purple-900">Active Investments</h3>
            <p class="text-2xl font-bold text-purple-600">5</p>
          </div>
          <div class="p-4 bg-orange-50 rounded-lg">
            <h3 class="text-lg font-semibold text-orange-900">Avg. Return Rate</h3>
            <p class="text-2xl font-bold text-orange-600">13.5%</p>
          </div>
        </div>
        
        <div class="mt-8">
          <h2 class="text-xl font-semibold mb-4">Your Active Investments</h2>
          <div class="overflow-x-auto">
            <table class="min-w-full">
              <thead>
                <tr class="bg-gray-50">
                  <th class="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">Asset</th>
                  <th class="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">Investment</th>
                  <th class="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">Returns</th>
                  <th class="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">Status</th>
                </tr>
              </thead>
              <tbody class="bg-white divide-y divide-gray-200">
                <tr *ngFor="let investment of investments">
                  <td class="px-6 py-4 whitespace-nowrap">
                    <div class="text-sm font-medium text-gray-900">{{investment.name}}</div>
                    <div class="text-sm text-gray-500">{{investment.type}}</div>
                  </td>
                  <td class="px-6 py-4 whitespace-nowrap">
                    
                  </td>
                  <td class="px-6 py-4 whitespace-nowrap">
                   
                  </td>
                  <td class="px-6 py-4 whitespace-nowrap">
                    <span class="px-2 inline-flex text-xs leading-5 font-semibold rounded-full"
                          [ngClass]="{
                            'bg-green-100 text-green-800': investment.status === 'Active',
                            'bg-yellow-100 text-yellow-800': investment.status === 'Pending'
                          }">
                      {{investment.status}}
                    </span>
                  </td>
                </tr>
              </tbody>
            </table>
          </div>
        </div>
      </div>
    </div>
  `
})
export class PortfolioComponent {
  investments = [
    {
      name: 'Premium Office Space',
      type: 'Real Estate',

      status: 'Active'
    },
    {
      name: 'Tech Startup Fund',
      type: 'SME',

      status: 'Active'
    },
    {
      name: 'Solar Farm Project',
      type: 'Infrastructure',

      status: 'Active'
    },
    {
      name: 'E-commerce Platform',
      type: 'SME',

      status: 'Pending'
    }
  ];
}
