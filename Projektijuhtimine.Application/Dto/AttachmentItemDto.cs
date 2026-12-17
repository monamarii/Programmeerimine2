namespace Projektijuhtimine.Application.Dto;
public class AttachmentItemDto
{
    public int Id { get; set; }
    public int TaskId { get; set; }
    public string FileName { get; set; } = string.Empty;
    public string FilePath { get; set; } = string.Empty;
    public DateTime UploadedAt { get; set; }
    public int UserId { get; set; }
}
