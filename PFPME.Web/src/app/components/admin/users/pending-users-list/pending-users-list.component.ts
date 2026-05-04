import { Component } from '@angular/core';
import { UserService } from '../../../../core/services/user/user.service';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';
import { MatPaginatorModule, PageEvent } from '@angular/material/paginator';

@Component({
  selector: 'app-pending-users-list',
  imports: [CommonModule,MatPaginatorModule],
  templateUrl: './pending-users-list.component.html',
  styleUrl: './pending-users-list.component.css'
})
export class PendingUsersListComponent {

  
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
  return this.users.slice(startIndex, endIndex);
}

 users: any[] = []; 
 isLoading = true;

  constructor(_userService : UserService,private _router: Router) {
    _userService.getPendingUsers().subscribe({
      next: (data) => {
this.users = data.$values;
        this.length = this.users.length;

        this.isLoading = false;
      },
      error: (error) => {
        console.error('Error fetching pending users:', error);
        this.isLoading = false;
      }
    })
  }

  selectUser(user: any){
    this._router.navigate(['/admin/pending-users', user.id]);
  }

  
}
