using System;
using entrevista2.models;
Console.WriteLine("Selecione o primeiro personagem:");
        Heroi p1 = EscolherPersonagem();

        Console.WriteLine("Selecione o segundo personagem:");
        Heroi p2 = EscolherPersonagem();

        Console.WriteLine();
        Console.WriteLine($"{p1.GetType().Name} VS {p2.GetType().Name}");
        Console.WriteLine();
        Console.WriteLine($"{p1.GetType().Name} atacou: {p1.ataque()}");
        Console.WriteLine($"{p2.GetType().Name} atacou: {p2.ataque()}");

static Heroi EscolherPersonagem()
{
    while (true)
    {
        Console.WriteLine("1 - Mago");
        Console.WriteLine("2 - Arqueiro");
        Console.WriteLine("3 - Bárbaro");
        Console.Write("Digite o número: ");

        int opcao = int.Parse(Console.ReadLine());
        {
            switch (opcao)
            {
                case 1: return new Mago();
                case 2: return new Arqueiro();
                case 3: return new Barbaro();
                default:
                    Console.WriteLine("Opção inválida! Tente novamente.\n");
                    break;
            }

        }
    }
}
