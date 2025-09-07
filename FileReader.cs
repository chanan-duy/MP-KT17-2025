namespace MP_KT17_2025;

public class FileReader : IDisposable
{
    private readonly StreamReader _reader;

    public FileReader(string path)
    {
        _reader = new StreamReader(path);
    }

    public string GetContent()
    {
        return _reader.ReadToEnd();
    }

    public void Dispose()
    {
        GC.SuppressFinalize(this);
        _reader.Dispose();
    }
}
