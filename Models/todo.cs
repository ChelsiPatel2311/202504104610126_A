using System.ComponentModel.DataAnnotations;

namespace internal_2.Models;

public class TodoItem
{
    public int Id { get; set; }
    
    [Required]
    public string? Title { get; set; }
    
    public bool IsCompleted { get; set; }
}
