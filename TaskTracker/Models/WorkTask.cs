using System.ComponentModel.DataAnnotations;
namespace TaskTracker.Models;
/// <summary>Рабочая задача с исполнителем, сроком, приоритетом и статусом.</summary>
public class WorkTask
{
    public int Id { get; set; }
    [Required, StringLength(160)] public string Title { get; set; } = "";
    [StringLength(1200)] public string Description { get; set; } = "";
    public WorkTaskStatus Status { get; set; } = WorkTaskStatus.New;
    public TaskPriority Priority { get; set; } = TaskPriority.Normal;
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public DateTime? DueDate { get; set; }
    public int ProjectId { get; set; }
    public Project? Project { get; set; }
    public int? AssigneeId { get; set; }
    public TeamUser? Assignee { get; set; }
    public List<TaskComment> Comments { get; set; } = new();
}
