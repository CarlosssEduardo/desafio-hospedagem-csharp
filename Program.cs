using System.Text;
using DesafioProjetoHospedagem.Models;

// Garante que acentos e "R$" apareçam corretamente no terminal do Windows
Console.OutputEncoding = Encoding.UTF8;

// Cria os hóspedes e a suíte usados nos testes
List<Pessoa> hospedes = new List<Pessoa>
{
    new Pessoa(nome: "Hóspede 1"),
    new Pessoa(nome: "Hóspede 2")
};

Suite suite = new Suite(tipoSuite: "Premium", capacidade: 2, valorDiaria: 30M);

// --- Teste 1: Sem desconto (5 dias -> 5 * 30 = 150) ---
Reserva reservaSemDesconto = new Reserva(diasReservados: 5);
reservaSemDesconto.CadastrarSuite(suite);
reservaSemDesconto.CadastrarHospedes(hospedes);

Console.WriteLine("=== Teste 1: Sem desconto (5 dias) ===");
Console.WriteLine($"Hóspedes: {reservaSemDesconto.ObterQuantidadeHospedes()}");
Console.WriteLine($"Valor diária: {reservaSemDesconto.CalcularValorDiaria():C}");

// --- Teste 2: Com desconto de 10% (10 dias -> 300 - 30 = 270) ---
Reserva reservaComDesconto = new Reserva(diasReservados: 10);
reservaComDesconto.CadastrarSuite(suite);
reservaComDesconto.CadastrarHospedes(hospedes);

Console.WriteLine("\n=== Teste 2: Com desconto de 10% (10 dias) ===");
Console.WriteLine($"Hóspedes: {reservaComDesconto.ObterQuantidadeHospedes()}");
Console.WriteLine($"Valor diária: {reservaComDesconto.CalcularValorDiaria():C}");

// --- Teste 3: Exceção de capacidade (suíte para 2, tentando colocar 3) ---
Console.WriteLine("\n=== Teste 3: Capacidade excedida ===");
try
{
    List<Pessoa> hospedesExcesso = new List<Pessoa>
    {
        new Pessoa(nome: "Hóspede 1"),
        new Pessoa(nome: "Hóspede 2"),
        new Pessoa(nome: "Hóspede 3")
    };

    Reserva reservaInvalida = new Reserva(diasReservados: 5);
    reservaInvalida.CadastrarSuite(suite);
    reservaInvalida.CadastrarHospedes(hospedesExcesso);
}
catch (Exception ex)
{
    // Captura a exceção disparada pelo throw em CadastrarHospedes
    Console.WriteLine($"Erro capturado: {ex.Message}");
}