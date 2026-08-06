using Varify.Application.Common;
using Varify.Application.DTOs.Home;

namespace Varify.Application.Abstractions.Services;

public interface IHomeFeedService
{
    Task<Result<HomeFeedDto>> GetHomeFeedAsync(bool canViewRestricted);
}
