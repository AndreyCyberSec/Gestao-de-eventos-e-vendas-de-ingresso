using Aplicacao.DTOs.SalasDto;
using Aplicacao.Interfaces.Services;
using Domain.Enum;
using Microsoft.AspNetCore.Mvc;

namespace GEIBackEnd.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SalaController : ControllerBase
    {
        private readonly ISalaService _salaService;

        public SalaController(ISalaService salaService)
        {
            _salaService = salaService;
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> ObterSalaPorId(Guid id)
        {
            var sala = await _salaService.ObterSalaPorIdAsync(id);

            return Ok(sala);
        }

        [HttpGet]
        public async Task<IActionResult> ObterTodasSalas()
        {
            var salas = await _salaService.ObterTodasSalasAsync();
            return Ok(salas);
        }

        [HttpPost]
        public async Task<IActionResult> CadastrarSala([FromBody] CadastrarSala salaDto)
        {
            var sala = await _salaService.CadastrarSalaAsync(salaDto);
            return CreatedAtAction(nameof(ObterSalaPorId), new { id = sala.Id }, sala);
        }
        [HttpPut("{id:guid}")]
        public async Task<IActionResult> AtualizarSala(Guid id, [FromBody] ModificarSala salaDto)
        {
            var sala = await _salaService.AtualizarSalaAsync(id, salaDto);
            return Ok(sala);
        }
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> RemoverSala(Guid id)
        {
            var sala = await _salaService.RemoverSalaAsync(id);
            return NoContent();
        }
        [HttpPatch("{id:guid}/manutencao")]
        public async Task<IActionResult> ColocarSalaEmManutencao(Guid id)
        { 
            var sala = await _salaService.ColocarSalaEmManutencao(id);
            return Ok(sala);
        }
        [HttpPatch("{id:guid}/disponibilizar")]
        public async Task<IActionResult> DisponibilizarSala(Guid id)
        {
            var sala = await _salaService.DisponibilizarSala(id);
            return Ok(sala);
        }
    }
}
