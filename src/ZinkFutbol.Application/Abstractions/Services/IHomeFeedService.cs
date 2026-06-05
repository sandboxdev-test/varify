using ZinkFutbol.Application.Common;
using ZinkFutbol.Application.DTOs.Home;

namespace ZinkFutbol.Application.Abstractions.Services;

public interface IHomeFeedService
{
    Task<Result<HomeFeedDto>> GetHomeFeedAsync();
}