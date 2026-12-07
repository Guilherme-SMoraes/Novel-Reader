using Microsoft.EntityFrameworkCore;
using NovelReader.Domain.Common;
using NovelReader.Domain.Entities;
using NovelReader.Domain.Enums;
using NovelReader.Domain.Interfaces.Repositories;

namespace NovelReader.Infrastructure.Persistence.Repositories
{
    public class ProgressRepository : IProgressRepository
    {
        private readonly AppDbContext _context;

        public ProgressRepository(AppDbContext appDbContext)
        {
            _context = appDbContext;
        }

        public async Task CreateAsync(Progress progress, CancellationToken cancellationToken)
        {
            _context.Progresses.Add(progress);
            await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task DeleteAsync(Guid id, CancellationToken cancellationToken)
        {
            var deleted = await _context.Progresses
                .Where(x => x.Id == id)
                .ExecuteDeleteAsync(cancellationToken);

            if (deleted == 0)
            {
                throw new KeyNotFoundException($"Progress {id} não encontrado");
            }
        }

        public async Task<Progress?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
        {
            return await _context.Progresses
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        }

        public async Task<PagedResult<Progress>> GetByWorkIdAsync(Guid workId, WorkType? workType, int page, int pageSize, string sortOrder = "desc", int? chapter = null, int? volume = null, CancellationToken cancellationToken = default)
        {
            var query = _context.Progresses
                .AsNoTracking()
                .Where(x => x.WorkId == workId);

            if (workType.HasValue)
            {
                query = query.Where(x => x.WorkType == workType.Value);
            }

            if (chapter.HasValue)
            {
                query = query.Where(x => x.StoppedAtChapter.Chapter == chapter.Value);
            }

            if (volume.HasValue)
            {
                query = query.Where(x => x.StoppedAtChapter.Volume == volume.Value);
            }

            query = string.Equals(sortOrder, "asc", StringComparison.OrdinalIgnoreCase)
                ? query.OrderBy(x => x.StoppedAtChapter.Chapter).ThenBy(x => x.StoppedAt)
                : query.OrderByDescending(x => x.StoppedAtChapter.Chapter).ThenByDescending(x => x.StoppedAt);

            var total = await query.CountAsync(cancellationToken);

            var items = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            return new PagedResult<Progress>(items, total, page, pageSize);
        }

        public async Task<IReadOnlyList<Progress>> GetLatestByWorkIdAsync(Guid workId, CancellationToken cancellationToken)
        {
            var workTypes = await _context.Progresses
                .AsNoTracking()
                .Where(x => x.WorkId == workId)
                .Select(x => x.WorkType)
                .Distinct()
                .ToListAsync(cancellationToken);

            if (workTypes.Count == 0)
            {
                return Array.Empty<Progress>();
            }

            var result = new List<Progress>(workTypes.Count);
            foreach (var wt in workTypes)
            {
                var latest = await _context.Progresses
                    .AsNoTracking()
                    .Where(x => x.WorkId == workId && x.WorkType == wt)
                    .OrderByDescending(x => x.StoppedAt)
                    .FirstOrDefaultAsync(cancellationToken);

                if (latest != null)
                {
                    result.Add(latest);
                }
            }

            return result;
        }

        public async Task UpdateDescriptionAsync(Guid id, string? description, CancellationToken cancellationToken)
        {
            var updated = await _context.Progresses
                .Where(x => x.Id == id)
                .ExecuteUpdateAsync(x => x.SetProperty(w => w.ReadingDescription, description), cancellationToken);

            if (updated == 0)
            {
                throw new KeyNotFoundException($"Progress {id} não encontrado");
            }
        }

        public async Task<int> BulkUpdateVolumeAsync(Guid workId, WorkType workType, int startChapter, int endChapter, int? volume, CancellationToken cancellationToken)
        {
            return await _context.Progresses
                .Where(x => x.WorkId == workId
                    && x.WorkType == workType
                    && x.StoppedAtChapter.Chapter >= startChapter
                    && x.StoppedAtChapter.Chapter <= endChapter)
                .ExecuteUpdateAsync(s => s.SetProperty(p => p.StoppedAtChapter.Volume, volume), cancellationToken);
        }
    }
}
