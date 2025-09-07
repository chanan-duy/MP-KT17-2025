namespace MP_KT17_2025;

public class DatabaseConnection : IDisposable
{
    private readonly AppDbContext _context;

    public DatabaseConnection(string path)
    {
        var connectionString = $"Data Source={path};";
        _context = new AppDbContext(connectionString);
        _context.Database.EnsureCreated();
    }

    public IEnumerable<string> RetrieveAllUsersNames()
    {
        return _context.Users.Select(user => user.Name);
    }

    public void PopulateWithRandomData(int count)
    {
        var random = new Random();
        for (var i = 0; i < count; i++)
        {
            var user = new User { Id = Guid.CreateVersion7(), Name = $"User_{random.Next(10000)}" };
            _context.Users.Add(user);
        }

        _context.SaveChanges();
    }

    public void Dispose()
    {
        GC.SuppressFinalize(this);
        _context.Dispose();
    }
}
