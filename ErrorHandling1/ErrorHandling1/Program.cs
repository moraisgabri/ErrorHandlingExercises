using ErrorHandling1;

int soma = 0;
int contador = 0;

while (true)
{
    try
    {
        Console.WriteLine("Digite o número: ");
        string? entrada = Console.ReadLine();

        if (entrada.Length == 0)
        {
            entrada = null;
        }

        int numero = int.Parse(entrada);

        if (numero < 0)
        {
            throw new ArgumentOutOfRangeException();
        }

        if (numero + soma > 100)
        {
            throw new ExcecaoAcimaDeCem();
        }

        contador++;
        soma += numero;

        Console.WriteLine($"Soma: {soma}");
        Console.WriteLine($"Quantidade de números digitados: {contador}");
    }
    catch (ExcecaoAcimaDeCem)
    {
        Console.WriteLine("Soma ultrapassou o valor 100, encerrando o programa.");
        break;
    }
    catch (FormatException)
    {
        Console.WriteLine("Você digitou um caracter não numérico. Digite um número inteiro válido.");
    }
    catch (ArgumentOutOfRangeException)
    {
        Console.WriteLine("Digite apenas números positivos");
    }
    catch (OverflowException)
    {
        // Apesar do Raider informar o Overflow do int.Parse através do erro "ArgumentOutOfRangeException"
        // O C# acaba dando throw no erro OverflowException
        Console.WriteLine("Digite números menores que: 4.294.967.296");
    }
    catch (NullReferenceException)
    {
        Console.WriteLine("Por favor, insira um valor");
    }
    catch (ArgumentNullException)
    {
        Console.WriteLine("Você digitou uma string vazia, por favor insira um valor");
    }
    catch (OutOfMemoryException)
    {
        Console.WriteLine("Faltou memória no seu PC ;(");
    }
    catch (Exception e)
    {
        Console.WriteLine($"Ocorreu um erro inesperado: {e}");
    }
}