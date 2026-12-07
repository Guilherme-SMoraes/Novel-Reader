using FluentAssertions;
using FluentValidation;
using Moq;
using NovelReader.Application.DTOs.Common;
using NovelReader.Application.DTOs.Progress;
using NovelReader.Application.Services;
using NovelReader.Application.Validators;
using NovelReader.Common.Tests.Helpers;
using NovelReader.Domain.Common;
using NovelReader.Domain.Entities;
using NovelReader.Domain.Enums;
using NovelReader.Domain.Interfaces.Repositories;

namespace NovelReader.Application.Tests.Services
{
    public class ProgressServiceTests
    {
        private readonly Mock<IProgressRepository> _progressRepositoryMock;
        private readonly Mock<IWorkRepository> _workRepositoryMock;
        private readonly ProgressService _progressService;

        public ProgressServiceTests()
        {
            _progressRepositoryMock = new Mock<IProgressRepository>();
            _workRepositoryMock = new Mock<IWorkRepository>();
            var createValidator = new CreateProgressRequestValidator();
            var updateValidator = new UpdateProgressDescriptionRequestValidator();
            var bulkVolumeValidator = new BulkUpdateProgressVolumeRequestValidator();
            _progressService = new ProgressService(
                _progressRepositoryMock.Object,
                _workRepositoryMock.Object,
                createValidator,
                updateValidator,
                bulkVolumeValidator
            );
        }

        [Fact]
        public async Task CreateAsync_WithValidDataAndExistingWork_ShouldCreateAndReturnProgressResponse()
        {
            var work = EntityFactory.CreateValidWork();
            _workRepositoryMock.Setup(x => x.GetByIdAsync(work.Id, It.IsAny<CancellationToken>()))
                .ReturnsAsync(work);

            var request = new CreateProgressRequest(
                work.Id,
                WorkType.WebNovel,
                new WorkChapterDto(null, 150),
                ReadingStatus.Reading,
                "Arc 2 finished",
                "https://example.com/chapter-150"
            );

            var result = await _progressService.CreateAsync(request, CancellationToken.None);

            result.Should().NotBeNull();
            result.WorkId.Should().Be(work.Id);
            result.WorkType.Should().Be(WorkType.WebNovel);
            result.StoppedAtChapter.Chapter.Should().Be(150);
            result.ReadingStatus.Should().Be(ReadingStatus.Reading);
            result.ReadingDescription.Should().Be("Arc 2 finished");
            result.ChapterLink.Should().Be("https://example.com/chapter-150");

            _progressRepositoryMock.Verify(x => x.CreateAsync(It.Is<Progress>(p => p.WorkId == work.Id && p.WorkType == WorkType.WebNovel && p.ChapterLink == "https://example.com/chapter-150"), It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task CreateAsync_WhenWorkDoesNotExist_ShouldThrowKeyNotFoundException()
        {
            var workId = Guid.NewGuid();
            _workRepositoryMock.Setup(x => x.GetByIdAsync(workId, It.IsAny<CancellationToken>()))
                .ReturnsAsync((Work?)null);

            var request = new CreateProgressRequest(
                workId,
                WorkType.WebNovel,
                new WorkChapterDto(null, 150),
                ReadingStatus.Reading,
                null
            );

            var act = async () => await _progressService.CreateAsync(request, CancellationToken.None);

            await act.Should().ThrowAsync<KeyNotFoundException>();
            _progressRepositoryMock.Verify(x => x.CreateAsync(It.IsAny<Progress>(), It.IsAny<CancellationToken>()), Times.Never);
        }

        [Fact]
        public async Task CreateAsync_WhenWorkDoesNotHaveFormat_ShouldThrowInvalidOperationException()
        {
            var work = EntityFactory.CreateValidWork();
            _workRepositoryMock.Setup(x => x.GetByIdAsync(work.Id, It.IsAny<CancellationToken>()))
                .ReturnsAsync(work);

            var request = new CreateProgressRequest(
                work.Id,
                WorkType.Manhwa, // work only has WebNovel
                new WorkChapterDto(null, 10),
                ReadingStatus.Reading,
                null
            );

            var act = async () => await _progressService.CreateAsync(request, CancellationToken.None);

            await act.Should().ThrowAsync<InvalidOperationException>();
            _progressRepositoryMock.Verify(x => x.CreateAsync(It.IsAny<Progress>(), It.IsAny<CancellationToken>()), Times.Never);
        }

        [Fact]
        public async Task CreateAsync_WithInvalidData_ShouldThrowValidationException()
        {
            var request = new CreateProgressRequest(
                Guid.Empty,
                WorkType.WebNovel,
                new WorkChapterDto(null, 0),
                (ReadingStatus)999,
                null
            );

            var act = async () => await _progressService.CreateAsync(request, CancellationToken.None);

            await act.Should().ThrowAsync<ValidationException>();
            _progressRepositoryMock.Verify(x => x.CreateAsync(It.IsAny<Progress>(), It.IsAny<CancellationToken>()), Times.Never);
        }

        [Fact]
        public async Task GetByWorkIdAsync_WhenWorkExists_ShouldReturnPagedProgress()
        {
            var work = EntityFactory.CreateValidWork();
            var progress = EntityFactory.CreateValidProgress(work.Id, WorkType.WebNovel);
            var paged = new PagedResult<Progress>(new[] { progress }, 1, 1, 10);

            _workRepositoryMock.Setup(x => x.ExistsAsync(work.Id, It.IsAny<CancellationToken>()))
                .ReturnsAsync(true);
            _progressRepositoryMock.Setup(x => x.GetByWorkIdAsync(work.Id, null, 1, 10, "desc", null, null, It.IsAny<CancellationToken>()))
                .ReturnsAsync(paged);

            var result = await _progressService.GetByWorkIdAsync(work.Id, null, 1, 10, "desc", null, null, CancellationToken.None);

            result.Should().NotBeNull();
            result.TotalCount.Should().Be(1);
            result.Items.Should().HaveCount(1);
            result.Items.First().WorkId.Should().Be(work.Id);
            result.Items.First().WorkType.Should().Be(WorkType.WebNovel);
        }

        [Fact]
        public async Task GetByWorkIdAsync_WithWorkTypeFilter_ShouldPassWorkTypeToRepository()
        {
            var work = EntityFactory.CreateValidWork();
            var progress = EntityFactory.CreateValidProgress(work.Id, WorkType.WebNovel);
            var paged = new PagedResult<Progress>(new[] { progress }, 1, 1, 10);

            _workRepositoryMock.Setup(x => x.ExistsAsync(work.Id, It.IsAny<CancellationToken>()))
                .ReturnsAsync(true);
            _progressRepositoryMock.Setup(x => x.GetByWorkIdAsync(work.Id, WorkType.WebNovel, 1, 10, "desc", null, null, It.IsAny<CancellationToken>()))
                .ReturnsAsync(paged);

            var result = await _progressService.GetByWorkIdAsync(work.Id, WorkType.WebNovel, 1, 10, "desc", null, null, CancellationToken.None);

            result.Should().NotBeNull();
            result.Items.First().WorkType.Should().Be(WorkType.WebNovel);
            _progressRepositoryMock.Verify(x => x.GetByWorkIdAsync(work.Id, WorkType.WebNovel, 1, 10, "desc", null, null, It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task GetByWorkIdAsync_WhenWorkDoesNotExist_ShouldThrowKeyNotFoundException()
        {
            var workId = Guid.NewGuid();
            _workRepositoryMock.Setup(x => x.ExistsAsync(workId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(false);

            var act = async () => await _progressService.GetByWorkIdAsync(workId, null, 1, 10, "desc", null, null, CancellationToken.None);

            await act.Should().ThrowAsync<KeyNotFoundException>();
        }

        [Fact]
        public async Task GetByIdAsync_WhenExists_ShouldReturnProgressResponse()
        {
            var progress = EntityFactory.CreateValidProgress(Guid.NewGuid(), WorkType.WebNovel);
            _progressRepositoryMock.Setup(x => x.GetByIdAsync(progress.Id, It.IsAny<CancellationToken>()))
                .ReturnsAsync(progress);
            _workRepositoryMock.Setup(x => x.ExistsAsync(progress.WorkId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(true);

            var result = await _progressService.GetByIdAsync(progress.Id, CancellationToken.None);

            result.Should().NotBeNull();
            result!.Id.Should().Be(progress.Id);
            result.WorkType.Should().Be(WorkType.WebNovel);
        }

        [Fact]
        public async Task GetByIdAsync_WhenDoesNotExist_ShouldReturnNull()
        {
            var id = Guid.NewGuid();
            _progressRepositoryMock.Setup(x => x.GetByIdAsync(id, It.IsAny<CancellationToken>()))
                .ReturnsAsync((Progress?)null);

            var result = await _progressService.GetByIdAsync(id, CancellationToken.None);

            result.Should().BeNull();
        }

        [Fact]
        public async Task UpdateDescriptionAsync_ShouldCallRepository()
        {
            var progress = EntityFactory.CreateValidProgress(Guid.NewGuid(), WorkType.WebNovel);
            _progressRepositoryMock.Setup(x => x.GetByIdAsync(progress.Id, It.IsAny<CancellationToken>()))
                .ReturnsAsync(progress);
            _workRepositoryMock.Setup(x => x.ExistsAsync(progress.WorkId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(true);

            var request = new UpdateProgressDescriptionRequest("New note");

            await _progressService.UpdateDescriptionAsync(progress.Id, request, CancellationToken.None);

            _progressRepositoryMock.Verify(x => x.UpdateDescriptionAsync(progress.Id, "New note", It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task DeleteAsync_ShouldCallRepository()
        {
            var progress = EntityFactory.CreateValidProgress(Guid.NewGuid(), WorkType.WebNovel);
            _progressRepositoryMock.Setup(x => x.GetByIdAsync(progress.Id, It.IsAny<CancellationToken>()))
                .ReturnsAsync(progress);
            _workRepositoryMock.Setup(x => x.ExistsAsync(progress.WorkId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(true);

            await _progressService.DeleteAsync(progress.Id, CancellationToken.None);

            _progressRepositoryMock.Verify(x => x.DeleteAsync(progress.Id, It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task CreateAsync_WhenReadingDescriptionExceeds2500Characters_ShouldThrowValidationException()
        {
            var work = EntityFactory.CreateValidWork();
            var longDescription = new string('a', 2501);
            var request = new CreateProgressRequest(
                work.Id,
                WorkType.WebNovel,
                new WorkChapterDto(null, 10),
                ReadingStatus.Reading,
                longDescription
            );

            var act = async () => await _progressService.CreateAsync(request, CancellationToken.None);

            await act.Should().ThrowAsync<ValidationException>();
        }

        [Fact]
        public async Task UpdateDescriptionAsync_WhenDescriptionExceeds2500Characters_ShouldThrowValidationException()
        {
            var longDescription = new string('a', 2501);
            var request = new UpdateProgressDescriptionRequest(longDescription);

            var act = async () => await _progressService.UpdateDescriptionAsync(Guid.NewGuid(), request, CancellationToken.None);

            await act.Should().ThrowAsync<ValidationException>();
        }

        [Fact]
        public async Task GetLatestByWorkIdAsync_WhenWorkDoesNotExist_ShouldThrowKeyNotFoundException()
        {
            var workId = Guid.NewGuid();
            _workRepositoryMock.Setup(x => x.ExistsAsync(workId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(false);

            var act = async () => await _progressService.GetLatestByWorkIdAsync(workId, CancellationToken.None);

            await act.Should().ThrowAsync<KeyNotFoundException>();
        }

        [Fact]
        public async Task GetLatestByWorkIdAsync_WhenWorkExists_ShouldReturnLatestProgressList()
        {
            var workId = Guid.NewGuid();
            _workRepositoryMock.Setup(x => x.ExistsAsync(workId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(true);

            var p1 = new Progress(workId, WorkType.WebNovel, new Domain.ValueObjects.WorkChapter(null, 32), ReadingStatus.Reading);
            var p2 = new Progress(workId, WorkType.Anime, new Domain.ValueObjects.WorkChapter(null, 13), ReadingStatus.Completed);

            _progressRepositoryMock.Setup(x => x.GetLatestByWorkIdAsync(workId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<Progress> { p1, p2 });

            var result = await _progressService.GetLatestByWorkIdAsync(workId, CancellationToken.None);

            result.Should().HaveCount(2);
            result.Should().Contain(x => x.WorkType == WorkType.WebNovel && x.StoppedAtChapter.Chapter == 32);
            result.Should().Contain(x => x.WorkType == WorkType.Anime && x.StoppedAtChapter.Chapter == 13);
        }

        [Fact]
        public async Task GetByWorkIdAsync_ShouldPassSortOrderToRepository()
        {
            var workId = Guid.NewGuid();
            _workRepositoryMock.Setup(x => x.ExistsAsync(workId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(true);

            var p1 = new Progress(workId, WorkType.WebNovel, new Domain.ValueObjects.WorkChapter(null, 1), ReadingStatus.Reading);
            _progressRepositoryMock.Setup(x => x.GetByWorkIdAsync(workId, WorkType.WebNovel, 1, 20, "asc", null, null, It.IsAny<CancellationToken>()))
                .ReturnsAsync(new PagedResult<Progress>(new List<Progress> { p1 }, 1, 1, 20));

            var result = await _progressService.GetByWorkIdAsync(workId, WorkType.WebNovel, 1, 20, "asc", null, null, CancellationToken.None);

            result.Items.Should().HaveCount(1);
            _progressRepositoryMock.Verify(x => x.GetByWorkIdAsync(workId, WorkType.WebNovel, 1, 20, "asc", null, null, It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task GetByWorkIdAsync_ShouldPassChapterAndVolumeFiltersToRepository()
        {
            var workId = Guid.NewGuid();
            _workRepositoryMock.Setup(x => x.ExistsAsync(workId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(true);

            var p1 = new Progress(workId, WorkType.WebNovel, new Domain.ValueObjects.WorkChapter(2, 33), ReadingStatus.Reading);
            _progressRepositoryMock.Setup(x => x.GetByWorkIdAsync(workId, WorkType.WebNovel, 1, 20, "desc", 33, 2, It.IsAny<CancellationToken>()))
                .ReturnsAsync(new PagedResult<Progress>(new List<Progress> { p1 }, 1, 1, 20));

            var result = await _progressService.GetByWorkIdAsync(workId, WorkType.WebNovel, 1, 20, "desc", 33, 2, CancellationToken.None);

            result.Items.Should().HaveCount(1);
            _progressRepositoryMock.Verify(x => x.GetByWorkIdAsync(workId, WorkType.WebNovel, 1, 20, "desc", 33, 2, It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task BulkUpdateVolumeAsync_WithValidRangeAndVolume_ShouldUpdateAndReturnCount()
        {
            var work = EntityFactory.CreateValidWork();
            _workRepositoryMock.Setup(x => x.GetByIdAsync(work.Id, It.IsAny<CancellationToken>()))
                .ReturnsAsync(work);
            _progressRepositoryMock.Setup(x => x.BulkUpdateVolumeAsync(work.Id, WorkType.WebNovel, 1, 50, 2, It.IsAny<CancellationToken>()))
                .ReturnsAsync(12);

            var request = new BulkUpdateProgressVolumeRequest(WorkType.WebNovel, 1, 50, 2);
            var result = await _progressService.BulkUpdateVolumeAsync(work.Id, request, CancellationToken.None);

            result.UpdatedCount.Should().Be(12);
            _progressRepositoryMock.Verify(x => x.BulkUpdateVolumeAsync(work.Id, WorkType.WebNovel, 1, 50, 2, It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task BulkUpdateVolumeAsync_WithNullVolume_ShouldClearVolumeAndReturnCount()
        {
            var work = EntityFactory.CreateValidWork();
            _workRepositoryMock.Setup(x => x.GetByIdAsync(work.Id, It.IsAny<CancellationToken>()))
                .ReturnsAsync(work);
            _progressRepositoryMock.Setup(x => x.BulkUpdateVolumeAsync(work.Id, WorkType.WebNovel, 10, 20, null, It.IsAny<CancellationToken>()))
                .ReturnsAsync(5);

            var request = new BulkUpdateProgressVolumeRequest(WorkType.WebNovel, 10, 20, null);
            var result = await _progressService.BulkUpdateVolumeAsync(work.Id, request, CancellationToken.None);

            result.UpdatedCount.Should().Be(5);
        }

        [Fact]
        public async Task BulkUpdateVolumeAsync_WhenEndChapterLessThanStartChapter_ShouldThrowValidationException()
        {
            var request = new BulkUpdateProgressVolumeRequest(WorkType.WebNovel, 20, 10, 1);

            var act = async () => await _progressService.BulkUpdateVolumeAsync(Guid.NewGuid(), request, CancellationToken.None);

            await act.Should().ThrowAsync<ValidationException>();
        }

        [Fact]
        public async Task BulkUpdateVolumeAsync_WhenVolumeIsZeroOrNegative_ShouldThrowValidationException()
        {
            var request = new BulkUpdateProgressVolumeRequest(WorkType.WebNovel, 1, 10, 0);

            var act = async () => await _progressService.BulkUpdateVolumeAsync(Guid.NewGuid(), request, CancellationToken.None);

            await act.Should().ThrowAsync<ValidationException>();
        }

        [Fact]
        public async Task BulkUpdateVolumeAsync_WhenWorkDoesNotExist_ShouldThrowKeyNotFoundException()
        {
            var workId = Guid.NewGuid();
            _workRepositoryMock.Setup(x => x.GetByIdAsync(workId, It.IsAny<CancellationToken>()))
                .ReturnsAsync((Work?)null);

            var request = new BulkUpdateProgressVolumeRequest(WorkType.WebNovel, 1, 10, 1);

            var act = async () => await _progressService.BulkUpdateVolumeAsync(workId, request, CancellationToken.None);

            await act.Should().ThrowAsync<KeyNotFoundException>();
        }

        [Fact]
        public async Task BulkUpdateVolumeAsync_WhenFormatNotPresentOnWork_ShouldThrowInvalidOperationException()
        {
            var work = EntityFactory.CreateValidWork();
            _workRepositoryMock.Setup(x => x.GetByIdAsync(work.Id, It.IsAny<CancellationToken>()))
                .ReturnsAsync(work);

            var request = new BulkUpdateProgressVolumeRequest(WorkType.Anime, 1, 10, 1);

            var act = async () => await _progressService.BulkUpdateVolumeAsync(work.Id, request, CancellationToken.None);

            await act.Should().ThrowAsync<InvalidOperationException>();
        }
    }
}
