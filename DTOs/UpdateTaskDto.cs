
using System.ComponentModel.DataAnnotations;
using TeamFlowLite.Models;

namespace TeamFlowLite.DTOs;

public class UpdateTaskDto
{
    [Required]
    [StringLength(100, MinimumLength = 3)]
    public string Title { get; set; } = "";

    public TaskItemStatus Status { get; set; } = TaskItemStatus.Pending;

    public int? ProjectId { get; set; }
}