import { Statut } from './statut.model';

export interface TypeActif {
  id: number; // Id
  code: string; // Code
  libelle: string; // Libelle
  description?: string; // Description (optionnel)
  objetGroup: string; // ObjetGroup
  dahCreation: Date; // DahCreation
  utilsCreation: string; // UtilsCreation
  dahModification?: Date; // DahModification (optionnel)
  utilsModification?: string; // UtilsModification (optionnel)
  peutEtreVisualise: boolean; // PeutEtreVisualise
  peutEtreModifie: boolean; // PeutEtreModifie
  peutEtreSupprime: boolean; // PeutEtreSupprime
  libObjetGroup: string; // LibObjetGroup (calculé côté backend)
  objetGroupNavigation: Statut; // ObjetGroupNavigation
}
