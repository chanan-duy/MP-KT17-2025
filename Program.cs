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

    private static void TestDatabaseConnection()
    {
        const string path = "testt.db";
        using var dbConnection = new DatabaseConnection(path);

        dbConnection.PopulateWithRandomData(23);

        var names = dbConnection.RetrieveAllUsersNames();
        var count = names.Count(x => x.Contains('1'));

        Console.WriteLine($"count of names with \"1\" in it: {count}");
    }

    private static void TestBitmapImage()
    {
        using var bImage = new BitmapImage("image.jpg");

        bImage.SaveToFile("image2.jpg");

        Console.WriteLine("saved image");
    }

    public static void Run()
    {
        TestFileReader();
        PrintNewLine();

        TestDatabaseConnection();
        PrintNewLine();

        TestBitmapImage();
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
