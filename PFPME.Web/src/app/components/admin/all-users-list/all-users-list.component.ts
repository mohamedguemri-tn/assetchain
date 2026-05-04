import { Component } from '@angular/core';
import { UserService } from '../../../core/services/user/user.service';
import { Router } from '@angular/router';

@Component({
  selector: 'app-all-users-list',
  imports: [],
  templateUrl: './all-users-list.component.html',
  styleUrl: './all-users-list.component.css'
})
export class AllUsersListComponent{
 users: any[] = []; 
 isLoading = true;

  constructor(_userService : UserService,private _router: Router) {
    _userService.getAllUsers().subscribe({
      next: (data) => {
        this.users = data;
        this.isLoading = false;
      },
      error: (error) => {
        console.error('Error fetching users:', error);
        this.isLoading = false;
      }
    })
  }

  selectUser(user: any){
   // this._router.navigate(['/admin/pending-users', user.id]);
  }

  
}
