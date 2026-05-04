using PFPME.Helpers.Persistence;
using PFPME.Persistence.Entities.Bases;

namespace PFPME.Persistence.Entities
{
    public partial class PFPmeToken : Entite, IAuditableEntity
    {
        public int Id { get; set; }
        public int IdeSmartContract { get; set; }
        public decimal ValPourctActif { get; set; }
        public decimal ValToken { get; set; }
        public string TokenUri { get; set; }
        public string BlkChnAdres { get; set; }
        public string CodStat { get; set; }
        public DateTime DahCretn { get; set; }
        public string UtilsCretn { get; set; }
        public DateTime? DahModfc { get; set; }
        public string UtilsModfc { get; set; } = string.Empty;
        public virtual required PFPmeSmartContract IdeSmartContractNavigation { get; set; }
        public virtual PFPmeParmtStat CodStatNavigation { get; set; }

        public ICollection<PFPmeFractnToken>? PFPmeFractnTokens { get; set; } = new List<PFPmeFractnToken>();
    }
}