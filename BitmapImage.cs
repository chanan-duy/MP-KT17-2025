using System.Drawing;

namespace MP_KT17_2025;

public class BitmapImage : IDisposable
{
    private readonly Bitmap _bitmap;

    public BitmapImage(string filePath)
    {
        _bitmap = !Path.Exists(filePath) ? new Bitmap(100, 100) : new Bitmap(filePath);
    }

    public void SaveToFile(string filePath)
    {
        _bitmap.Save(filePath);
    }

    public void Dispose()
    {
        GC.SuppressFinalize(this);
        _bitmap.Dispose();
    }
}
