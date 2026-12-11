namespace TaskTracker.Models;

public enum WorkTaskStatus { New, InProgress, Review, Done }
public enum TaskPriority { Low, Normal, High, Urgent }

public static class TaskLabels
{
    public static string Title(this WorkTaskStatus status) => status switch
    {
        WorkTaskStatus.New => "Новая",
        WorkTaskStatus.InProgress => "В работе",
        WorkTaskStatus.Review => "На проверке",
        WorkTaskStatus.Done => "Завершена",
        _ => status.ToString()
    };
    public static string Css(this WorkTaskStatus status) => status switch
    {
        WorkTaskStatus.New => "status-new",
        WorkTaskStatus.InProgress => "status-progress",
        WorkTaskStatus.Review => "status-review",
        WorkTaskStatus.Done => "status-done",
        _ => ""
    };
    public static string Title(this TaskPriority priority) => priority switch
    {
        TaskPriority.Low => "Низкий",
        TaskPriority.Normal => "Обычный",
        TaskPriority.High => "Высокий",
        TaskPriority.Urgent => "Срочный",
        _ => priority.ToString()
    };
}
