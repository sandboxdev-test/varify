using Varify.Application.DTOs.Comments;
using Varify.Infrastructure.Services;
using Varify.UnitTests.TestHelpers;

namespace Varify.UnitTests.Services;

public class CommentServiceTests
{
    [Fact]
    public async Task CreateAsync_Fails_WhenContentIsEmpty()
    {
        var context = InMemoryDbContextFactory.Create();
        var incident = await SeedHelper.CreateApprovedIncidentAsync(context);
        var sut = new CommentService(context);

        var result = await sut.CreateAsync(incident.Id, new CommentCreateDto { Content = "  " }, "user-1");

        Assert.False(result.Success);
    }

    [Fact]
    public async Task CreateAsync_Fails_WhenContentExceedsMaxLength()
    {
        var context = InMemoryDbContextFactory.Create();
        var incident = await SeedHelper.CreateApprovedIncidentAsync(context);
        var sut = new CommentService(context);

        var result = await sut.CreateAsync(
            incident.Id,
            new CommentCreateDto { Content = new string('a', 1001) },
            "user-1");

        Assert.False(result.Success);
    }

    [Fact]
    public async Task GetByIncidentIdAsync_NestsRepliesUnderTheirParentComment()
    {
        var context = InMemoryDbContextFactory.Create();
        var incident = await SeedHelper.CreateApprovedIncidentAsync(context);
        await SeedHelper.CreateUserAsync(context, "user-1", "Kullanıcı Bir");
        await SeedHelper.CreateUserAsync(context, "user-2", "Kullanıcı İki");
        var sut = new CommentService(context);

        var parent = await sut.CreateAsync(incident.Id, new CommentCreateDto { Content = "Ana yorum" }, "user-1");
        await sut.ReplyAsync(parent.Data!.Id, new CommentCreateDto { Content = "Cevap" }, "user-2");

        var result = await sut.GetByIncidentIdAsync(incident.Id);

        Assert.True(result.Success);
        var mainComment = Assert.Single(result.Data!);
        Assert.Equal("Ana yorum", mainComment.Content);
        var reply = Assert.Single(mainComment.Replies);
        Assert.Equal("Cevap", reply.Content);
    }

    [Fact]
    public async Task ReplyAsync_Fails_WhenReplyingToAReply()
    {
        var context = InMemoryDbContextFactory.Create();
        var incident = await SeedHelper.CreateApprovedIncidentAsync(context);
        var sut = new CommentService(context);

        var parent = await sut.CreateAsync(incident.Id, new CommentCreateDto { Content = "Ana yorum" }, "user-1");
        var reply = await sut.ReplyAsync(parent.Data!.Id, new CommentCreateDto { Content = "Cevap" }, "user-2");

        var result = await sut.ReplyAsync(reply.Data!.Id, new CommentCreateDto { Content = "İkinci seviye" }, "user-3");

        Assert.False(result.Success);
    }
}
