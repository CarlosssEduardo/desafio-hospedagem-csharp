namespace DesafioProjetoHospedagem.Models
{
    public class Pessoa
    {
        // Construtor vazio: permite criar "new Pessoa()" sem passar dados na hora
        public Pessoa() { }

        // Construtor "recepcionista" só com o nome
        public Pessoa(string nome)
        {
            Nome = nome;
        }

        // Sobrecarga de construtor: outra entrada, recebendo nome e sobrenome
        public Pessoa(string nome, string sobrenome)
        {
            Nome = nome;
            Sobrenome = sobrenome;
        }

        // Propriedades: get = ler o valor, set = alterar/guardar o valor
        // define o valor inicial dela. Assim que você faz new Pessoa() sem passar nada, Nome já nasce como "" em vez de null. Se depois você passar "Carlos" no construtor (ou fizer pessoa.Nome = "Carlos"), esse valor vazio é substituído normalmente.
        public string Nome { get; set; } = string.Empty;
        public string Sobrenome { get; set; } = string.Empty;

        // Propriedade só de leitura (=>): calcula e devolve o nome completo em maiúsculo
        // Trim() remove o espaço extra caso não tenha sobrenome
        public string NomeCompleto => $"{Nome} {Sobrenome}".Trim().ToUpper();
    }
}