using Aplicacao.DTOs.SalasDto;
using Domain.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aplicacao.Interfaces.Services
{
    public interface ISalaService
    {
        Task<RespostaSala> CadastrarSalaAsync(CadastrarSala salaDto);
        Task<RespostaSala> AtualizarSalaAsync(Guid id,ModificarSala salaDto);

        Task<RespostaSala> ObterSalaPorIdAsync(Guid id);

        Task<List<RespostaSala>> ObterTodasSalasAsync();

        Task<RespostaSala> RemoverSalaAsync(Guid id);

        Task<string> ColocarSalaEmManutencao(Guid idSala);

        Task<string> DisponibilizarSala(Guid idSala);
    }

}
