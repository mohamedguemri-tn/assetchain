import { Token } from './token.model';
import { Statut } from './statut.model';

export interface FractionToken {
  id: number; // Id
  idToken: number; // IdToken
  numUnite: number; // NumUnite
  valUnitaire: number; // ValUnitaire
  adresseBlockchain: string; // AdresseBlockchain
  transactionHash?: string; // TransactionHash (optionnel)
  description?: string; // Description (optionnel)
  statut: string; // Statut
  dahCreation: Date; // DahCreation
  utilsCreation: string; // UtilsCreation
  dahModification?: Date; // DahModification (optionnel)
  utilsModification?: string; // UtilsModification (optionnel)
  peutEtreVisualise: boolean; // PeutEtreVisualise
  peutEtreModifie: boolean; // PeutEtreModifie
  peutEtreSupprime: boolean; // PeutEtreSupprime
  libelleStatut: string; // LibelleStatut (calculé côté backend)
  tokenNavigation: Token; // TokenNavigation
  statutNavigation: Statut; // StatutNavigation
}
