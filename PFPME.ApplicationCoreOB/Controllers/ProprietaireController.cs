using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using PFPME.Models.Obtenir;
using O = PFPME.ServicesCore.Interfaces.Proprietaire.Obtenir;

namespace PFPME.ApplicationCoreOB.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProprietaireController(O.IProprietaireService sObtenir) : ControllerBase
    {
        private readonly O.IProprietaireService _sObtenir = sObtenir;

        [HttpGet(Helpers.ConstanteAPI.Obtenir + "/{id}")]
        public async Task<IActionResult> Obtenir(int id)
        {
            var result = await _sObtenir.Obtenir(id);
            if (result == null) return Result.NotFound($"{this.GetType().Name}.{Helpers.ConstanteAPI.Obtenir}", id);

            return Ok(result);
        }

        [AllowAnonymous]
        [HttpGet("obtenir-num-fiscal/{num}")]
        public async Task<IActionResult> CheckByNumFiscal(string num)
        {
            var result = await _sObtenir.ObtenirParNumFiscal(num);

            if (result == null)
                return NotFound();

            return Ok(result);
        }

        [HttpGet(Helpers.ConstanteAPI.Obtenir + "-pme/{id}")]
        public async Task<IActionResult> ObtenirPme(int id)
        {
            var result = await _sObtenir.ObtenirPme(id);
            if (result == null) return Result.NotFound($"{this.GetType().Name}.{Helpers.ConstanteAPI.Obtenir}-pme", id);

            return Ok(result);
        }

        [HttpGet(Helpers.ConstanteAPI.Obtenir + "-garant/{id}")]
        public async Task<IActionResult> ObtenirGarant(int id)
        {
            var result = await _sObtenir.ObtenirGarant(id);
            if (result == null) return Result.NotFound($"{this.GetType().Name}.{Helpers.ConstanteAPI.Obtenir}-garant", id);

            return Ok(result);
        }

        [HttpGet(Helpers.ConstanteAPI.Obtenir + "-investisseur/{id}")]
        public async Task<IActionResult> ObtenirInvestisseur(int id)
        {
            var result = await _sObtenir.ObtenirInvestisseur(id);
            if (result == null) return Result.NotFound($"{this.GetType().Name}.{Helpers.ConstanteAPI.Obtenir}-investisseur", id);

            return Ok(result);
        }

        [HttpGet(Helpers.ConstanteAPI.ObtenirTous)]
        public async Task<IActionResult> ObtenirTous()
        {
            var result = await _sObtenir.ObtenirTous();
            if (result == null || result.Count == 0) return Result.NotFound($"{this.GetType().Name}.{Helpers.ConstanteAPI.ObtenirTous}");

            return Ok(result);
        }

        [HttpGet(Helpers.ConstanteAPI.Obtenir + "-pmes")]
        public async Task<IActionResult> ObtenirPmes()
        {
            var result = await _sObtenir.ObtenirPmes();
            if (result == null || result.Count == 0) return Result.NotFound($"{this.GetType().Name}.{Helpers.ConstanteAPI.Obtenir}-pmes");

            return Ok(result);
        }

        [HttpGet(Helpers.ConstanteAPI.Obtenir + "-garants")]
        public async Task<IActionResult> ObtenirGarants()
        {
            var result = await _sObtenir.ObtenirGarants();
            if (result == null || result.Count == 0) return Result.NotFound($"{this.GetType().Name}.{Helpers.ConstanteAPI.Obtenir}-garants");

            return Ok(result);
        }

        [HttpGet(Helpers.ConstanteAPI.Obtenir + "-investisseurs")]
        public async Task<IActionResult> ObtenirInvestisseurs()
        {
            var result = await _sObtenir.ObtenirInvestisseurs();
            if (result == null || result.Count == 0) return Result.NotFound($"{this.GetType().Name}.{Helpers.ConstanteAPI.Obtenir}-investisseurs");

            return Ok(result);
        }

        [HttpGet("obtenir-par-nom/{nomAbreger}")]
        public async Task<IActionResult> ObtenirParNom(string nomAbreger)
        {
            var result = await _sObtenir.ObtenirParNom(nomAbreger);
            if (result == null) return Result.NotFound($"{this.GetType().Name}.obtenir-par-nom", nomAbreger);
            return Ok(result);
        }

        [HttpGet("obtenir-non-approves")]
        public async Task<List<ProprietaireModel>> ObtenirNonApprouves()
        {
            var all = await _sObtenir.ObtenirTous(); 
            var nonApprouves = all.Where(p => p.isApproved == false).ToList(); 

            return nonApprouves;
        }

    }
}