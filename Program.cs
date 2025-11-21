using StrangleGame;

Console.WriteLine("=========== AHORCADO EN C# ===========", Console.ForegroundColor = ConsoleColor.Cyan);

string option;
do
{
    Console.WriteLine("", Console.ForegroundColor = ConsoleColor.White);
    Console.WriteLine("Opciones del Juego:");
    Console.WriteLine("1) Jugar partida");
    Console.WriteLine("2) Mostrar información del autor");
    Console.WriteLine("X) Salir del juego");

    option = Console.ReadLine() ?? string.Empty;
    switch (option)
    {
        case "1":
            Console.WriteLine("Vamos a jugar una partida!");
            var game = new Game();    
            game.Start();
            game.Play();
            break;
        case "2":
            Console.WriteLine("Autor: Dikas (castaneda.diego@live.com)");
            break;
        case "X":
        case "x":
            Console.WriteLine("Saliendo del juego...");
            break;
        default:
            Console.WriteLine("Opción no válida. Por favor, inténtalo de nuevo.", Console.ForegroundColor = ConsoleColor.Yellow);
            break;
    }
}
while (option != "X" && option != "x");

