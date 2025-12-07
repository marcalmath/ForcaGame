namespace ForcaGame;
public class Game
{
    private string _palavraSecreta;
    private int _tentativasRestantes = 3;
    public string[] _letrasEncontradas;
    private HashSet<char> _letrasChutadas = new();
    public int tamanhoPalavra => _palavraSecreta.Length;

    Interface ui = new Interface();

    public Game(string palavraSecreta)
    {
        _palavraSecreta = palavraSecreta;
        _letrasEncontradas = new string[_palavraSecreta.Length];
    }

    public bool VerificarLetra(char letra)
    {
        if (_letrasChutadas.Contains(letra))
        {
            Console.WriteLine($"Você já chutou a letra '{letra}', tente outra.");
            Console.ReadKey(true);
            return false;
        }

        _letrasChutadas.Add(letra);

        if (_palavraSecreta.Contains(letra))
        {
            for (int i = 0; i < tamanhoPalavra; i++)
            {
                if (_palavraSecreta[i] == letra)
                {
                    _letrasEncontradas[i] = letra.ToString();
                }
            }
            Console.WriteLine($"Achou a letra {letra}!");
            Console.ReadKey(true);
            return true;
        }
        else
        {
            _letrasChutadas.Add(letra);
            Console.WriteLine($"A letra {letra} não está na palavra.");
            Console.ReadKey(true);
            return false;
        }
    }

    public void IniciarJogo()
    {
        while (_tentativasRestantes > 0 && string.Join("", _letrasEncontradas.Select(l => l ?? "")) != _palavraSecreta)
        {
            ui.MenuPadrao();

            Console.WriteLine($"Tentativas restantes: {_tentativasRestantes}");
            Console.WriteLine("");

            Console.WriteLine("Palavra: " + string.Join(" ", _letrasEncontradas.Select(l => l ?? "_")));
            Console.WriteLine("Letras chutadas: " + string.Join(", ", _letrasChutadas));

            if (VerificarLetra(ui.SolicitarLetra()))
            {
                continue;
            }
            else
            {
                _tentativasRestantes--;
            }
        }
        
        if (_tentativasRestantes == 0)
        {
            Console.WriteLine("Você perdeu! Suas tentativas acabaram.");
            Console.ReadKey(true);
        }
        else if (string.Join("", _letrasEncontradas.Select(l => l ?? "")) == _palavraSecreta)
        {
            Console.WriteLine("Você ganhou!");
            Console.WriteLine($"A palavra secreta é: {_palavraSecreta}");
            Console.ReadKey(true);
        }
    }
}
