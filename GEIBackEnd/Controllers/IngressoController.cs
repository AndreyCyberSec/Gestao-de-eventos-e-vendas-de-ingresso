using Aplicacao.DTOs.IngressosDto;
using Aplicacao.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace GEIBackEnd.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class IngressoController : ControllerBase
    {
        private readonly IIngressoService _ingressoService;

        public IngressoController(IIngressoService ingressoService)
        {
            _ingressoService = ingressoService;
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> BuscarIngressoPorId(Guid id)
        {
            var ingresso = await _ingressoService.BuscarPorIdAsync(id);

            if(ingresso == null)
            {
                return NotFound("Ingresso não encontrado");
            }

            return Ok(ingresso);
        }

        [HttpPost]
        public async Task<IActionResult> CriarIngressoAsync([FromBody] CadastrarIngresso cadastrarIngresso)
        {
            var ingresso = await _ingressoService.CadastrarIngressoAsync(cadastrarIngresso);

            return CreatedAtAction(nameof(BuscarIngressoPorId), new { id = ingresso.IdIngresso }, ingresso);

            
        }

        [HttpPatch("{id:guid}/cancelar")]
        public async Task<IActionResult> CancelarIngressoAsync(Guid id)
        {
             await _ingressoService.CancelarIngressoAsync(id);

            return NoContent();
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> AtualizarIngressoAsync(Guid id, [FromBody] ModificarIngresso modificarIngresso)
        {
            await _ingressoService.AtualizarIngressoAsync(id, modificarIngresso);

            return NoContent();
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> RemoverIngressoAsync(Guid id)
        {
            await _ingressoService.RemoverIngressoAsync(id);

            return NoContent();
        }
    }
}
