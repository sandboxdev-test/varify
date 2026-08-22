using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;
using Varify.Application.Abstractions.Services;
using Varify.Application.Common;
using Varify.Application.DTOs.Media;
using Varify.Infrastructure.FileStorage;
using Varify.Infrastructure.Services;
using Varify.UnitTests.TestHelpers;

namespace Varify.UnitTests.Services;

public class MediaServiceTests
{
    private static MediaService CreateSut(Varify.Infrastructure.Persistence.VarifyDbContext context)
    {
        var cache = new MemoryCache(new MemoryCacheOptions());
        var auditLogService = new AuditLogService(context);
        var fileUploadOptions = Options.Create(new FileUploadOptions());

        return new MediaService(context, new FakeFileStorageService(), fileUploadOptions, cache, auditLogService);
    }

    [Fact]
    public async Task UploadIncidentMediaAsync_SetsStatusPending_ForNormalUser()
    {
        var context = InMemoryDbContextFactory.Create();
        var incident = await SeedHelper.CreatePendingIncidentAsync(context, "user-1");
        var sut = CreateSut(context);

        var result = await sut.UploadIncidentMediaAsync(incident.Id, new FakeFormFile("test.jpg"), "user-1", isAdminOrModerator: false);

        Assert.True(result.Success);
        Assert.Equal("Pending", result.Data!.Status);
    }

    [Fact]
    public async Task UploadIncidentMediaAsync_SetsStatusApproved_ForModerator()
    {
        var context = InMemoryDbContextFactory.Create();
        var incident = await SeedHelper.CreatePendingIncidentAsync(context, "user-1");
        var sut = CreateSut(context);

        var result = await sut.UploadIncidentMediaAsync(incident.Id, new FakeFormFile("test.jpg"), "mod-1", isAdminOrModerator: true);

        Assert.True(result.Success);
        Assert.Equal("Approved", result.Data!.Status);
    }

    [Fact]
    public async Task UploadIncidentMediaAsync_SetsMediaTypeImage_ForImageExtension()
    {
        var context = InMemoryDbContextFactory.Create();
        var incident = await SeedHelper.CreatePendingIncidentAsync(context, "user-1");
        var sut = CreateSut(context);

        var result = await sut.UploadIncidentMediaAsync(incident.Id, new FakeFormFile("test.png"), "user-1", isAdminOrModerator: false);

        Assert.True(result.Success);
        Assert.Equal("Image", result.Data!.MediaType);
    }

    [Fact]
    public async Task UploadIncidentMediaAsync_SetsMediaTypeVideo_ForVideoExtension()
    {
        var context = InMemoryDbContextFactory.Create();
        var incident = await SeedHelper.CreatePendingIncidentAsync(context, "user-1");
        var sut = CreateSut(context);

        var result = await sut.UploadIncidentMediaAsync(incident.Id, new FakeFormFile("test.mp4"), "user-1", isAdminOrModerator: false);

        Assert.True(result.Success);
        Assert.Equal("Video", result.Data!.MediaType);
    }

    [Fact]
    public async Task UploadIncidentMediaAsync_Fails_ForUnsupportedExtension()
    {
        var context = InMemoryDbContextFactory.Create();
        var incident = await SeedHelper.CreatePendingIncidentAsync(context, "user-1");
        var sut = CreateSut(context);

        var result = await sut.UploadIncidentMediaAsync(incident.Id, new FakeFormFile("test.exe"), "user-1", isAdminOrModerator: false);

        Assert.False(result.Success);
    }

    [Fact]
    public async Task AddExternalVideoLinkAsync_CreatesApprovedMedia_ForModerator()
    {
        var context = InMemoryDbContextFactory.Create();
        var incident = await SeedHelper.CreatePendingIncidentAsync(context, "user-1");
        var sut = CreateSut(context);

        var result = await sut.AddExternalVideoLinkAsync(incident.Id, "https://www.youtube.com/watch?v=dQw4w9WgXcQ", "mod-1", isAdminOrModerator: true);

        Assert.True(result.Success);
        Assert.Equal("ExternalVideoUrl", result.Data!.MediaType);
        Assert.Equal("Approved", result.Data!.Status);
    }

    [Fact]
    public async Task AddExternalVideoLinkAsync_SetsStatusPending_ForNormalUser()
    {
        var context = InMemoryDbContextFactory.Create();
        var incident = await SeedHelper.CreatePendingIncidentAsync(context, "user-1");
        var sut = CreateSut(context);

        var result = await sut.AddExternalVideoLinkAsync(incident.Id, "https://www.youtube.com/watch?v=dQw4w9WgXcQ", "user-1", isAdminOrModerator: false);

        Assert.True(result.Success);
        Assert.Equal("Pending", result.Data!.Status);
    }

    [Fact]
    public async Task AddExternalVideoLinkAsync_Fails_ForInvalidUrl()
    {
        var context = InMemoryDbContextFactory.Create();
        var incident = await SeedHelper.CreatePendingIncidentAsync(context, "user-1");
        var sut = CreateSut(context);

        var result = await sut.AddExternalVideoLinkAsync(incident.Id, "not-a-url", "user-1", isAdminOrModerator: false);

        Assert.False(result.Success);
    }

    [Fact]
    public async Task AddExternalVideoLinkAsync_Fails_ForUnauthorizedUser()
    {
        var context = InMemoryDbContextFactory.Create();
        var incident = await SeedHelper.CreatePendingIncidentAsync(context, "user-1");
        var sut = CreateSut(context);

        var result = await sut.AddExternalVideoLinkAsync(incident.Id, "https://www.youtube.com/watch?v=dQw4w9WgXcQ", "user-2", isAdminOrModerator: false);

        Assert.False(result.Success);
    }

    [Fact]
    public async Task GetByIncidentIdAsync_HidesPendingMedia_FromOtherUsers()
    {
        var context = InMemoryDbContextFactory.Create();
        var incident = await SeedHelper.CreatePendingIncidentAsync(context, "user-1");
        var sut = CreateSut(context);

        await sut.UploadIncidentMediaAsync(incident.Id, new FakeFormFile("test.jpg"), "user-1", isAdminOrModerator: false);

        var result = await sut.GetByIncidentIdAsync(incident.Id, currentUserId: "user-2", isAdminOrModerator: false);

        Assert.True(result.Success);
        Assert.Empty(result.Data!);
    }

    [Fact]
    public async Task GetByIncidentIdAsync_ShowsPendingMedia_ToUploaderAndModerator()
    {
        var context = InMemoryDbContextFactory.Create();
        var incident = await SeedHelper.CreatePendingIncidentAsync(context, "user-1");
        var sut = CreateSut(context);

        await sut.UploadIncidentMediaAsync(incident.Id, new FakeFormFile("test.jpg"), "user-1", isAdminOrModerator: false);

        var toUploader = await sut.GetByIncidentIdAsync(incident.Id, currentUserId: "user-1", isAdminOrModerator: false);
        var toModerator = await sut.GetByIncidentIdAsync(incident.Id, currentUserId: null, isAdminOrModerator: true);

        Assert.Single(toUploader.Data!);
        Assert.Single(toModerator.Data!);
    }

    [Fact]
    public async Task ApproveAsync_MakesMediaVisibleToEveryone_AndWritesAuditLog()
    {
        var context = InMemoryDbContextFactory.Create();
        var incident = await SeedHelper.CreatePendingIncidentAsync(context, "user-1");
        var sut = CreateSut(context);

        var uploaded = await sut.UploadIncidentMediaAsync(incident.Id, new FakeFormFile("test.jpg"), "user-1", isAdminOrModerator: false);

        var approveResult = await sut.ApproveAsync(uploaded.Data!.Id, "mod-1");

        Assert.True(approveResult.Success);
        Assert.Equal("Approved", approveResult.Data!.Status);

        var publicView = await sut.GetByIncidentIdAsync(incident.Id, currentUserId: null, isAdminOrModerator: false);
        Assert.Single(publicView.Data!);

        var auditEntry = Assert.Single(context.AuditLogs);
        Assert.Equal("MediaApproved", auditEntry.Action);
    }

    [Fact]
    public async Task RejectAsync_HidesMediaFromEveryoneExceptUploaderAndModerator()
    {
        var context = InMemoryDbContextFactory.Create();
        var incident = await SeedHelper.CreatePendingIncidentAsync(context, "user-1");
        var sut = CreateSut(context);

        var uploaded = await sut.UploadIncidentMediaAsync(incident.Id, new FakeFormFile("test.jpg"), "user-1", isAdminOrModerator: false);

        var rejectResult = await sut.RejectAsync(uploaded.Data!.Id, "mod-1");

        Assert.True(rejectResult.Success);
        Assert.Equal("Rejected", rejectResult.Data!.Status);

        var publicView = await sut.GetByIncidentIdAsync(incident.Id, currentUserId: "user-2", isAdminOrModerator: false);
        Assert.Empty(publicView.Data!);

        var uploaderView = await sut.GetByIncidentIdAsync(incident.Id, currentUserId: "user-1", isAdminOrModerator: false);
        Assert.Single(uploaderView.Data!);
    }

    [Fact]
    public async Task DeleteAsync_RemovesMediaPermanently_AndWritesAuditLog()
    {
        var context = InMemoryDbContextFactory.Create();
        var incident = await SeedHelper.CreatePendingIncidentAsync(context, "user-1");
        var sut = CreateSut(context);

        var uploaded = await sut.UploadIncidentMediaAsync(incident.Id, new FakeFormFile("test.jpg"), "user-1", isAdminOrModerator: false);

        var result = await sut.DeleteAsync(uploaded.Data!.Id, "admin-1");

        Assert.True(result.Success);
        Assert.Empty(context.MediaFiles);

        var auditEntry = Assert.Single(context.AuditLogs);
        Assert.Equal("MediaDeleted", auditEntry.Action);
    }

    [Fact]
    public async Task DeleteAsync_Fails_WhenMediaDoesNotExist()
    {
        var context = InMemoryDbContextFactory.Create();
        var sut = CreateSut(context);

        var result = await sut.DeleteAsync(999, "admin-1");

        Assert.False(result.Success);
    }

    private class FakeFormFile : IFormFile
    {
        public FakeFormFile(string fileName)
        {
            FileName = fileName;
        }

        public string ContentType => "application/octet-stream";
        public string ContentDisposition => string.Empty;
        public IHeaderDictionary Headers => new HeaderDictionary();
        public long Length => 1024;
        public string Name => "file";
        public string FileName { get; }

        public Stream OpenReadStream() => new MemoryStream();
        public void CopyTo(Stream target) { }
        public Task CopyToAsync(Stream target, CancellationToken cancellationToken = default) => Task.CompletedTask;
    }

    private class FakeFileStorageService : IFileStorageService
    {
        public Task<Result<FileUploadResultDto>> UploadIncidentImageAsync(IFormFile file, int incidentId)
        {
            return Task.FromResult(Result<FileUploadResultDto>.Ok(new FileUploadResultDto
            {
                FileName = "test.jpg",
                OriginalFileName = "test.jpg",
                FilePath = "/uploads/test.jpg",
                FileUrl = "/uploads/test.jpg",
                ContentType = "image/jpeg",
                FileSize = 1024
            }));
        }

        public Task<Result<FileUploadResultDto>> UploadIncidentVideoAsync(IFormFile file, int incidentId)
        {
            return Task.FromResult(Result<FileUploadResultDto>.Ok(new FileUploadResultDto
            {
                FileName = "test.mp4",
                OriginalFileName = "test.mp4",
                FilePath = "/uploads/test.mp4",
                FileUrl = "/uploads/test.mp4",
                ContentType = "video/mp4",
                FileSize = 2048
            }));
        }

        public Task<Result<FileUploadResultDto>> UploadTeamLogoAsync(IFormFile file, int teamId)
        {
            throw new NotImplementedException();
        }

        public Task<Result<FileUploadResultDto>> UploadLeagueLogoAsync(IFormFile file, int leagueId)
        {
            throw new NotImplementedException();
        }

        public Task DeleteFileAsync(string filePath) => Task.CompletedTask;

        public Task<Stream?> OpenReadAsync(string filePath) =>
            Task.FromResult<Stream?>(new MemoryStream([1, 2, 3]));
    }
}
