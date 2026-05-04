import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';
import { MatPaginatorModule, PageEvent } from '@angular/material/paginator';
import { UserService } from '../../../../../core/services/user/user.service';
import { AuthService } from '../../../../../core/services/auth.service';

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
 pmeID?: string;

  constructor(_userService : UserService,private _router: Router, _authService:AuthService) {
    this.pmeID = _authService.getPropritId();
    _userService.getPendingUsersPME(this.pmeID).subscribe({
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
    this._router.navigate(['/pme-dashboard/pending-users', user.id]);
  }

  
}
