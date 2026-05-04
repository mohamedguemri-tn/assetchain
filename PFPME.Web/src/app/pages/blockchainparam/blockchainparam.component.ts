import { Component, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, FormsModule, ReactiveFormsModule, Validators } from '@angular/forms';
import { ParamBlockchainService } from '../../services/blockchainparam/blkchn-paramt.service';
import { ParamBlockchain } from '../../models/parm-blockchain.model';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { ToastrService } from 'ngx-toastr';

@Component({
  selector: 'app-param-blockchain',
  standalone: true,
  imports: [ReactiveFormsModule, FormsModule, CommonModule, RouterModule],
  templateUrl: './blockchainparam.component.html',
  styleUrls: ['./blockchainparam.component.css'],
})
export class ParamBlockchainComponent implements OnInit {
  paramBlockchains: ParamBlockchain[] = [];
  pagedParamBlockchains: ParamBlockchain[] = [];
  currentPage = 1;
  itemsPerPage = 10;
  totalPages = 1;
  searchTerm: string = '';

  showEditForm: boolean = false;
  selectedParam: ParamBlockchain | null = null;
  editForm: FormGroup;
  showAddForm: boolean = false;
  isLoading: boolean = false;

  constructor(
    private fb: FormBuilder,
    private paramBlockchainService: ParamBlockchainService
  ) {
    this.editForm = this.fb.group({
      objetGroup: ['', Validators.required],
      cle: ['', Validators.required],
      valeur: ['', Validators.required],
      description: [''],
    });
  }

  ngOnInit(): void {
    this.loadParamBlockchains();
  }

  private loadParamBlockchains(): void {
    this.isLoading = true;
    this.paramBlockchainService.getAllParamBlockchain().subscribe({
      next: (data) => {
        this.paramBlockchains = data;
        this.applyFilter();
        this.isLoading = false;
      },
      error: (err) => {
        alert('Erreur lors du chargement des paramètres');
        this.isLoading = false;
      },
    });
  }

  addParamBlockchain(): void {
    this.showAddForm = true;

    // Supprimer le contrôle d'ID s'il existe
    if (this.editForm.contains('id')) {
      this.editForm.removeControl('id');
    }

    this.editForm.reset();
  }

  onAddSubmit(): void {
    if (this.editForm.valid) {
      const newParam: ParamBlockchain = {
        id: 0,
        ...this.editForm.value,
      };

      this.paramBlockchainService.addParamBlockchain(newParam).subscribe({
        next: () => {
          alert('Paramètre ajouté avec succès');
          this.loadParamBlockchains();
          this.cancelAdd();
        },
        error: (err) => {
          alert('Erreur lors de l\'ajout du paramètre');
        },
      });
    }
  }

  cancelAdd(): void {
    this.showAddForm = false;
    this.editForm.reset();
  }

  editParamBlockchain(param: ParamBlockchain): void {
    this.selectedParam = param;
    this.showEditForm = true;

    // Ajout d'un contrôle pour l'ID s'il n'existe pas déjà
    if (!this.editForm.contains('id')) {
      this.editForm.addControl('id', this.fb.control(param.id));
    } else {
      this.editForm.get('id')?.setValue(param.id);
    }

    this.editForm.patchValue({
      objetGroup: param.objetGroup,
      cle: param.cle,
      valeur: param.valeur,
      description: param.description,
    });
  }

  onEditSubmit(): void {
    if (this.editForm.valid && this.selectedParam) {
      const updatedParam: ParamBlockchain = {
        ...this.selectedParam,
        ...this.editForm.value,
      };

      this.paramBlockchainService.updateParamBlockchain(updatedParam).subscribe({
        next: () => {
          alert('Paramètre mis à jour avec succès');
          this.loadParamBlockchains();
          this.cancelEdit();
        },
        error: (err) => {
          alert('Erreur lors de la mise à jour du paramètre');
        },
      });
    }
  }

  cancelEdit(): void {
    this.showEditForm = false;
    this.selectedParam = null;

    // Supprimer le contrôle d'ID s'il existe
    if (this.editForm.contains('id')) {
      this.editForm.removeControl('id');
    }

    this.editForm.reset();
  }

  deleteParamBlockchain(id: number): void {
    if (confirm('Êtes-vous sûr de vouloir supprimer ce paramètre ?')) {
      this.paramBlockchainService.deleteParamBlockchainById(id).subscribe({
        next: () => {
          alert('Paramètre supprimé avec succès');
          this.loadParamBlockchains();
        },
        error: (err) => {
          alert('Erreur lors de la suppression du paramètre');
        },
      });
    }
  }

  private updatePagination(): void {
    this.totalPages = Math.ceil(this.paramBlockchains.length / this.itemsPerPage);
    const startIndex = (this.currentPage - 1) * this.itemsPerPage;
    const endIndex = startIndex + this.itemsPerPage;
    this.pagedParamBlockchains = this.paramBlockchains.slice(startIndex, endIndex);
  }

  nextPage(): void {
    if (this.currentPage < this.totalPages) {
      this.currentPage++;
      this.updatePagination();
    }
  }

  previousPage(): void {
    if (this.currentPage > 1) {
      this.currentPage--;
      this.updatePagination();
    }
  }

  applyFilter(): void {
    if (this.searchTerm.trim() === '') {
      this.pagedParamBlockchains = this.paramBlockchains;
    } else {
      this.pagedParamBlockchains = this.paramBlockchains.filter(
        (param) =>
          param.cle.toLowerCase().includes(this.searchTerm.toLowerCase()) ||
          param.valeur.toLowerCase().includes(this.searchTerm.toLowerCase()) ||
          param.description?.toLowerCase().includes(this.searchTerm.toLowerCase())
      );
    }
    this.updatePagination();
  }
}
