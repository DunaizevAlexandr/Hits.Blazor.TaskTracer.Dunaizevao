using Microsoft.EntityFrameworkCore;
using TaskTracker.Data;
using TaskTracker.Models;

namespace TaskTracker.Services;

public class TrackerService(IDbContextFactory<TrackerDbContext> factory)
{
    public async Task<List<WorkTask>> GetTasksAsync(string? search = null, int? projectId = null, WorkTaskStatus? status = null)
    {
        await using var db = await factory.CreateDbContextAsync();
        var query = db.Tasks.Include(x => x.Project).Include(x => x.Assignee).Include(x => x.Comments).AsQueryable();
        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(x => x.Title.Contains(search) || x.Description.Contains(search));
        if (projectId.HasValue) query = query.Where(x => x.ProjectId == projectId);
        if (status.HasValue) query = query.Where(x => x.Status == status);
        return await query.OrderBy(x => x.DueDate).ThenByDescending(x => x.CreatedAt).ToListAsync();
    }

    public async Task<WorkTask?> GetTaskAsync(int id)
    {
        await using var db = await factory.CreateDbContextAsync();
        return await db.Tasks.Include(x => x.Project).Include(x => x.Assignee)
            .Include(x => x.Comments).ThenInclude(x => x.Author).FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<List<Project>> GetProjectsAsync()
    {
        await using var db = await factory.CreateDbContextAsync();
        return await db.Projects.OrderByDescending(x => x.CreatedAt).ToListAsync();
    }
    public async Task<List<TeamUser>> GetUsersAsync()
    {
        await using var db = await factory.CreateDbContextAsync();
        return await db.Users.OrderBy(x => x.FullName).ToListAsync();
    }
    public async Task SaveProjectAsync(Project item)
    {
        await using var db = await factory.CreateDbContextAsync();
        if (item.Id == 0) db.Projects.Add(item);
        else db.Projects.Update(item);
        await db.SaveChangesAsync();
    }
    public async Task DeleteProjectAsync(int id)
    {
        await using var db = await factory.CreateDbContextAsync();
        var project = await db.Projects.FindAsync(id);
        if (project is not null) { db.Projects.Remove(project); await db.SaveChangesAsync(); }
    }
    public async Task SaveTaskAsync(WorkTask item)
    {
        await using var db = await factory.CreateDbContextAsync();
        if (item.Id == 0) db.Tasks.Add(item);
        else
        {
            var existing = await db.Tasks.FindAsync(item.Id);
            if (existing is null) return;
            existing.Title = item.Title; existing.Description = item.Description;
            existing.ProjectId = item.ProjectId; existing.AssigneeId = item.AssigneeId;
            existing.Status = item.Status; existing.Priority = item.Priority; existing.DueDate = item.DueDate;
        }
        await db.SaveChangesAsync();
    }
    public async Task UpdateStatusAsync(int id, WorkTaskStatus status)
    {
        await using var db = await factory.CreateDbContextAsync();
        var task = await db.Tasks.FindAsync(id);
        if (task is null) return;
        task.Status = status;
        await db.SaveChangesAsync();
    }
    public async Task DeleteTaskAsync(int id)
    {
        await using var db = await factory.CreateDbContextAsync();
        var item = await db.Tasks.FindAsync(id);
        if (item is not null) { db.Tasks.Remove(item); await db.SaveChangesAsync(); }
    }
    public async Task AddCommentAsync(int taskId, int authorId, string text)
    {
        if (string.IsNullOrWhiteSpace(text)) return;
        await using var db = await factory.CreateDbContextAsync();
        if (!await db.Tasks.AnyAsync(x => x.Id == taskId)) return;
        db.Comments.Add(new TaskComment { WorkTaskId = taskId, AuthorId = authorId, Text = text.Trim() });
        await db.SaveChangesAsync();
    }
    public async Task SaveUserAsync(TeamUser user)
    {
        await using var db = await factory.CreateDbContextAsync();
        if (user.Id == 0) db.Users.Add(user); else db.Users.Update(user);
        await db.SaveChangesAsync();
    }
    public async Task DeleteUserAsync(int id)
    {
        await using var db = await factory.CreateDbContextAsync();
        var user = await db.Users.FindAsync(id);
        if (user is null) return;
        if (await db.Comments.AnyAsync(x => x.AuthorId == id))
            throw new InvalidOperationException("Нельзя удалить участника, который оставил комментарии.");
        db.Users.Remove(user);
        await db.SaveChangesAsync();
    }
    public async Task<(int Projects, int Tasks, int Active, int Done)> GetStatsAsync()
    {
        await using var db = await factory.CreateDbContextAsync();
        return (await db.Projects.CountAsync(x => !x.IsArchived), await db.Tasks.CountAsync(),
            await db.Tasks.CountAsync(x => x.Status != WorkTaskStatus.Done), await db.Tasks.CountAsync(x => x.Status == WorkTaskStatus.Done));
    }
}

public enum ToastKind { Success, Error, Info }
public record ToastMessage(Guid Id, string Text, ToastKind Kind);
public class ToastService
{
    private readonly List<ToastMessage> items = new();
    public event Action? Changed;
    public IReadOnlyList<ToastMessage> Items { get { lock (items) return items.ToList(); } }
    public void Success(string text) => Add(text, ToastKind.Success);
    public void Error(string text) => Add(text, ToastKind.Error);
    public void Dismiss(Guid id) { lock (items) items.RemoveAll(x => x.Id == id); Changed?.Invoke(); }
    private void Add(string text, ToastKind kind)
    {
        var item = new ToastMessage(Guid.NewGuid(), text, kind);
        lock (items) items.Add(item);
        Changed?.Invoke();
        _ = RemoveLater(item.Id);
    }
    private async Task RemoveLater(Guid id) { await Task.Delay(3500); Dismiss(id); }
}
