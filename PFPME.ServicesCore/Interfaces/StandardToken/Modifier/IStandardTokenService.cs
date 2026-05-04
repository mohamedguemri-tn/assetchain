using PFPME.Helpers.Enums;
using PFPME.Models.Envoyer;

namespace PFPME.ServicesCore.Interfaces.StandardToken.Modifier
{
    public interface IStandardTokenService
    {
        Task<DbResult> Modifier(StandardTokenModel model);
        Task<DbResult> Modifier(List<StandardTokenModel> models);
    }
}