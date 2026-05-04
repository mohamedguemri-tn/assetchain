import { Injectable } from '@angular/core';
import { environment } from '../../../../environments/environment';
import { HttpClient } from '@angular/common/http';
import { Router } from '@angular/router';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class UserService {

  private getApiUrl = environment.getApiUrl;
  private postApiUrl = environment.postApiUrl;
  private deleteApiUrl = environment.deleteApiUrl;


  constructor(private http: HttpClient, private router: Router) {}

  getPendingUsers()
  : Observable<any> {
    return this.http.get<any>(`${this.getApiUrl}/Approval/pending`);
  }

    getPendingUsersPME(id: string)
  : Observable<any> {
    return this.http.get<any>(`${this.getApiUrl}/Approval/pending/pme/${id}`);
  }

  getPendingUserById(id: string): Observable<any> {
    return this.http.get<any>(`${this.getApiUrl}/Approval/pending/${id}`);
  }
approveUser(id: string): Observable<any> {
  return this.http.post<any>(`${this.postApiUrl}/Approval/approve/user/${id}`, {});
}

getUserById(id: string): Observable<any> {
  return this.http.get<any>(`${this.getApiUrl}/User/info/${id}`);
}

getAllUsers(): Observable<any> {
  return this.http.get<any>(`${this.getApiUrl}/User/all-users`);
}

verifyEmail(userId: string, token: string){
 return this.http.post<any>(`${this.postApiUrl}/IdentityUser/activate`,{token,userId})
}

rejectUser(userId: string, reason: string): Observable<any> {
  return this.http.post(`${this.postApiUrl}/Approval/reject/user/${userId}`, { reason });
}

CheckEmail( email: string): Observable<any> {
  return this.http.get(`${this.getApiUrl}/User/check-email/${email}`);
}

CheckPhone( phone: string): Observable<any> {
  return this.http.get(`${this.getApiUrl}/User/check-phone/${phone}`);
}



}
