using System.ComponentModel.DataAnnotations;
namespace TaskTracker.Models;
/// <summary>Участник команды, который выполняет задачи и оставляет комментарии.</summary>
public class TeamUser
{
    public int Id { get; set; }
    [Required, StringLength(80)] public string FullName { get; set; } = "";
    [EmailAddress, StringLength(120)] public string Email { get; set; } = "";
    [StringLength(60)] public string Role { get; set; } = "Участник";
    public DateTime JoinedAt { get; set; } = DateTime.Today;
}
