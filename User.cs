using System.ComponentModel.DataAnnotations;

namespace MP_KT17_2025;

public class User
{
    [Key] public Guid Id { get; set; }
    public string Name { get; set; }
}
