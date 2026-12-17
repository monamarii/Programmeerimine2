namespace Projektijuhtimine.Application.Dto;
public class ProjectItemDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public DateTime Deadline { get; set; }
    public decimal Budget { get; set; }
    public decimal HourlyRate { get; set; }
}
