using Aplicacao.DTOs.EventosDto;
using Aplicacao.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace GEIBackEnd.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EventController : ControllerBase
    {
       private readonly IEventoService _eventoService;
        public EventController(IEventoService eventoService)
        {
            _eventoService = eventoService;
        }
        [HttpGet]
        public async Task<IActionResult> BuscarTodosEventos()
        {
            var events = await _eventoService.BuscarTodosEventosAsync();
            return Ok(events);
        }
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> ObterEventoPorId(Guid id)
        {
            var eventItem = await _eventoService.ObterEventoPorIdAsync(id);
            if (eventItem == null)
            {
                return NotFound();
            }
            return Ok(eventItem);
        }
        [HttpPost]
        public async Task<IActionResult> CreateEvent([FromBody] CadastrarEvento createEventDto)
        {
            var createdEvent = await _eventoService.CadastrarEventoAsync(createEventDto);
            return CreatedAtAction(nameof(ObterEventoPorId), new { id = createdEvent.Id }, createdEvent);
        }
        [HttpPut("{id:guid}")]
        public async Task<IActionResult> UpdateEvent(Guid id, [FromBody] ModificarEvento updateEventDto)
        {
            var updatedEvent = await _eventoService.AtualizarEventoAsync(id, updateEventDto);
            
            return Ok(updatedEvent);
        }
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> DeleteEvent(Guid id)
        {
            var deleted = await _eventoService.DeletarEventoAsync(id);
           
            return NoContent();
        }
    }
}
