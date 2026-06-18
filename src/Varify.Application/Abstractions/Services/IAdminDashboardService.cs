using Varify.Application.Common;
using Varify.Application.DTOs.Admin;

namespace Varify.Application.Abstractions.Services;

public interface IAdminDashboardService
{
    Task<Result<AdminDashboardDto>> GetDashboardAsync();
}
