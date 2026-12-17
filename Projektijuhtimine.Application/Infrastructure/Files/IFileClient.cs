namespace Projektijuhtimine.Application.Infrastructure.Files;
public interface IFileClient 
{ Task<string> SaveAsync(string fileName, Stream content, CancellationToken cancellationToken = default);
  Task DeleteAsync(string relativePath, CancellationToken cancellationToken = default);
}
