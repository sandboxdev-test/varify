using Varify.Application.DTOs.Votes;
using Varify.Domain.Enums;
using Varify.Infrastructure.Services;
using Varify.UnitTests.TestHelpers;

namespace Varify.UnitTests.Services;

public class VoteServiceTests
{
    [Fact]
    public async Task VoteAsync_CreatesNewVote_WhenUserHasNotVotedBefore()
    {
        var context = InMemoryDbContextFactory.Create();
        var incident = await SeedHelper.CreateApprovedIncidentAsync(context);
        var sut = new VoteService(context);

        var result = await sut.VoteAsync(
            incident.Id,
            new VoteCreateDto { VoteType = VoteType.Yes },
            "user-42");

        Assert.True(result.Success);
        Assert.Equal(1, result.Data!.TotalVotes);
        Assert.Equal(1, result.Data.YesVotes);
        Assert.Equal(100, result.Data.YesPercentage);
    }

    [Fact]
    public async Task VoteAsync_UpdatesExistingVote_InsteadOfCreatingDuplicate()
    {
        var context = InMemoryDbContextFactory.Create();
        var incident = await SeedHelper.CreateApprovedIncidentAsync(context);
        var sut = new VoteService(context);

        await sut.VoteAsync(incident.Id, new VoteCreateDto { VoteType = VoteType.Yes }, "user-42");
        var result = await sut.VoteAsync(incident.Id, new VoteCreateDto { VoteType = VoteType.No }, "user-42");

        Assert.True(result.Success);
        Assert.Equal(1, result.Data!.TotalVotes);
        Assert.Equal(1, result.Data.NoVotes);
        Assert.Equal(0, result.Data.YesVotes);
        Assert.Single(context.Votes);
    }

    [Fact]
    public async Task VoteAsync_Fails_WhenIncidentIsNotApproved()
    {
        var context = InMemoryDbContextFactory.Create();
        var incident = await SeedHelper.CreateApprovedIncidentAsync(context);
        incident.Status = IncidentStatus.PendingApproval;
        await context.SaveChangesAsync();

        var sut = new VoteService(context);

        var result = await sut.VoteAsync(incident.Id, new VoteCreateDto { VoteType = VoteType.Yes }, "user-42");

        Assert.False(result.Success);
    }

    [Fact]
    public async Task GetSummaryAsync_ReturnsZeroPercentages_WhenThereAreNoVotes()
    {
        var context = InMemoryDbContextFactory.Create();
        var incident = await SeedHelper.CreateApprovedIncidentAsync(context);
        var sut = new VoteService(context);

        var result = await sut.GetSummaryAsync(incident.Id);

        Assert.True(result.Success);
        Assert.Equal(0, result.Data!.TotalVotes);
        Assert.Equal(0, result.Data.YesPercentage);
        Assert.Equal(0, result.Data.NoPercentage);
    }

    [Fact]
    public async Task GetSummaryAsync_ReturnsCurrentUserVote_WhenUserHasVoted()
    {
        var context = InMemoryDbContextFactory.Create();
        var incident = await SeedHelper.CreateApprovedIncidentAsync(context);
        var sut = new VoteService(context);

        await sut.VoteAsync(incident.Id, new VoteCreateDto { VoteType = VoteType.No }, "user-42");

        var result = await sut.GetSummaryAsync(incident.Id, "user-42");

        Assert.Equal(VoteType.No.ToString(), result.Data!.CurrentUserVote);
    }
}
