namespace DesafioProjetoHospedagem.Models
{
    public class Suite
    {
        // Construtor vazio: permite criar "new Suite()" sem passar dados na hora
        public Suite() { }

        // Construtor "recepcionista": recebe tipo, capacidade e valor da diária
        public Suite(string tipoSuite, int capacidade, decimal valorDiaria)
        {
            TipoSuite = tipoSuite;
            Capacidade = capacidade;
            ValorDiaria = valorDiaria;
        }

        public string TipoSuite { get; set; } = string.Empty;
        public int Capacidade { get; set; }

        // decimal -> tipo ideal para dinheiro (evita erros de arredondamento do double)
        public decimal ValorDiaria { get; set; }
    }
}