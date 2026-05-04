import { Actif } from "./actif.model";
import { StandardToken } from "./StandardToken.model";

export interface SmartContract {
  id: number; // Id
  idContractOrigin?: number; // IdContractOrigin (optionnel)
  adresseContrat: string; // Adresse du contrat
  blockchainNetwork: string; // Réseau blockchain
  endpoint: string; // Endpoint
  description?: string; // Description (optionnel)
  dahCreation: Date; // DahCreation
  utilsCreation: string; // UtilsCreation
  dahModification?: Date; // DahModification (optionnel)
  utilsModification?: string; // UtilsModification (optionnel)
  peutEtreVisualise: boolean; // PeutEtreVisualise
  peutEtreModifie: boolean; // PeutEtreModifie
  peutEtreSupprime: boolean; // PeutEtreSupprime

  // Relations
  contractOrigin?: SmartContract; // Contrat d'origine (optionnel)
  contractLie?: SmartContract; // Contrat lié (optionnel)
  standards: StandardToken[]; // Liste des standards de tokens
  actifs: Actif[]; // Liste des actifs associés
}
