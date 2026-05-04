using System.ComponentModel;

namespace PFPME.Helpers.Enums
{
    /// <summary>
    /// Enum résultat
    /// </summary>
    public enum DbResult
    {
        [Description("Sauvegarde avec succes")]
        SUCCES,
        [Description("Sauvegarde avec erreur")]
        ERROR,
        [Description("Violation de la contrainte unique")]
        UNIQUE_CONSTRAINT_VIOLATION,
    }
}