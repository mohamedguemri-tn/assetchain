import { SmartContract } from './smartcontract.model';
import { Statut } from './statut.model';
import { FractionToken } from './fraction-token.model';
import { Actif } from './actif.model';
import { StandardToken } from './StandardToken.model';

export interface Token {
  id: number; // Id
  idSmartContract: number; // IdSmartContract
  valPourctActif: number; // ValPourctActif
  valToken: number; // ValToken
  uriToken: string; // UriToken
  adresseBlockchain: string; // AdresseBlockchain
  statut: string; // Statut
  dahCreation: Date; // DahCreation
  utilsCreation: string; // UtilsCreation
  dahModification?: Date; // DahModification (optionnel)
  utilsModification?: string; // UtilsModification (optionnel)
  peutEtreVisualise: boolean; // PeutEtreVisualise
  peutEtreModifie: boolean; // PeutEtreModifie
  peutEtreSupprime: boolean; // PeutEtreSupprime
  libelleStatut: string; // LibelleStatut (calculé côté backend)
  smartContractNavigation: SmartContract; // SmartContractNavigation
  statutNavigation: Statut; // StatutNavigation
  fractions?: FractionToken[]; // Fractions (optionnel)

  //// Jointure vers l'Actif
  //actifId: number;          // ID de l'actif tokenisé
  //actif?: Actif;            // Relation complète

  //// Relation vers StandardToken
  //standardTokenId: number;
  //standardToken?: StandardToken;
}
