import { Component, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router, RouterModule } from '@angular/router';
import { CommonModule } from '@angular/common';
import { AuthService } from '../../../core/services/auth.service';
import { ProprietaireService } from '../../../services/proprietaire/proprietaire.service';
import { TypeProprietaireService } from '../../../services/type-propriet/type-propriet.service';
import { SecteurActiviteService } from '../../../services/secteur-activt/secteur-activt.service';
import { StatutService } from '../../../services/parmt-stat/statut.service';
import { UserService } from '../../../core/services/user/user.service';

@Component({
  selector: 'app-signup',
  standalone: true,
  imports: [CommonModule,
    ReactiveFormsModule,
    RouterModule],
    
  templateUrl: './signup.component.html',
  styleUrl: './signup.component.css'
})





export class SignupComponent implements OnInit {
  
  signupForm: FormGroup;
  serverErrors: string[] = [];
  filteredTypePropritList: any[] = [];

  step: number = 1;
  roles: string[] = ['PME', 'Investisseur', 'GARANT', 'ADMIN'];
  isLoading = false;
  showPassword = false;
showConfirmPassword = false;
pmeList: any[] = []; 
typePropritList : any[] = []; 
secteurList: any[] = []; 
statList: any[] = [];
result: string= '';

selectedTypeProprit: any = null;

updateFilteredTypePropritList() {
  if (this.isAutreSelected) {
    this.filteredTypePropritList = this.typePropritList.filter(t => !t.institution);
  } else {
    this.filteredTypePropritList = this.typePropritList.filter(t => t.institution);
  }
}

ngOnInit(): void {
    this.signupForm.get('numFiscal')?.valueChanges.subscribe(() => {
    this.pmeStatus = null;
    this.selectedPmeId = null;
  });
}

pmeStatus: 'loading' | 'valid' | 'invalid' | null = null;
isLoadingPme = false;

// To store the matched PME ID securely (do not show in UI)
selectedPmeId: string | null = null;

checkPmeName() {
  const pmeName = this.signupForm.get('numFiscal')?.value?.trim();
  if (!pmeName) {
    this.pmeStatus = null;
    this.selectedPmeId = null;
    return;
  }

  this.pmeStatus = 'loading';
  this.isLoadingPme = true;

  this._pmeService.checkByNumFiscal(pmeName).subscribe({
    next: (response) => {
if (response && response.id) {
  
        this.pmeStatus = 'valid';
    //  if (this.signupForm.get('isProprietaire')?.value === 'false' && this.isAutreSelected)
               // this.step++;

        this.selectedPmeId = response.id; // Save PME ID securely
        this.signupForm.get('selectedPmeId')?.setValue(response.id); // hidden FormControl
      } else {
        this.pmeStatus = 'invalid';

   //             if (this.signupForm.get('isProprietaire')?.value === 'true')
              //  this.step++;

        this.selectedPmeId = null;
        this.signupForm.get('selectedPmeId')?.setValue(null);
      }
      this.isLoadingPme = false;
      
    },
    error: () => {
      this.pmeStatus = 'invalid';
      this.selectedPmeId = null;
      this.isLoadingPme = false;
    /*    if (this.signupForm.get('isProprietaire')?.value === 'true')
                this.step++;*/
      this.signupForm.get('selectedPmeId')?.setValue(null);
    }
  });
}

get showCheckButton(): boolean {
  if (this.isAutreSelected) return false;

  const isPro = this.signupForm.get('isProprietaire')?.value === 'true';
  const isJoin = this.signupForm.get('isProprietaire')?.value === 'false';

  if (isPro) {
    // Propriétaire → check until PME is found invalid
    return this.pmeStatus !== 'invalid';
  }

  if (isJoin && !this.isAutreSelected) {
    // Rejoindre → check until PME is valid
    return this.pmeStatus !== 'valid';
  }

  return false;
}

get showNextButton(): boolean {
  if (this.isAutreSelected) return true;

  const isPro = this.signupForm.get('isProprietaire')?.value === 'true';
  const isJoin = this.signupForm.get('isProprietaire')?.value === 'false';

  if (isPro) {
    // Next only if PME is invalid (does not exist → create new)
    return this.pmeStatus === 'invalid';
  }

  if (isJoin && !this.isAutreSelected) {
    // Next only if PME is valid (exists → join it)
    return this.pmeStatus === 'valid';
  }

  return false;
}



emailStatus: 'loading' | 'valid' | 'invalid' | null = null;

checkEmailAvailability() {
  const emailControl = this.signupForm.get('email');
  if (emailControl?.invalid || !emailControl?.value) {
    this.emailStatus = null;
    return;
  }

  this.emailStatus = 'loading';

  this._userService.CheckEmail(emailControl.value).subscribe({
    next: (isUsed: boolean) => {
      this.emailStatus = isUsed ? 'invalid' : 'valid';
      if (this.emailStatus == 'valid')
              this.step++;

    },
    error: () => {
      this.emailStatus = null; 
    }
  });
}


phoneStatus: 'loading' | 'valid' | 'invalid' | null = null;

checkPhoneAvailability() {
  const phoneControl = this.signupForm.get('phoneNumber');
  if (phoneControl?.invalid || !phoneControl?.value) {
    this.phoneStatus = null;
    return;
  }

  this.phoneStatus = 'loading';

  this._userService.CheckPhone(phoneControl.value).subscribe({
    next: (isUsed: boolean) => {
      this.phoneStatus = isUsed ? 'invalid' : 'valid';
      
      if (this.phoneStatus == 'valid')
              this.step++;

      

    },
    error: () => {
      this.phoneStatus = null; 
    }
  });
}


isAutreSelected = false;

onRoleChange(value: string, isAutre: boolean = false): void {
  this.signupForm.get('isProprietaire')?.setValue(value);
  this.isAutreSelected = isAutre;

    this.updateFilteredTypePropritList();

}


onTypePropritChange() {
const selectedId = this.signupForm.get('idTypeProprietaire')?.value;
  this.selectedTypeProprit = this.typePropritList.find(t => t.id === +selectedId);
}

loadformerrors() {
  this.checkPmeName();
  console.log('form : ', this.signupForm.value)
   // Global form-level errors
   // VALID or INVALID
  Object.keys(this.signupForm.controls).forEach(key => {
    const control = this.signupForm.get(key);
    if (control?.invalid) {
      
    }
  });
}

  constructor(
    private fb: FormBuilder,
    private router: Router,
    private _authService: AuthService,
    private typeProprietaireService: TypeProprietaireService,
    private secteurActiviteService: SecteurActiviteService,
    private statService: StatutService,
    private _userService : UserService,
    private _pmeService: ProprietaireService
  ) {
    this.typeProprietaireService.getAllTypeProprietaires().subscribe({
      next: (data) => {
        this.typePropritList = data;
        this.updateFilteredTypePropritList();
        
      },
      error: (err) => {
        console.error('Failed to fetch type proprietaire', err);
      }
    });

    this.statService.getStatuts().subscribe({
      next: (data) => {
        this.statList = data;
      },
      error: (err) => {
        console.error('Failed to fetch statut', err);
      }
    });

    this.secteurActiviteService.getAllSecteurs().subscribe({
      next: (data) => {
        this.secteurList = data;
      },
      error: (err) => {
        console.error('Failed to fetch secteur activite', err);
      }
    });

  const nowIso = new Date().toISOString();

this.signupForm = this.fb.group({
  email: ['', [Validators.required, Validators.email]],
  phoneNumber: ['', [Validators.required, Validators.pattern(/^\d{8}$/)]],
  password: ['', [Validators.required, Validators.minLength(6)]],
  confirmpassword: ['', [Validators.required, Validators.minLength(6)]],
  birthday: ['', Validators.required],
  firstName: ['', Validators.required],
  lastName: ['', Validators.required],
  requestedRole: [''],
    isProprietaire: ['', Validators.required], 

  // PME fields
nomAbreger: [''],
nomComplet: [''],
numFiscal: [''],
adresse: [''],
ville: [''],
pays: [''],
nomContact: [''],
courriel: [''],
site: [''],
telephone: [''],
datFondation: [''],
idTypeProprietaire: [''],
idSecteurActivite: [''],
statut: [''],
UtilsCreation: [''],

  selectedPmeId: ['']
}, { validators: [this.passwordMatchValidator, , this.minAgeValidator, this.minDateValidator] });
this.setupProprietaireValidators();

  }


  
setupProprietaireValidators() {
  this.signupForm.get('isProprietaire')?.valueChanges.subscribe(isPro => {
    const proprietaireFields = [
      'nomAbreger', 'nomComplet', 'numFiscal', 'adresse', 'ville', 'pays',
      'nomContact', 'courriel', 'telephone', 'datFondation',
      'idTypeProprietaire', 'idSecteurActivite', 'statut'
    ];


    for (const field of proprietaireFields) {
      const control = this.signupForm.get(field);
      if (!control) continue;

      //if (isPro) {
        control.setValidators([Validators.required]);
     // } /*else {
        control.clearValidators();
     // }

      control.updateValueAndValidity();
        console.log(
    `Field: ${field}`,
    'Has Required:', !!control.hasValidator?.(Validators.required),
    'Errors:', control.errors,
    'Valid:', control.valid
  );
    }
  });
}

private applyProprietaireValidators(): void {
  const proprietaireFields = [
    'nomAbreger', 'nomComplet', 'numFiscal', 'adresse', 'ville', 'pays',
    'nomContact', 'courriel', 'telephone', 'datFondation',
    'idTypeProprietaire', 'idSecteurActivite', 'statut'
  ];

  for (const field of proprietaireFields) {
    const control = this.signupForm.get(field);
    if (!control) continue;


      control.setValidators([Validators.required]);


    control.updateValueAndValidity();

    console.log(
      `Field: ${field}`,
      'Has Required:', !!control.hasValidator?.(Validators.required),
      'Errors:', control.errors,
      'Valid:', control.valid
    );
  }
}


  ngOnChanges() {
  if (this.isLoading) {
    this.signupForm.disable(); // disables all controls
  } else {
    this.signupForm.enable(); // re-enables them
  }
}
// Add in SignupComponent:

// For normal users (just one file)
selectedFiles: File[] = [];

// For PME owner, store files separately
justificatifFiles: { [key: string]: File | null } = {
  numFiscal: null,
  nomCompletDate: null,
  adresseVille: null,
  responsableContact: null,
  statutSecteur: null,
};

onFilesSelected(event: Event) {
  const input = event.target as HTMLInputElement;
  if (input.files && input.files.length > 0) {
    this.selectedFiles = Array.from(input.files);
  }
}

onFileChange(event: Event, key: string) {
  const input = event.target as HTMLInputElement;
  if (input.files && input.files.length > 0) {
    this.justificatifFiles[key] = input.files[0];
  } else {
    this.justificatifFiles[key] = null;
  }
}

// Check if required files are selected to proceed to next step
canProceedJustificatifs(): boolean {
  const isProprietaire = this.signupForm.get('isProprietaire')?.value === 'true';
  if (!isProprietaire) {
    return this.selectedFiles.length > 0;
  } else {
    // For PME owner, require all files (or change logic if some optional)
    return Object.values(this.justificatifFiles).every(file => file !== null);
  }
}

// Modify next() and back() to handle step boundaries correctly
next() {
  if (this.step == 4 && !this.canProceedJustificatifs()) return; // prevent next if files missing
  this.step++;
}

back() {
  if (this.step > 1) this.step--;
}





onSubmit(): void {
  if (this.signupForm.invalid) return;

  this.isLoading = true;
  this.serverErrors = [];
  this.result = 'Soumission en cours...';

  const formValue = this.signupForm.value;
  var isProprietaire = formValue.isProprietaire === 'true';

  const formData = new FormData();

  
  
  

  // Append basic user fields
  formData.append('Email', formValue.email);
  formData.append('PhoneNumber', formValue.phoneNumber);
  formData.append('Password', formValue.password);
  formData.append('Birthday', formValue.birthday);
  formData.append('FirstName', formValue.firstName);
  formData.append('LastName', formValue.lastName);
  if (isProprietaire)
  formData.append('RequestedRole', 'GERANT_PME' );
else
  if (this.isAutreSelected)
  switch(this.selectedTypeProprit.code) {
    case 'INV':
      formData.append('RequestedRole', 'INVESTISSEUR');
      isProprietaire = false; 
      break;

    case 'GARN':
      formData.append('RequestedRole', 'GARANT');
      isProprietaire = false; 
      break;
default:
  if (this.selectedTypeProprit?.libelle) {
    // Replace spaces with underscores and uppercase
    const normalizedRole = this.selectedTypeProprit.libelle
      .normalize('NFD')                 // decompose accents
      .replace(/[\u0300-\u036f]/g, '') // remove accent marks
      .replace(/\s+/g, '_')            // spaces → underscores
      .toUpperCase();

    formData.append('RequestedRole', normalizedRole);
  } else {
    formData.append('RequestedRole', 'AUTRE'); // fallback
  }

  isProprietaire = false;
  break;

  }
  else
    formData.append('RequestedRole', 'MODERATEUR_PME');
  formData.append('isProprietaire', isProprietaire.toString());
  formData.append('UtilsCreation', formValue.email);


  if (!isProprietaire && formValue.selectedPmeId) {
    formData.append('SelectedPmeId', formValue.selectedPmeId);
  }

  if (isProprietaire && formValue.nomAbreger) {
    formData.append('PmeData.NomAbreger', formValue.nomAbreger);
    formData.append('PmeData.NomComplet', formValue.nomComplet);
    formData.append('PmeData.NumFiscal', formValue.numFiscal);
    formData.append('PmeData.Adresse', formValue.adresse);
    formData.append('PmeData.Ville', formValue.ville);
    formData.append('PmeData.Pays', formValue.pays);
    formData.append('PmeData.NomContact', formValue.nomContact);
    formData.append('PmeData.Courriel', formValue.courriel);
    formData.append('PmeData.Site', formValue.site);
    formData.append('PmeData.Telephone', formValue.telephone);
    formData.append('PmeData.DatFondation', formValue.datFondation);
    formData.append('PmeData.IdTypeProprietaire', formValue.idTypeProprietaire);
    formData.append('PmeData.IdSecteurActivite', formValue.idSecteurActivite);
    formData.append('PmeData.Statut', formValue.statut);
    formData.append('PmeData.UtilsCreation', formValue.email);
  }

  // Define the mapping from justificatifFiles keys to the exact form labels
const docTypeMap = {
  numFiscal: 'Numéro fiscal (Attestation fiscale / registre fiscal)',
  nomCompletDate: 'Nom complet / Date (Registre de commerce - RNE)',
  adresseVille: 'Adresse / Ville (Justificatif de siège social)',
  responsableContact: 'Responsable / Contact (CIN ou Attestation de nomination)',
  statutSecteur: 'Statut / Secteur (Statut juridique, preuve d’activité)'
} as const;

type DocTypeMapKey = keyof typeof docTypeMap;

  // Append justificatif files with DocumentType metadata
if (!isProprietaire) {
  // Normal user: only one file, DocumentType = "Identite"
  if (this.selectedFiles.length > 0) {
    formData.append('Justificatifs[0].File', this.selectedFiles[0], this.selectedFiles[0].name);
    formData.append('Justificatifs[0].DocumentType', 'Identite');
  }
} else {
  // PME owner: multiple files with DocumentType set to the form labels
  let i = 0;
  for (const key of Object.keys(this.justificatifFiles) as DocTypeMapKey[]) {
    const file = this.justificatifFiles[key];
    if (file) {
      formData.append(`Justificatifs[${i}].File`, file, file.name);
      formData.append(`Justificatifs[${i}].DocumentType`, docTypeMap[key]);
      i++;
    }
  }
}
formData.forEach((value, key) => {
  
});




  this._authService.signup(formData).subscribe({
    next: () => {
      this.result = 'Votre demande a été soumise avec succès !';
      this.isLoading = false;
      this.step = 5; // Confirm step
    },
    error: (err) => {
      this.isLoading = false;
      this.serverErrors = [];

      if (err.status === 400) {
        if (err.error?.errors) {
          const validationErrors = Object.values(err.error.errors).flat();
          this.serverErrors.push(...(validationErrors as string[]));
        }

        if (err.error?.erreurs) {
          this.serverErrors.push(...err.error.erreurs);
        }

        if (err.error?.message) {
          this.serverErrors.push(err.error.message);
        }
      } else if (err.error?.message) {
        this.serverErrors = [err.error.message];
      } else {
        this.serverErrors = ['Une erreur inattendue s’est produite.'];
      }

      this.serverErrors = [...new Set(this.serverErrors)];
    }
  });
}


  

/*
beforeJustif() {
  

  const isProprietaire = this.signupForm.get('isProprietaire')?.value === 'true';


  // Case 1: Proprietaire → must check PME
  if (isProprietaire) {
    this.checkPmeName();
    return;
  }

  // Case 2: Autre but NOT (GARANT or INVESTISSEUR) → skip PME check
  if (this.isAutreSelected) {
    this.checkPmeName();
    this.step++;
    return;
  }

  // Case 3: Normal moderateur → check PME
  if (!this.isAutreSelected && 
      !(this.selectedTypeProprit?.code === 'GARN' || this.selectedTypeProprit?.code === 'INV')) {
    this.checkPmeName();
  } else {
    this.step++;
  }
}*/

beforeJustif(): void {
  const isProprietaire = this.signupForm.get('isProprietaire')?.value;
  
  if (isProprietaire === 'true') {
    this.applyProprietaireValidators();
    
    this.handleProprietaire();
  } 
  else if (isProprietaire === 'false' && !this.isAutreSelected) {
    // Case 2: Rejoindre une entreprise
    
    this.handleRejoindreEntreprise();
  } 
  else if (isProprietaire === 'false' && this.isAutreSelected) {
    // Case 3: Autre
    
    this.handleAutre();
  }
}

handleProprietaire(): void {
  if (this.pmeStatus !== 'valid') {
    this.step++;
  }
}

handleRejoindreEntreprise(): void {
    if (this.pmeStatus === 'valid') {
    this.step++;
  }
}

handleAutre(): void {
  this.step++;
}



  
togglePasswordVisibility() {
  this.showPassword = !this.showPassword;
}

toggleConfirmPasswordVisibility() {
  this.showConfirmPassword = !this.showConfirmPassword;
}





   passwordMatchValidator(form: FormGroup) {
  const password = form.get('password')?.value;
  const confirmPassword = form.get('confirmpassword')?.value;
  return password === confirmPassword ? null : { passwordMismatch: true };
}

 minAgeValidator(form: FormGroup) {
  const birthday = form.get('birthday')?.value;
  if (!birthday) return null;

  const today = new Date();
  const birthDate = new Date(birthday);
  let age = today.getFullYear() - birthDate.getFullYear();
  const m = today.getMonth() - birthDate.getMonth();
  if (m < 0 || (m === 0 && today.getDate() < birthDate.getDate())) {
    age--;
  }

  return age >= 18 ? null : { minAge: { requiredAge: 18, actualAge: age } };
}

// Validator to ensure datFondation is at least 1 day old
 minDateValidator(form: FormGroup) {
  const datFondation = form.get('datFondation')?.value;
  if (!datFondation) return null;

  const today = new Date();
  const date = new Date(datFondation);
  const minDate = new Date(today);
  minDate.setDate(today.getDate() - 1); // at least 1 day ago

  return date <= minDate ? null : { minDate: { requiredDaysAgo: 1, actualDate: date } };
}


}



import { Pipe, PipeTransform } from '@angular/core';

@Pipe({
  name: 'filterByInstitution'
})
export class FilterByInstitutionPipe implements PipeTransform {
  transform(list: any[], isAutreSelected: boolean): any[] {
    if (!list) return [];
    return list.filter(item => 
      isAutreSelected ? item.institution === false : item.institution === true
    );
  }
}
