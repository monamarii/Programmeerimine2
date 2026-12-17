namespace Projektijuhtimine.Application.Dto;
public class TaskItemDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public int ProjectId { get; set; }
    public DateTime StartDate { get; set; }
    public decimal EstimatedHours { get; set; }
    public decimal? FixedPrice { get; set; }
    public int ResponsibleUserId { get; set; }
    public string Description { get; set; } = string.Empty;
    public bool IsCompleted { get; set; }
}
