using System.ComponentModel;

namespace PFPME.Helpers.Enums
{
    /// <summary>
    /// Objet de regroupement des statuts
    /// </summary>
    enum ObjetGroupStatut
    {
        [Description("Statut générale")]
        OBJ_STAT_TOUT,
        [Description("Statut des actifs")]
        OBJ_STAT_ACTIFS_PME,
        [Description("Statut des tokens")]
        OBJ_STAT_TOKEN,
        [Description("Statut de fractionnement des tokens")]
        OBJ_STAT_FRACTN_TOKEN,
        [Description("Statut des types de transaction")]
        OBJ_STAT_TRANST_ACTIF,
        [Description("Statut des types de l'actif")]
        OBJ_STAT_TYPE_ACTIF
    }
}