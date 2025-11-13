using System;

class Program
{
    static void Main(string[] args)
    {
        int[] numeros = { 2, 4, 6, 8, 10, 12, 14, 16 };

        Console.Write("Digite o número que quer procurar: ");
        int alvo = int.Parse(Console.ReadLine());

        int posicao = BuscaBinaria(numeros, alvo);

        if (posicao == -1)
            Console.WriteLine("Número não encontrado!");
        else
            Console.WriteLine("Número encontrado na posição " + posicao);

        Console.ReadKey();
    }

    static int BuscaBinaria(int[] vetor, int valorProcurado)
    {
        int inicio = 0;
        int fim = vetor.Length - 1;

        while (inicio <= fim)
        {
            int meio = (inicio + fim) / 2;

            if (vetor[meio] == valorProcurado)
                return meio;
            else if (valorProcurado < vetor[meio])
                fim = meio - 1;
            else
                inicio = meio + 1;
        }

        return -1;
    }
}
