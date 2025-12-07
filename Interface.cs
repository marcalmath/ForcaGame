namespace ForcaGame;
public class Interface
{
    public void MenuPadrao()
    {
        Console.Clear();
        Console.WriteLine("** Jogo da Forca **");
        Console.WriteLine("");
    }

    public string? SolicitarPalavra()
    {
        Console.WriteLine("Jogador 1: Digite a palavra para começar.");
        Console.WriteLine("Jogador 2: Não pode ver a palavra para jogar.");
        Console.WriteLine("");
        Console.Write("Jogador 1, digite a palavra: ");

        string? palavra = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(palavra) || !palavra.All(char.IsLetter))
        {
            Console.WriteLine("");
            Console.WriteLine("Palavra inválida! Digite novamente.");
            Console.WriteLine("");
            return SolicitarPalavra();
        }

        return palavra.ToUpper().Trim();
    }

    public char SolicitarLetra()
    {
        while (true)
        {
            Console.WriteLine();
            Console.Write("Jogador 2, Digite uma letra: ");

            string? entrada = Console.ReadLine()?.ToUpper().Trim();

            if (!string.IsNullOrWhiteSpace(entrada) && entrada.Length == 1 && char.IsLetter(entrada[0]))
            {
                return entrada[0];
            }
            
            Console.WriteLine("Entrada inválida! Digite uma única letra.");
            Console.WriteLine("");
        }
    }

}