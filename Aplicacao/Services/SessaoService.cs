using Aplicacao.DTOs.SessoesDto;
using Aplicacao.Interfaces.Repository;
using Aplicacao.Interfaces.Services;
using Domain.Entidades;
using Domain.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aplicacao.Services
{
    public class SessaoService: ISessaoService
    {
        private readonly ISessaoRepository _sessaoRepository;
        private readonly IEventoRepository _eventoRepository;
        private readonly ISalaRepository _salaRepository;
        private readonly IUnitOfWork _unitOfWork;

        public SessaoService(ISessaoRepository sessaoRepository, IEventoRepository eventoRepository,ISalaRepository salaRepository ,IUnitOfWork unitOfWork)
        {
            _sessaoRepository = sessaoRepository;
            _eventoRepository = eventoRepository;
            _salaRepository = salaRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task AtualizarSessaoAsync(
             Guid id,
             CadastrarSessao sessaoDto)
        {
            if (sessaoDto == null)
                throw new ArgumentNullException(nameof(sessaoDto));

            var sessao = await _sessaoRepository
                .ObterSessaoPorIdAsync(id);

            if (sessao == null)
                throw new KeyNotFoundException(
                    "Sessão não encontrada.");

            int quantidade = await _sessaoRepository
                .ContarIngressosPorSessaoAsync(id);

            if (quantidade > 0)
                throw new InvalidOperationException(
                    "Não é possível alterar uma sessão que já possui compras.");

            var evento = await _eventoRepository
                .ObterEventoPorIdAsync(sessaoDto.IdEvento);

            var sala = await _salaRepository
                .ObterSalaPorIdAsync(sessaoDto.IdSala);

            if (evento == null)
                throw new KeyNotFoundException(
                    "Evento não encontrado.");

            if (sala == null)
                throw new KeyNotFoundException(
                    "Sala não encontrada.");

            if (sala.Status != StatusSala.Disponivel)
                throw new InvalidOperationException(
                    "A sala não está disponível.");

            sessao.AtualizarSessao(
                evento.IdEvento,
                sala.IdSala,
                sessaoDto.InicioSessao,
                sessaoDto.FimSessao
            );

            await _sessaoRepository.AtualizarSessaoAsync(sessao);

            await _unitOfWork.CommitAsync();
        }

        // CANCELAR SESSÃO
        public async Task CancelarSessaoAsync(Guid id)
        {
            var sessao = await _sessaoRepository
                .ObterSessaoPorIdAsync(id);

            if (sessao == null)
                throw new Exception("Sessão não encontrada.");

            int quantidade = await _sessaoRepository
                .ContarIngressosPorSessaoAsync(id);

            if (quantidade > 0)
                throw new InvalidOperationException(
                    "Não é possível cancelar uma sessão que já possui compras.");

            sessao.CancelarSessao();

            _sessaoRepository.AtualizarSessaoAsync(sessao);

            await _unitOfWork.CommitAsync();
        }
       

        public async Task<RespostaSessao?> BuscarSessaoPorIdAsync(Guid id)
        {
            var sessao = await _sessaoRepository.ObterSessaoPorIdAsync(id);

            if (sessao == null)
                return null;

            int quantidade = await _sessaoRepository
                .ContarIngressosPorSessaoAsync(id);

            return MapearSessao(sessao, quantidade);
        }

        public async Task<RespostaSessao> CadastrarSessaoAsync(CadastrarSessao sessaoDto)
        {
            if (sessaoDto == null)
                throw new ArgumentNullException(nameof(sessaoDto));

            var evento = await _eventoRepository
                .ObterEventoPorIdAsync(sessaoDto.IdEvento);

            var sala = await _salaRepository
                .ObterSalaPorIdAsync(sessaoDto.IdSala);

            if (evento == null)
                throw new Exception("Evento não encontrado.");

            if (sala == null)
                throw new Exception("Sala não encontrada.");

            if (sala.Status != StatusSala.Disponivel)
                throw new InvalidOperationException(
                    "A sala não está disponível.");

            var sessao = Sessao.CreateSessao(
                evento.IdEvento,
                sala.IdSala,
                sessaoDto.InicioSessao,
                sessaoDto.FimSessao
            );

            evento.AdicionarSessao(sessao);

            await _sessaoRepository.AdicionarSessaoAsync(sessao);

            await _unitOfWork.CommitAsync();

            return MapearSessao(sessao, 0);
        }


        public async Task<List<RespostaSessao>> ListarSessoesAsync()
        {
            var sessoes = await _sessaoRepository.ObterTodasSessoesAsync();

            var respostas = new List<RespostaSessao>();

            foreach (var sessao in sessoes)
            {
                int quantidade = await _sessaoRepository
                    .ContarIngressosPorSessaoAsync(sessao.IdSessao);

                respostas.Add(MapearSessao(sessao, quantidade));
            }

            return respostas;
        }

        public async Task<bool> VerificarDisponibilidadeAsync(Guid id)
        {
            var sessao = await _sessaoRepository.ObterSessaoPorIdAsync(id);

            if (sessao == null)
                throw new KeyNotFoundException("Sessão não encontrada.");

            if (sessao.Sala == null)
                throw new InvalidOperationException(
                    "A sala da sessão não foi carregada."
                );

            if (sessao.Status == StatusSessao.Cancelada)
                return false;


            if (DateTime.Now >= sessao.DataHoraInicio)
                return false;


            int quantidade = await _sessaoRepository
                .ContarIngressosPorSessaoAsync(id);

            bool salaDisponivel =
                sessao.Sala.Status == StatusSala.Disponivel;

            bool sessaoAindaNaoComecou =
                DateTime.Now < sessao.DataHoraInicio;

            bool possuiLugares =
                quantidade < sessao.Sala.Capacidade;

            return salaDisponivel
                && sessaoAindaNaoComecou
                && possuiLugares;
        }

        private RespostaSessao MapearSessao(
             Sessao sessao,
             int quantidadeReservada)
        {
            int capacidade = sessao.Sala.Capacidade;

            return new RespostaSessao
            {
                IdSessao = sessao.IdSessao,
                InicioSessao = sessao.DataHoraInicio,
                FimSessao = sessao.DataHoraFim,
                Capacidade = capacidade,
                QuantidadeReservada = quantidadeReservada,
                LugaresDisponiveis = Math.Max(
                    0,
                    capacidade - quantidadeReservada
                ),
                EstaLotada = quantidadeReservada >= capacidade
            };
        }
    }
}
