import { Proprietaire } from "./proprietaire.model";
import { SmartContract } from "./smartcontract.model";
import { Statut } from "./statut.model";
import { Token } from "./token.model";
import { TypeActif } from "./type-actif.model";


export interface Actif {
  id: number; // Id
  idPme: number; // IdPme
  idGarant: number; // IdGarant
  idType: number; // IdType
  idSmartContract?:string; // IdSmartContract (optionnel)
  nom: string; // Nom
  description?: string; // Description (optionnel)
  datAcquisition?: Date; // DatAcquisition (optionnel)
  nbrUnite: number; // NbrUnite
  valUnitaire: number; // ValUnitaire
  localisation?: string; // Localisation (optionnel)
  statut: string; // Statut
  dahCreation: Date; // DahCreation
  utilsCreation: string; // UtilsCreation
  dahModification?: Date; // DahModification (optionnel)
  utilsModification?: string; // UtilsModification (optionnel)
  peutEtreVisualise: boolean; // PeutEtreVisualise
  peutEtreModifie: boolean; // PeutEtreModifie
  peutEtreSupprime: boolean; // PeutEtreSupprime
  libelleStatut: string; // LibelleStatut (calculé côté serveur)


  pmeNavigation?: Proprietaire; // Relation avec ProprietaireModel (optionnel)
  garantNavigation?: Proprietaire; // Relation avec ProprietaireModel (optionnel)
  typeNavigation?: TypeActif; // Relation avec TypeActifModel (optionnel)
  statutNavigation?: Statut; // Relation avec StatutModel (optionnel)
  smartContractNavigation?: SmartContract; // Relation avec SmartContractModel (optionnel)

  // Jointure avec Token
  //tokenId?: number; // ID de référence vers le Token (optionnel si non tokenisé)
  //token?: Token;    // Relation complète vers le Token

  ////// Champs dénormalisés pour accès facile
  //tokenTxHash?: string;      // Transaction de tokenisation
  //tokenContractAddress?: string; // Adresse du contrat
  //tokenStandard?: string;    // Standard (ERC20/ERC721)
}
