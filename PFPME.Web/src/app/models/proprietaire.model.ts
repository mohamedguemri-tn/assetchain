import { TypeProprietaire } from './type-proprietaire.model';
import { SecteurActivite } from './secteur-activite.model';
import { Statut } from './statut.model';

export interface Proprietaire {
  id: number; // Id
  nomAbreger: string; // NomAbreger
  nomComplet: string; // NomComplet
  numFiscal: string; // NumFiscal
  peutGererToken?: boolean; // PeutGererToken (optionnel)
  idTypeProprietaire: number; // IdTypeProprietaire
  idSecteurActivite: number; // IdSecteurActivite
  adresse?: string; // Adresse (optionnel)
  ville?: string; // Ville (optionnel)
  pays?: string; // Pays (optionnel)
  nomContact?: string; // NomContact (optionnel)
  courriel?: string; // Courriel (optionnel)
  site?: string; // Site (optionnel)
  telephone?: string; // Telephone (optionnel)
  datFondation?: Date; // DatFondation (optionnel)
  statut: string; // Statut
  dahCreation: Date; // DahCreation
  utilsCreation: string; // UtilsCreation
  dahModification?: Date; // DahModification (optionnel)
  utilsModification?: string; // UtilsModification (optionnel)
  peutEtreVisualise: boolean; // PeutEtreVisualise
  peutEtreModifie: boolean; // PeutEtreModifie
  peutEtreSupprime: boolean; // PeutEtreSupprime
  libelleStatut: string; // LibelleStatut (calculé côté backend)
  estPme: boolean; // EstPme (calculé côté backend)
  estGarant: boolean; // EstGarant (calculé côté backend)
  estInvestisseur: boolean; // EstInvestisseur (calculé côté backend)
  typeProprietaireNavigation: TypeProprietaire; // TypeProprietaireNavigation
  secteurActiviteNavigation: SecteurActivite; // SecteurActiviteNavigation
  statutNavigation: Statut; // StatutNavigation
  isApproved?: boolean; // IsApproved (optionnel)


  //walletAddress: string;
}
