using Domain.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entidades
{
    public class Sessao
    {
        public Guid IdSessao { get; private set; }
        public Guid IdEvento { get; private set; }
        public Guid IdSala { get; private set; }
        public DateTime DataHoraInicio { get; private set; }
        public DateTime DataHoraFim { get; private set; }

        public StatusSessao Status {  get; private set; }
        public Sala Sala { get; private set; }
        public Evento Evento { get; private set; }
        protected Sessao() { }
        private Sessao(Guid idEvento, Guid idSala, DateTime dataHoraInicio, DateTime dataHoraFim)
        {
            if(idEvento == Guid.Empty) throw new ArgumentException("O ID do evento é obrigatório.", nameof(idEvento));
            if(idSala == Guid.Empty) throw new ArgumentException("O ID da sala é obrigatório.", nameof(idSala));
            if(dataHoraFim <= dataHoraInicio) throw new InvalidOperationException("A data e hora de fim deve ser posterior à data e hora de início.");

            IdSessao = Guid.NewGuid();
            IdEvento = idEvento;
            IdSala = idSala;
            DataHoraInicio = dataHoraInicio;
            DataHoraFim = dataHoraFim;
            Status = StatusSessao.Agendada;
        }
        public static Sessao CreateSessao(Guid idEvento, Guid idSala, DateTime dataHoraInicio, DateTime dataHoraFim)
        {
            return new Sessao(idEvento, idSala, dataHoraInicio, dataHoraFim);
        }

        public void AtualizarSessao(Guid idSessao, Guid idSala, DateTime dataHoraInicio, DateTime dataHoraFim)
        {
            IdSessao = idSessao;
            IdSala = idSala;
            DataHoraInicio = dataHoraInicio;
            DataHoraFim = dataHoraFim; 
        }

        public void CancelarSessao()
        {
            if (Status == StatusSessao.Cancelada)
                throw new InvalidOperationException("Não é possível cancelar uma sessão que foi cancelada");
            if(Status == StatusSessao.EmAndamento)
                throw new InvalidOperationException("Não é possível cancelar uma sessão em andamento");
            if (Status == StatusSessao.Finalizada)
                throw new InvalidOperationException("Não é possível cancelar uma sessão que foi finalizada");

            Status = StatusSessao.Cancelada;
        }
    }
}
