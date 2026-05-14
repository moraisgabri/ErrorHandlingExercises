int[] lista = new int[10];

while (true) 
{
    try
    {
        // Estamos considerando que o usuário não conhece a dinâmica de que o primeiro espaço do array
        // Recebe o índice 0, portanto, forçamos que ele escreva um numero entre 1 e 10 para a posição do valor.
        Console.Write("Digite um valor numérico: ");
        int valor = int.Parse(Console.ReadLine());

        Console.Write("Digite a posição do valor no array: (1-10): ");
        int posicao = int.Parse(Console.ReadLine()) - 1;

        if (posicao < 0)
        {
            throw new IndexOutOfRangeException();
        }

        lista[posicao] = valor;

        Console.WriteLine($"Valor {valor} alocado na posição {posicao + 1} do array e index {posicao}");
    }
    catch (IndexOutOfRangeException)
    {
        Console.WriteLine("Posição de valor inválida. Digite um número entre 1 e 10.");
    }
    catch (FormatException)
    {
        Console.WriteLine("Você digitou um caracter não numérico. Digite um número inteiro válido.");
    }
}