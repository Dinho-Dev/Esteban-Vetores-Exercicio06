using System;

class Ex6
{
    static void Main()
    {
        char[,] tabuleiro = new char[3, 3];
        int jogada = 1;

        for (int i = 0; i < 3; i++)
            for (int j = 0; j < 3; j++)
                tabuleiro[i, j] = '-';

        while (jogada <= 9)
        {
            Console.Clear();

            // Mostrar tabuleiro
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                    Console.Write(tabuleiro[i, j] + " ");
                Console.WriteLine();
            }

            char jogador = (jogada % 2 == 1) ? 'X' : 'O';

            Console.WriteLine($"\nJogador {jogador}");
            Console.Write("Linha (0-2): ");
            int linha = int.Parse(Console.ReadLine());

            Console.Write("Coluna (0-2): ");
            int coluna = int.Parse(Console.ReadLine());

            if (tabuleiro[linha, coluna] == '-')
            {
                tabuleiro[linha, coluna] = jogador;
                jogada++;
            }
            else
            {
                Console.WriteLine("Posição ocupada!");
                Console.ReadKey();
            }
        }

        Console.WriteLine("\nFim de jogo!");
    }
}