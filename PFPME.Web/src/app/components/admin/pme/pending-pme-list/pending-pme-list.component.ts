import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';
import { ProprietaireService } from '../../../../services/proprietaire/proprietaire.service';
import { MatPaginatorModule, PageEvent } from '@angular/material/paginator';

@Component({
  selector: 'app-pending-pme-list',
  imports: [CommonModule, MatPaginatorModule],
  templateUrl: './pending-pme-list.component.html',
  styleUrl: './pending-pme-list.component.css'
})
export class PendingPmeListComponent {

  
    length = 50;
  pageSize = 10;
  pageIndex = 0;
  pageSizeOptions = [5, 10, 25];

  hidePageSize = false;
  showPageSizeOptions = true;
  showFirstLastButtons = true;
  disabled = false;

  pageEvent?: PageEvent;

handlePageEvent(e: PageEvent) {
  this.pageEvent = e;
  this.pageSize = e.pageSize;
  this.pageIndex = e.pageIndex;
}
  setPageSizeOptions(setPageSizeOptionsInput: string) {
    if (setPageSizeOptionsInput) {
      this.pageSizeOptions = setPageSizeOptionsInput.split(',').map(str => +str);
    }
  }

   pagedUsers(): any[] {
  const startIndex = this.pageIndex * this.pageSize;
  const endIndex = startIndex + this.pageSize;
  return this.pmes.slice(startIndex, endIndex);
}

 pmes: any[] = []; 
 isLoading = true;

  constructor(_proprietaireService : ProprietaireService,private _router: Router) {
    _proprietaireService.getPendingPmes().subscribe({
      next: (data) => {
        this.pmes = data;
        
                this.length = this.pmes.length;

        this.isLoading = false;
      },
      error: (error) => {
        console.error('Error fetching pending pme:', error);
        this.isLoading = false;
      }
    })
  }

  selectPme(user: any){
    this._router.navigate(['/admin/pending-pme', user.id]);
  }

  
}
