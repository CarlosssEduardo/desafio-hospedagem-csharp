# Sistema de Hospedagem em C#

Projeto desenvolvido como desafio da **DIO (Digital Innovation One)** na trilha **Formação .NET Developer**, com o objetivo de praticar Programação Orientada a Objetos, coleções, validações e tratamento de exceções em C#.

## Sobre o desafio

O sistema simula a reserva de uma suíte de hotel relacionando três classes dentro de `Models/`:

* **`Pessoa`**: representa os hóspedes.
* **`Suite`**: armazena tipo, capacidade e valor da diária.
* **`Reserva`**: vincula suíte e hóspedes, valida a capacidade e calcula o valor total.

### Regras implementadas

1. **Capacidade da suíte:** lança uma exceção quando a quantidade de hóspedes excede a capacidade da suíte.
2. **Total de hóspedes:** `ObterQuantidadeHospedes` retorna quantos hóspedes estão cadastrados na reserva.
3. **Cálculo e desconto:** `CalcularValorDiaria` calcula `dias × valor da diária` e aplica **10% de desconto** em reservas de 10 dias ou mais.

## Tecnologias

* C# / .NET (aplicação console)

## Como executar

No terminal, dentro da pasta do projeto:

```bash
dotnet run
```