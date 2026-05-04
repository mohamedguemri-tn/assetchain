namespace PFPME.Helpers
{
    public class Constante
    {
        public const int SqlServerViolationOfUniqueConstraint = 2627;

        public const string TrueString = "Oui";
        public const string FalseString = "Non";

        public const string COD_PME = "PME";
        public const string COD_GARNT = "GAR";
        public const string COD_INV = "INV";
        public const string COD_BIF = "BIF";
        public const string COD_PRL = "PRL";
        public const string COD_AUT = "AUT";
        public const string COD_FSRV = "FSRV";
        public static readonly string[] COD_INVS = [ "INV", "BIF", "PRL" ];

        public const string OBJ_STAT_TOUT = "STAT_TOUT";
        public const string OBJ_STAT_ACTIFS_PME = "STAT_ACTIFS_PME";
        public const string OBJ_STAT_NFT = "STAT_NFT";
        public const string OBJ_STAT_FRACTN_NFT = "STAT_FRACTN_NFT";
        public const string OBJ_STAT_TRANST_ACTIF = "STAT_TRANST_ACTIF";
        public const string OBJ_STAT_TYPE_ACTIF = "STAT_TYPE_ACTIF";

        public const string COD_STAT_TOUT_ACTIF = "TAC";
        public const string COD_STAT_TOUT_INACTIF = "TIN";
    }
}