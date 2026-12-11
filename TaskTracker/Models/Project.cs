using System.ComponentModel.DataAnnotations;
namespace TaskTracker.Models;
/// <summary>Проект, объединяющий связанные рабочие задачи.</summary>
public class Project
{
    public int Id { get; set; }
    [Required, StringLength(120)] public string Name { get; set; } = "";
    [StringLength(600)] public string Description { get; set; } = "";
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public DateTime? Deadline { get; set; }
    public bool IsArchived { get; set; }
}
