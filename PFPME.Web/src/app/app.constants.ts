 const API_BASE_URLS = {
  READ: "https://localhost:7201/api",
  WRITE: "https://localhost:7202/api",
  DELETE: "https://localhost:7203/api"
};

export const STAT_TOUT = 'STAT_TOUT';
export const STAT_ACTIFS_PME = 'STAT_ACTIFS_PME';
export const STAT_TYPE_ACTIF = 'STAT_TYPE_ACTIF';
export const STAT_TRANST_ACTIF = 'STAT_TRANST_ACTIF';
export const API_ENDPOINTS = {
  OBTENIR_TOUS: "/obtenir-tous",
  OBTENIR_PAR_ID: "/obtenir",
  AJOUTER: "/ajouter",
  MODIFIER: "/modifier",
  OBTENIR_PAR_NUM_FISCAL: "obtenir-num-fiscal",
  SUPPRIMER: "/supprimer",
  VIEW: "/view",
  DOWNLOAD: "/download"

};

export const API_SECTEUR_ACTIVITE = {
  READ: `${API_BASE_URLS.READ}/SecteurActivite`,
  WRITE: `${API_BASE_URLS.WRITE}/SecteurActivite`,
  DELETE: `${API_BASE_URLS.DELETE}/SecteurActivite`
};


export const API_TYPE_PROPRIETAIRE = {
  READ: `${API_BASE_URLS.READ}/TypeProprietaire`,
  WRITE: `${API_BASE_URLS.WRITE}/TypeProprietaire`,
  DELETE: `${API_BASE_URLS.DELETE}/TypeProprietaire`
};


export const API_Statut = {
  READ: `${API_BASE_URLS.READ}/Statut`,
  WRITE: `${API_BASE_URLS.WRITE}/Statut`,
  DELETE: `${API_BASE_URLS.DELETE}/Statut`
};

export const API_TYPE_Actif = {
  READ: `${API_BASE_URLS.READ}/TypeActif`,
  WRITE: `${API_BASE_URLS.WRITE}/TypeActif`,
  DELETE: `${API_BASE_URLS.DELETE}/TypeActif`
};



export const API_Paramblckchain = {
  READ: `${API_BASE_URLS.READ}/Parametre`,
  WRITE: `${API_BASE_URLS.WRITE}/Parametre`,
  DELETE: `${API_BASE_URLS.DELETE}/Parametre`
};

export const API_Actif = {
  READ: `${API_BASE_URLS.READ}/Actif`,
  WRITE: `${API_BASE_URLS.WRITE}/Actif`,
  DELETE: `${API_BASE_URLS.DELETE}/Actif`
};

export const API_Justificatif = {
  READ: `${API_BASE_URLS.READ}/Justificatif`,
  WRITE: `${API_BASE_URLS.WRITE}/Justificatif`,
  DELETE: `${API_BASE_URLS.DELETE}/Justificatif`
};

export const API_Proprietaire = {
  READ: `${API_BASE_URLS.READ}/Proprietaire`,
  WRITE: `${API_BASE_URLS.WRITE}/Proprietaire`,
  DELETE: `${API_BASE_URLS.DELETE}/Proprietaire`
}

export const API_Transactionactif = {
  READ: `${API_BASE_URLS.READ}/TransactionActif`,
  WRITE: `${API_BASE_URLS.WRITE}/TransactionActif`,
  DELETE: `${API_BASE_URLS.DELETE}/TransactionActif`
}


export const API_Investment = {
  READ: `${API_BASE_URLS.READ}/Investment`,
  WRITE: `${API_BASE_URLS.WRITE}/Investment`,
  DELETE: `${API_BASE_URLS.DELETE}/Investment`
}


