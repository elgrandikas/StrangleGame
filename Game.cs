using StrangleGame.helpers;

namespace StrangleGame;
public class Game
{
    public int Attemps { get; set; }
    public string HideWord { get; set; }
    public string GameWordChardsShow => HideWord?
                                        .ToCharArray()
                                        .Select(x => x != ' ' || ValidaInputChar(x)  ? "_ " : $"{x} ")
                                        .Aggregate((a,b) => a + b)
                                        ?? throw new InvalidOperationException("HideWord is null");
    public IEnumerable<char> InputCharsList { get; set; } = [];
    public IEnumerable<char> HideWordChars => HideWord?
                                        .ToCharArray()
                                        .Select(x => x!= ' ' || ValidaInputChar(x) ? '_' : x)
                                        ?? throw new InvalidOperationException("HideWord is null");
    public IEnumerable<char> CorrectChars => HideWord?
                                                .ToCharArray()
                                                .Select(x => x != ' ' || ValidaInputChar(x)  ? "_ " : $"{x} ")
                                                .Aggregate((a,b) => a + b) 
                                                ?? throw new InvalidOperationException("HideWord is null");
    
    private static string PickRandomWord(IEnumerable<string> words) 
        => words
            .OrderBy(x => Random.Shared.Next())
            .First();
    
    private bool ValidaInputChar(char x) 
        => InputCharsList.Any(c => char.ToLowerInvariant(c) == char.ToLowerInvariant(x));
    
    private IEnumerable<char> GetHideWordChars() 
        => HideWord?
            .ToCharArray()
            .Select(x => x!= ' ' || ValidaInputChar(x) ? '_' : x)
            ?? throw new InvalidOperationException("HideWord is null");

    public void Start(int attemps = 6)
    {
        Attemps = attemps;
        var words = FileHelper.ReadFile("data/sagas-sony.txt");
        HideWord = PickRandomWord(words);

        Console.WriteLine($"La palabra a buscar:");
        Console.WriteLine(GameWordChardsShow);         
    }

    public void Play()
    {
        while (Attemps > 0 || HideWordChars.Contains('_'))
        {
            Console.WriteLine($"Intentos: {Attemps}");
            Console.WriteLine("");
            Console.WriteLine("Ingresa una letra:");
            try{
                var inputChar = Char.Parse(Console.ReadLine().ToLower() ?? string.Empty);
                if (inputChar >= 'a' && inputChar <= 'z')
                {
                    InputCharsList.Append(inputChar);
                }
                else
                {
                    Console.WriteLine("Entrada no válida. Por favor, ingresa una letra entre 'a' y 'z'.", Console.ForegroundColor = ConsoleColor.Yellow);
                }
            }
            catch (Exception)
            {
                Console.WriteLine("Entrada no válida. Por favor, ingresa una sola letra.", Console.ForegroundColor = ConsoleColor.Yellow);
                continue;
            }

            //GameImageHelper.DrawGameImage(Attemps, HideWord);
            //Console.WriteLine($"La palabra a buscar:");
            //Console.WriteLine(GameWordChardsShow);
            //Attemps--;
        }

        if (Attemps == 0)
        {
            GameImageHelper.DrawGameImage(Attemps, HideWord);
        }
        else if (!HideWordChars.Contains('_'))
        {
            Console.WriteLine("¡Felicidades! ¡Has ganado!", Console.ForegroundColor = ConsoleColor.Green);
        }
    }
}