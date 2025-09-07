namespace MP_KT17_2025;

public static class Logic
{
    private static void PrintNewLine()
    {
        Console.Write(Environment.NewLine);
    }

    private static void TestFileReader()
    {
        const string path = "tmp.tmp";
        File.WriteAllText(path, $"conentss {DateTime.Now.ToShortDateString()} {DateTime.Now.ToLongTimeString()}");

        using var reader = new FileReader(path);

        var content = reader.GetContent();

        Console.WriteLine($"{path} content:");
        Console.WriteLine(content);
    }

    public static void Run()
    {
        TestFileReader();
        PrintNewLine();
    }
}

public static class Program
{
    public static void Main(string[] _)
    {
        Logic.Run();
    }
}
