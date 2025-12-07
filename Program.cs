using System.Reflection.Metadata.Ecma335;
using System.Runtime.CompilerServices;

namespace ForcaGame
{
    internal class ForcaGame
    {
        static void Main(string[] args)
        {
            Interface ui = new();
            string? palavraSecreta = ui.SolicitarPalavra();
            Game jogo = new(palavraSecreta!);
            jogo.IniciarJogo();
        }
    }
}
