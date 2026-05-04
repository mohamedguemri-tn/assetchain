using AutoMapper;
using Microsoft.Extensions.Logging;
using PFPME.Helpers.Enums;
using PFPME.Models.Envoyer;
using PFPME.Persistence.Entities;
using PFPME.Persistence.Interfaces;
using PFPME.ServicesCore.Interfaces.Token.Supprimer;
using System.Data;

namespace PFPME.ServicesCore.Services.Token.Supprimer
{
    /// <summary>
    /// Initialise une nouvelle instance
    /// </summary>
    /// <param name="logger">Interface Logger</param>
    /// <param name="unitOfWork">Interface Unit of Work</param>
    /// <param name="mapper">Interface Mapper</param>
    public class TokenService(
        ILogger<TokenService> logger,
        IUnitOfWork unitOfWork,
        IMapper mapper) : ITokenService
    {
        /// <summary>
        /// Interfaces
        /// </summary>
        private readonly ILogger<TokenService> _logger = logger;
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        private readonly IMapper _mapper = mapper;

        public async Task<DbResult> Supprimer(TokenModel model)
        {
            _logger.LogInformation($"Suppretion d'un Token");
            DbResult result = DbResult.ERROR;
            try
            {
                var modelMap = _mapper.Map<PFPmeToken>(model);
                _unitOfWork.PFPmeTokenRepository.Supprimer(modelMap);
                result = await _unitOfWork.SaveChangesAsyncExceptionHandler();
            }
            catch (DataException e)
            {
                result = DbResult.ERROR;
                _logger.LogError(e, e.Message);
            }
            return result;
        }

        public async Task<DbResult> Supprimer(int id)
        {
            _logger.LogInformation($"Suppretion d'un Token avec l'Id {id}");
            DbResult result = DbResult.ERROR;
            try
            {
                var modelMap = await _unitOfWork.PFPmeTokenRepository.FirstOrDefaultAsync(_ => _.Id == id);
                _unitOfWork.PFPmeTokenRepository.Supprimer(modelMap);
                result = await _unitOfWork.SaveChangesAsyncExceptionHandler();
            }
            catch (DataException e)
            {
                result = DbResult.ERROR;
                _logger.LogError(e, e.Message);
            }
            return result;
        }
    }
}