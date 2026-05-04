//import { Component } from '@angular/core';
//import { FormBuilder, FormGroup, FormsModule, ReactiveFormsModule, Validators } from '@angular/forms';
//import { Router } from '@angular/router';
//import { ProprietaireService } from '../../services/proprietaire.service'; // Service pour gérer les propriétaires
//import { TypeProprietaireService } from '../../services/type-proprietaire.component';
///*import { SecteurActiviteService } from '../../services/secteur-activite.component';*/

//@Component({
//  selector: 'app-register',
//  imports: [ReactiveFormsModule, FormsModule],
//  templateUrl: './register.component.html',
///*  styleUrls: ['./register.component.css'],*/
//})
//export class RegisterComponent {
//  registerForm: FormGroup;
//  typesProprietaire: any[] = []; // Liste des types de propriétaires
//  secteursActivite: any[] = []; // Liste des secteurs d'activité

//  constructor(
//    private fb: FormBuilder,
//    private router: Router,
//    private proprietaireService: ProprietaireService,
//    private typeProprietaireService: TypeProprietaireService,
//   /* private secteurActiviteService: SecteurActiviteService*/
//  ) {
//    this.registerForm = this.fb.group({
//      nomAbreger: ['', Validators.required],
//      nomComplet: ['', Validators.required],
//      numFiscal: ['', [Validators.required, Validators.pattern(/^\d+$/)]],
//      idTypeProprietaire: ['', Validators.required],
//      idSecteurActivite: ['', Validators.required],
//      adresse: [''],
//      ville: [''],
//      pays: [''],
//      nomContact: [''],
//      email: ['', [Validators.required, Validators.email]],
//      site: [''],
//      telephone: [''],
//      datFondation: [''],
//    });
//  }

//  ngOnInit(): void {
//    // Charger les types de propriétaires
//    this.typeProprietaireService.getTypesProprietaire().subscribe((data) => {
//      this.typesProprietaire = data;
//    });

//    //// Charger les secteurs d'activité
//    //this.secteurActiviteService.getSecteursActivite().subscribe((data) => {
//    //  this.secteursActivite = data;
//    //});
//  }

//  onSubmit(): void {
//    if (this.registerForm.valid) {
//      const newProprietaire = this.registerForm.value;
//      this.proprietaireService.createProprietaire(newProprietaire).subscribe({
//        next: (response) => {
//          alert('Inscription réussie !');
//          this.router.navigate(['/auth/login']); // Rediriger vers la page de connexion
//        },
//        error: (error) => {
//          console.error('Erreur lors de l\'inscription', error);
//          alert('Une erreur est survenue lors de l\'inscription.');
//        },
//      });
//    } else {
//      alert('Veuillez remplir tous les champs obligatoires.');
//    }
//  }
//}
