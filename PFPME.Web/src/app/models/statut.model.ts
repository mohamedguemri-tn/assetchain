export interface Statut {
  code: string;
  objetGroup: string;
  libelle: string;
  description: string;
  ordreAffichage: number;
  dahCreation: string;
  utilsCreation: string;
  dahModification?: string | null;
  utilsModification?: string | null;
  peutEtreVisualise: boolean;
  peutEtreModifie: boolean;
  peutEtreSupprime: boolean;
}
