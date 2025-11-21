namespace StrangleGame.helpers;
public class FileHelper
{
    public static IEnumerable<string> ReadFile(string filePath)
    {
        return File.ReadLines(filePath);
    }
}