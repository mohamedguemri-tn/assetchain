using AutoMapper;
using Microsoft.Extensions.Logging;
using PFPME.Persistence.Interfaces;
using PFPME.ServicesCore.Interfaces.Fractionnement.Modifier;

namespace PFPME.ServicesCore.Services.Fractionnement.Modifier
{
    /// <summary>
    /// Initialise une nouvelle instance
    /// </summary>
    /// <param name="logger">Interface Logger</param>
    /// <param name="unitOfWork">Interface Unit of Work</param>
    /// <param name="mapper">Interface Mapper</param>
    public class FractionnementTokenService(
        ILogger<FractionnementTokenService> logger,
        IUnitOfWork unitOfWork,
        IMapper mapper) : IFractionnementTokenService
    {
        /// <summary>
        /// Interfaces
        /// </summary>
        private readonly ILogger<FractionnementTokenService> _logger = logger;
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        private readonly IMapper _mapper = mapper;

    }
}