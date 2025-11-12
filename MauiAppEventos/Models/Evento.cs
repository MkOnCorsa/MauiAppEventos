namespace MauiAppEventos.Models
{
    public class Evento
    {
        public string Nome { get; set; }
        public DateTime DataInicio { get; set; }
        public DateTime DataTermino { get; set; }
        public int NumeroParticipantes { get; set; }
        public string Local { get; set; }
        public double CustoPorParticipante { get; set; }

        // Calcula a duração
        public int DuracaoDias
        {
            get
            {
                TimeSpan duracao = DataTermino - DataInicio;
                return duracao.Days;
            }
        }

        // Calcula o custo total
        public double CustoTotal
        {
            get
            {
                return NumeroParticipantes * CustoPorParticipante;
            }
        }
    }
}
