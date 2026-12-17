namespace Projektijuhtimine.Application.Dto;
public class TimeLogItemDto
{
    public int Id { get; set; }
    public int TaskId { get; set; }
    public DateTime Date { get; set; }
    public decimal Hours { get; set; }
    public int UserId { get; set; }
    public string Description { get; set; } = string.Empty;
}
