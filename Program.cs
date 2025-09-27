using System;

namespace GraficaFinal
{
    class Program
    {
        // Entrada principal: crea el juego y lo ejecuta
        static void Main(string[] args)
        {
            using (Game game = new Game(800, 500, "Mi Ventana OpenTK"))
            {
                game.Run(60.0);
            }
        }
    }
}