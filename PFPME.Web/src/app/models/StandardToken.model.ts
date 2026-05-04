import { SmartContract } from "./smartcontract.model";

export interface StandardToken {
  id: number; // Id
  idSmartContract: number; // IdSmartContract
  standard: string; // Standard
  description?: string; // Description (optionnel)
  dahCreation: Date; // DahCreation
  utilsCreation: string; // UtilsCreation
  dahModification?: Date; // DahModification (optionnel)
  utilsModification?: string; // UtilsModification (optionnel)
  peutEtreVisualise: boolean; // PeutEtreVisualise
  peutEtreModifie: boolean; // PeutEtreModifie
  peutEtreSupprime: boolean; // PeutEtreSupprime

  // Relations
  smartContractNavigation: SmartContract; // Relation avec SmartContractModel
}
