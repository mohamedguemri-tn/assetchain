import { Component, OnInit } from '@angular/core';
import { ActivatedRoute, Router, RouterModule } from '@angular/router';
import { AuthService } from '../../../core/services/auth.service';
import { UserService } from '../../../core/services/user/user.service';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-activate',
  imports: [CommonModule, RouterModule],
  templateUrl: './activate.component.html',
  styleUrl: './activate.component.css'
})
export class ActivateComponent implements OnInit {
  message = '';
  error = '';
  isLoading = true; 

  constructor(private userService: UserService,private route: ActivatedRoute, private router: Router){

  }

  ngOnInit(): void {
    const userId = this.route.snapshot.queryParamMap.get('userId');
    const tokenParam = this.route.snapshot.queryParamMap.get('token');
    const token = tokenParam ? decodeURIComponent(tokenParam) : null;

    if (userId && token){
      this.userService.verifyEmail(userId,token).subscribe({
        next: res=> {
          this.message = res.message;
          this.isLoading = false;
        },
        error: err=> {
          this.error = err.error?.message || 'Une erreur est survenue';
          this.isLoading = false;


        }
      });
      
    } else {
      this.error = "Paramètres d'activation invalides";
      this.isLoading = false;
      }
  }

}
