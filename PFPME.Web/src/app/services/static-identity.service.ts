//import { Injectable } from '@angular/core';


//@Injectable({ providedIn: 'root' })
//export class StaticIdentityService {
//  private users: PFPmeUser[] = [
//    {
//      id: 1,
//      userName: 'admin@garant.com',
//      email: 'admin@garant.com',
//      proprietaireId: null,
//      userRoles: [
//        { userId: 1, roleId: 1, role: { id: 1, name: 'Admin' } }
//      ],
//      userOperations: [
//        { userId: 1, operationId: 1, operation: { id: 1, code: 'MANAGE_USERS' } },
//        { userId: 1, operationId: 2, operation: { id: 2, code: 'VIEW_DASHBOARD' } }
//      ]
//    }
//  ];

//  private roles: PFPmeRole[] = [
//    { id: 1, name: 'Admin', description: 'Administrateur système' },
//    { id: 2, name: 'Garant', description: 'Utilisateur garant' }
//  ];

//  private operations: PFPmeOperation[] = [
//    { id: 1, code: 'MANAGE_USERS', description: 'Gérer les utilisateurs' },
//    { id: 2, code: 'VIEW_DASHBOARD', description: 'Voir le tableau de bord' }
//  ];

//  constructor() {
//    this.initializeStaticData();
//  }

//  private initializeStaticData() {
//    if (!localStorage.getItem('static_identity_initialized')) {
//      localStorage.setItem('static_users', JSON.stringify(this.users));
//      localStorage.setItem('static_roles', JSON.stringify(this.roles));
//      localStorage.setItem('static_operations', JSON.stringify(this.operations));
//      localStorage.setItem('static_identity_initialized', 'true');
//    }
//  }

//  async findUserByEmail(email: string): Promise<PFPmeUser | null> {
//    const users = JSON.parse(localStorage.getItem('static_users') || '[]');
//    return users.find((u: PFPmeUser) => u.email === email) || null;
//  }

//  async getUserRoles(userId: number): Promise<PFPmeRole[]> {
//    const users = JSON.parse(localStorage.getItem('static_users') || '[]');
//    const user = users.find((u: PFPmeUser) => u.id === userId);
//    return user?.userRoles?.map((ur: any) => ur.role) || [];
//  }

//  async getUserOperations(userId: number): Promise<PFPmeOperation[]> {
//    const users = JSON.parse(localStorage.getItem('static_users') || '[]');
//    const user = users.find((u: PFPmeUser) => u.id === userId);
//    return user?.userOperations?.map((uo: any) => uo.operation) || [];
//  }
//}
