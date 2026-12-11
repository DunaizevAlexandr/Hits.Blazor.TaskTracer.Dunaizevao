using System.ComponentModel.DataAnnotations;
namespace TaskTracker.Models;
/// <summary>Комментарий участника команды к рабочей задаче.</summary>
public class TaskComment
{
    public int Id { get; set; }
    public int WorkTaskId { get; set; }
    public WorkTask? WorkTask { get; set; }
    public int AuthorId { get; set; }
    public TeamUser? Author { get; set; }
    [Required, StringLength(1000)] public string Text { get; set; } = "";
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}
