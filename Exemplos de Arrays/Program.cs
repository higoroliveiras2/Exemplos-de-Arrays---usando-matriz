using System;

class Program
{
    static void Main()
    {
        // Declarando e preenchendo a matriz de assentos
        string[,] mapaDeAssentos = new string[2, 2]
        {
            { "Ana", "Bruno" },      // Primeira fileira (Linha 0)
            { "Carlos", "Daniela" }  // Segunda fileira (Linha 1)
        };

        // Exibindo informações do mapa de assentos
        Console.WriteLine("\n\tMapa de Assentos do Mini-Cinema VIP\n");

        // Exibir a pessoa na primeira fileira, segundo assento [0, 1]
        Console.WriteLine($"\n\tPrimeira fileira, segundo assento [0, 1]: {mapaDeAssentos[0, 1]}");

        // Exibir a pessoa na segunda fileira, primeiro assento [1, 0]
        Console.WriteLine($"\n\tSegunda fileira, primeiro assento [1, 0]: {mapaDeAssentos[1, 0]}");

        Console.WriteLine("\n\t===========================================");
    }
}
