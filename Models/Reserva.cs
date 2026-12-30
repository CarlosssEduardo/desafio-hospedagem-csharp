namespace DesafioProjetoHospedagem.Models
{
    public class Reserva
    {
        public List<Pessoa> Hospedes { get; set; }
        public Suite? Suite { get; set; }
        public int DiasReservados { get; set; }

        public Reserva()
        {
            Hospedes = new List<Pessoa>();
        }

        public Reserva(int diasReservados)
        {
            Hospedes = new List<Pessoa>();
            DiasReservados = diasReservados;
        }

        public void CadastrarHospedes(List<Pessoa> hospedes)
        {
            // Suite == null -> Pergunta: nenhuma suíte foi cadastrada ainda? (devolve true ou false)
            if (Suite == null)
            {
                // throw -> dispara a exceção e interrompe o método na hora
                throw new Exception("É necessário cadastrar uma suíte antes dos hóspedes.");
            }

            // Suite.Capacidade >= hospedes.Count -> Pergunta: a suíte comporta essa quantidade? (true ou false)
            if (Suite.Capacidade >= hospedes.Count)
            {
                Hospedes = hospedes;
            }
            else
            {
                // Capacidade menor que a quantidade de hóspedes -> regra 1 do desafio
                throw new Exception("A quantidade de hóspedes não pode exceder a capacidade da suíte.");
            }
        }

        public void CadastrarSuite(Suite suite)
        {
            Suite = suite;
        }

        public int ObterQuantidadeHospedes()
        {
            // Hospedes?.Count ?? 0 -> Se Hospedes não for null, devolve a contagem; se for null, devolve 0
            return Hospedes?.Count ?? 0;
        }

        public decimal CalcularValorDiaria()
        {
            // Suite == null -> Pergunta: nenhuma suíte foi cadastrada ainda? (devolve true ou false)
            if (Suite == null)
            {
                throw new Exception("É necessário cadastrar uma suíte antes de calcular a diária.");
            }

            decimal valor = DiasReservados * Suite.ValorDiaria;

            // DiasReservados >= 10 -> Pergunta: a reserva tem 10 dias ou mais? (regra 3 do desafio)
            if (DiasReservados >= 10)
            {
                // M -> avisa o C# que 0.10 é decimal (dinheiro), e não double
                valor -= valor * 0.10M;
            }

            return valor;
        }
    }
}