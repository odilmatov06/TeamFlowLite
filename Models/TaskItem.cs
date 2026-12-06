
namespace TeamFlowLite.Models;

public class TaskItem
{
    public int Id { get; set; }

    public string Title { get; set; } = "";

    public TaskItemStatus Status { get; set; } = TaskItemStatus.Pending;

    public int? ProjectId { get; set; }

    public Project? Project { get; set; }
}