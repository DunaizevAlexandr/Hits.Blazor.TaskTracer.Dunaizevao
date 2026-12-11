using Microsoft.EntityFrameworkCore;
using TaskTracker.Models;

namespace TaskTracker.Data;

public class TrackerDbContext(DbContextOptions<TrackerDbContext> options) : DbContext(options)
{
    public DbSet<TeamUser> Users => Set<TeamUser>();
    public DbSet<Project> Projects => Set<Project>();
    public DbSet<WorkTask> Tasks => Set<WorkTask>();
    public DbSet<TaskComment> Comments => Set<TaskComment>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<TeamUser>().HasIndex(x => x.Email).IsUnique();
        modelBuilder.Entity<WorkTask>().HasOne(x => x.Project).WithMany().HasForeignKey(x => x.ProjectId).OnDelete(DeleteBehavior.Cascade);
        modelBuilder.Entity<WorkTask>().HasOne(x => x.Assignee).WithMany().HasForeignKey(x => x.AssigneeId).OnDelete(DeleteBehavior.SetNull);
        modelBuilder.Entity<TaskComment>().HasOne(x => x.WorkTask).WithMany(x => x.Comments).HasForeignKey(x => x.WorkTaskId).OnDelete(DeleteBehavior.Cascade);
        modelBuilder.Entity<TaskComment>().HasOne(x => x.Author).WithMany().HasForeignKey(x => x.AuthorId).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<WorkTask>().Property(x => x.Status).HasConversion<string>();
        modelBuilder.Entity<WorkTask>().Property(x => x.Priority).HasConversion<string>();
    }
}

public static class SeedData
{
    public static async Task InitializeAsync(TrackerDbContext db)
    {
        if (await db.Users.AnyAsync()) return;
        var users = new[]
        {
            new TeamUser { FullName = "Александр Смирнов", Email = "alex@example.com", Role = "Руководитель" },
            new TeamUser { FullName = "Иван Петров", Email = "evgeny@example.com", Role = "Разработчик" },
            new TeamUser { FullName = "Мария Иванова", Email = "maria@example.com", Role = "Дизайнер" },
            new TeamUser { FullName = "Дмитрий Петров", Email = "dmitry@example.com", Role = "Тестировщик" }
        };
        db.Users.AddRange(users);
        var project = new Project { Name = "Разработка веб-платформы", Description = "Командная работа над новой веб-платформой.", Deadline = DateTime.Today.AddDays(30) };
        db.Projects.Add(project);
        await db.SaveChangesAsync();
        db.Tasks.AddRange(
            new WorkTask { Title = "Подготовить структуру проекта", Description = "Создать базовую архитектуру приложения.", ProjectId = project.Id, AssigneeId = users[1].Id, Status = WorkTaskStatus.Done, Priority = TaskPriority.High, DueDate = DateTime.Today.AddDays(-2) },
            new WorkTask { Title = "Разработать главную страницу", Description = "Сверстать адаптивную главную страницу.", ProjectId = project.Id, AssigneeId = users[2].Id, Status = WorkTaskStatus.InProgress, Priority = TaskPriority.Urgent, DueDate = DateTime.Today.AddDays(3) },
            new WorkTask { Title = "Настроить хранение данных", Description = "Подключить SQLite и модели данных.", ProjectId = project.Id, AssigneeId = users[1].Id, Status = WorkTaskStatus.Review, Priority = TaskPriority.Normal, DueDate = DateTime.Today.AddDays(5) },
            new WorkTask { Title = "Проверить сценарии работы", Description = "Проверить создание задач и изменение статусов.", ProjectId = project.Id, AssigneeId = users[3].Id, Status = WorkTaskStatus.New, Priority = TaskPriority.High, DueDate = DateTime.Today.AddDays(8) }
        );
        await db.SaveChangesAsync();
        var firstTask = await db.Tasks.OrderBy(x => x.Id).FirstAsync();
        db.Comments.Add(new TaskComment { WorkTaskId = firstTask.Id, AuthorId = users[0].Id, Text = "Базовая структура готова. Можно переходить к следующему этапу." });
        await db.SaveChangesAsync();
    }
}
