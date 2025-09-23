using System.ComponentModel.DataAnnotations;

namespace Infrastructure.Models;

public class Cinema
{
    [Key]
    public int Id { get; set; }

    [Required, MaxLength(200)]
    public string Name { get; set; } = null!;

    [Required, MaxLength(500)]
    public string Location { get; set; } = null!;

    public virtual ICollection<Room> Rooms { get; set; } = new List<Room>();
}