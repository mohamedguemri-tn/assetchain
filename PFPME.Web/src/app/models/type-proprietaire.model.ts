export interface TypeProprietaire {
  id: number;
  code: string; // Code
  libelle: string; // Libelle
  peutGererActif?: boolean; // PeutGererActif (optionnel)
  description?: string; // Description (optionnel)
  dahCreation: Date; // Date de création
  utilsCreation: string; // Utilisateur de création
  dahModification?: Date | null; // Date de modification (optionnel, peut être null)
  utilsModification?: string | null; // Utilisateur de modification (optionnel, peut être null)
  peutEtreVisualise?: boolean; // PeutEtreVisualise (optionnel)
  peutEtreModifie?: boolean; // PeutEtreModifie (optionnel)
  peutEtreSupprime?: boolean; // PeutEtreSupprime (optionnel)
  proprietaires?: any[]; // Liste des propriétaires (optionnel)
}
