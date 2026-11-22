using Aplicacao.DTOs.SessoesDto;
using Aplicacao.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GEIBackEnd.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SessaoController : ControllerBase
    {
        private readonly ISessaoService _sessaoService;

        public SessaoController(ISessaoService sessaoService)
        {
            _sessaoService = sessaoService;
        }


        //Cadastrar a sessão
        [HttpPost]
        public async Task<IActionResult> CadastrarSessao([FromBody] CadastrarSessao cadastrarSessao)
        {
            var resultado = await _sessaoService.CadastrarSessaoAsync(cadastrarSessao);

            return CreatedAtAction(nameof(BuscarPorId), new { id = resultado.IdSessao }, resultado);
        }
        //buscar por id
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> BuscarPorId(Guid id)
        {
            var sessao = await _sessaoService.BuscarSessaoPorIdAsync(id);

            if (sessao == null)
                return NotFound("Sessão não encontrada");

            return Ok(sessao);
        }
        //Listar sessões
        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> Listar()
        {
            var sessoes = await _sessaoService.ListarSessoesAsync();

            return Ok(sessoes);
        }

        //Atualizar sessão
        [HttpPut("{id:guid}")]
        public async Task<IActionResult> AtualizarSessao(Guid id, [FromBody] CadastrarSessao cadastrarSessao)
        {
             await _sessaoService.AtualizarSessaoAsync(id, cadastrarSessao);

            return NoContent();
        }

        //cancelar sessao 
         [HttpPatch("{id:guid}/cancelar")]
         public async Task<IActionResult> CancelarSessao(Guid id)
         {
             await _sessaoService.CancelarSessaoAsync(id);

            return NoContent();
         }
        

        //Verificar disponibilidade
        [HttpGet("{id:guid}/disponibilidade")]
        public async Task<IActionResult> VerificarDisponibilidade(Guid id)
        {
            var disponivel = await _sessaoService.VerificarDisponibilidadeAsync(id);

            return Ok(new
            {
                disponivel
            });
        }

    }
}
