namespace PFPME.Models.Obtenir
{
    public class ProprietairePmeModel : ProprietaireModel
    {
        public List<ActifModel>? Actifs { get; set; } = new List<ActifModel>();
        public List<ActifModel>? ActifsGarant { get; set; } = new List<ActifModel>();
    }
}