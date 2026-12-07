using NovelReader.Application.DTOs.Progress;
using NovelReader.Domain.Common;
using NovelReader.Domain.Enums;

namespace NovelReader.Application.Interfaces
{
    public interface IProgressService
    {
        Task<ProgressResponse> CreateAsync(CreateProgressRequest request, CancellationToken cancellationToken = default);
        Task<PagedResult<ProgressResponse>> GetByWorkIdAsync(Guid workId, WorkType? workType, int page, int pageSize, string sortOrder = "desc", int? chapter = null, int? volume = null, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<ProgressResponse>> GetLatestByWorkIdAsync(Guid workId, CancellationToken cancellationToken = default);
        Task<ProgressResponse?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task UpdateDescriptionAsync(Guid id, UpdateProgressDescriptionRequest request, CancellationToken cancellationToken = default);
        Task<BulkUpdateProgressVolumeResponse> BulkUpdateVolumeAsync(Guid workId, BulkUpdateProgressVolumeRequest request, CancellationToken cancellationToken = default);
        Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    }
}
