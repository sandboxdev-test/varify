using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Caching.Memory;
using Varify.Application.Abstractions.Services;
using Varify.Application.Common;
using Varify.Application.DTOs.Media;
using Varify.Infrastructure.Services;
using Varify.UnitTests.TestHelpers;

namespace Varify.UnitTests.Services;

public class MediaServiceTests
{
    private static MediaService CreateSut(Varify.Infrastructure.Persistence.VarifyDbContext context)
    {
        var cache = new MemoryCache(new MemoryCacheOptions());
        var auditLogService = new AuditLogService(context);

        return new MediaService(context, new FakeFileStorageService(), cache, auditLogService);
    }

    [Fact]
    public async Task UploadIncidentMediaAsync_SetsStatusPending_ForNormalUser()
    {
        var context = InMemoryDbContextFactory.Create();
        var incident = await SeedHelper.CreatePendingIncidentAsync(context, "user-1");
        var sut = CreateSut(context);

        var result = await sut.UploadIncidentMediaAsync(incident.Id, null!, "user-1", isAdminOrModerator: false);

        Assert.True(result.Success);
        Assert.Equal("Pending", result.Data!.Status);
    }

    [Fact]
    public async Task UploadIncidentMediaAsync_SetsStatusApproved_ForModerator()
    {
        var context = InMemoryDbContextFactory.Create();
        var incident = await SeedHelper.CreatePendingIncidentAsync(context, "user-1");
        var sut = CreateSut(context);

        var result = await sut.UploadIncidentMediaAsync(incident.Id, null!, "mod-1", isAdminOrModerator: true);

        Assert.True(result.Success);
        Assert.Equal("Approved", result.Data!.Status);
    }

    [Fact]
    public async Task GetByIncidentIdAsync_HidesPendingMedia_FromOtherUsers()
    {
        var context = InMemoryDbContextFactory.Create();
        var incident = await SeedHelper.CreatePendingIncidentAsync(context, "user-1");
        var sut = CreateSut(context);

        await sut.UploadIncidentMediaAsync(incident.Id, null!, "user-1", isAdminOrModerator: false);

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

        await sut.UploadIncidentMediaAsync(incident.Id, null!, "user-1", isAdminOrModerator: false);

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

        var uploaded = await sut.UploadIncidentMediaAsync(incident.Id, null!, "user-1", isAdminOrModerator: false);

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

        var uploaded = await sut.UploadIncidentMediaAsync(incident.Id, null!, "user-1", isAdminOrModerator: false);

        var rejectResult = await sut.RejectAsync(uploaded.Data!.Id, "mod-1");

        Assert.True(rejectResult.Success);
        Assert.Equal("Rejected", rejectResult.Data!.Status);

        var publicView = await sut.GetByIncidentIdAsync(incident.Id, currentUserId: "user-2", isAdminOrModerator: false);
        Assert.Empty(publicView.Data!);

        var uploaderView = await sut.GetByIncidentIdAsync(incident.Id, currentUserId: "user-1", isAdminOrModerator: false);
        Assert.Single(uploaderView.Data!);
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

        public Task<Result<FileUploadResultDto>> UploadTeamLogoAsync(IFormFile file, int teamId)
        {
            throw new NotImplementedException();
        }
    }
}
