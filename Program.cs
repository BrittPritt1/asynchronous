using System;

public class Program
{
    public static string path = "/Users/brittbreugelmans/Downloads/file.txt";

    public static async Task Main()
    {
        Console.WriteLine("Started program");

        Task task = ReadFile(path);

        Console.WriteLine("<< ASYNC CHECK >>");

        await task;

        Console.WriteLine("Ended program");
    }        

    public static async Task ReadFile(string filename)
    {
        Console.WriteLine("Started reading file");
        string text = await File.ReadAllTextAsync(filename);
        Console.WriteLine("Ended reading file");
    }    
}
