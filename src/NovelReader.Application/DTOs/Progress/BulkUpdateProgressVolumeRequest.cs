using NovelReader.Domain.Enums;

namespace NovelReader.Application.DTOs.Progress
{
    public record BulkUpdateProgressVolumeRequest(
        WorkType WorkType,
        int StartChapter,
        int EndChapter,
        int? Volume
    );

    public record BulkUpdateProgressVolumeResponse(int UpdatedCount);
}
