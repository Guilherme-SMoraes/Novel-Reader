using NovelReader.Domain.Common;
using NovelReader.Domain.Entities;
using NovelReader.Domain.Enums;

namespace NovelReader.Domain.Interfaces.Repositories
{
    public interface IProgressRepository
    {
        Task CreateAsync(Progress progress, CancellationToken cancellationToken);
        Task UpdateDescriptionAsync(Guid id, string? description, CancellationToken cancellationToken);
        Task<int> BulkUpdateVolumeAsync(Guid workId, WorkType workType, int startChapter, int endChapter, int? volume, CancellationToken cancellationToken);
        Task DeleteAsync(Guid id, CancellationToken cancellationToken);
        Task<PagedResult<Progress>> GetByWorkIdAsync(Guid workId, WorkType? workType, int page, int pageSize, string sortOrder = "desc", int? chapter = null, int? volume = null, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<Progress>> GetLatestByWorkIdAsync(Guid workId, CancellationToken cancellationToken);
        Task<Progress?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    }
}
