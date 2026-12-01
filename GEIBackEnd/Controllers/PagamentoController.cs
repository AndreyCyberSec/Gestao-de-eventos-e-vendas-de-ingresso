using Aplicacao.DTOs.PagamentosDto;
using Aplicacao.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace GEIBackEnd.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PagamentoController : ControllerBase
    {
        private readonly IPagamentoService _pagamentoService;

        public PagamentoController(IPagamentoService pagamentoService)
        {
            _pagamentoService = pagamentoService;
        }

        [HttpPost]
        public async Task<IActionResult> CadastrarPagamentoAsync([FromBody] CadastrarPagamento cadastrarPagamento)
        {
            var pagamento = await _pagamentoService.CadastrarPagamentoAsync(cadastrarPagamento);

            return CreatedAtAction(nameof(BuscarPorId), new { id = pagamento.IdPagamento }, pagamento);
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> BuscarPorId(Guid id)
        {
            var pagamento = await _pagamentoService.BuscarPorIdPagamento(id);

            return Ok(pagamento);
        }

        [HttpGet]
        public async Task<IActionResult> BuscarTodosPagamentos()
        {
            var pagamento = await _pagamentoService.BuscarTodosPagamentos();

            return Ok(pagamento);
        }

        [HttpPatch("{id:guid}/aprovar")]
        public async Task<IActionResult> AprovarPagamentoAsync(Guid id)
        {
            var aprovarPagamento = await _pagamentoService.AprovarPagamentoAsync(id);

            return Ok(aprovarPagamento);
        }

        [HttpPatch("{id:guid}/reprovar")]
        public async Task<IActionResult> ReprovarPagamentoAsync(Guid id)
        {
            var reprovarPagamento = await _pagamentoService.ReprovarPagamentoAsync(id);
            return Ok(reprovarPagamento);
        }
    }
}
