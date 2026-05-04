import { Actif } from './actif.model';
import { Statut } from './statut.model';

export interface TransactionActif {
  id: number; // Id
  idActif: number; // IdActif
  dahTransaction: Date; // DahTransaction
  nomConcerne?: string; // NomConcerne (optionnel)
  montant: number; // Montant
  description?: string; // Description (optionnel)
  typeTransaction: string; // TypeTransaction
  dahCreation: Date; // DahCreation
  utilsCreation: string; // UtilsCreation
  dahModification?: Date; // DahModification (optionnel)
  utilsModification?: string; // UtilsModification (optionnel)
  libTypeTransaction: string; // LibTypeTransaction (calculé côté backend)
  actifNavigation: Actif; // ActifNavigation
  typeTransactionNavigation: Statut; // TypeTransactionNavigation
}
