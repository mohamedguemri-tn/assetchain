using PFPME.Persistence.Entities.Bases;

namespace PFPME.Persistence.Entities
{
    public partial class PFPmeParmtBlkChn : Entite
    {
        public int Id { get; set; }
        public string ObjGroup { get; set; }
        public string ParamKey { get; set; }
        public string ParamValue { get; set; }
        public string? DesParam { get; set; } = string.Empty;
    }
}