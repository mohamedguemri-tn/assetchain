import { Statut } from './statut.model';
import { Proprietaire } from './proprietaire.model';

export interface SecteurActivite {
  id : number; // Optionnel, car absent dans la requête POST
  code: string;
  libelle: string;
  description: string;
  statut: string;
  dahCreation: string; // Date au format ISO 8601
  utilsCreation: string;
  dahModification?: string | null; // Optionnel
  utilsModification?: string | null; // Optionnel
  peutEtreVisualise?: boolean; // Optionnel
  peutEtreModifie?: boolean; // Optionnel
  peutEtreSupprime?: boolean; // Optionnel
  libelleStatut?: string; // Optionnel
  statutNavigation?:Statut,
  proprietaires?: any[]; // Optionnel
}

