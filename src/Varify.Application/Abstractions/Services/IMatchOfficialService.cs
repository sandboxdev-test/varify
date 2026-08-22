using Varify.Application.Common;
using Varify.Application.DTOs.MatchOfficials;
using Varify.Domain.Enums;

namespace Varify.Application.Abstractions.Services;

public interface IMatchOfficialService
{
    Task<Result<List<MatchOfficialDto>>> GetAllAsync();

    Task<Result<List<MatchOfficialDto>>> GetByTypeAsync(MatchOfficialType type);

    Task<Result<MatchOfficialDto>> GetByIdAsync(int id);

    Task<Result<MatchOfficialDto>> CreateAsync(MatchOfficialCreateDto request);

    Task<Result<MatchOfficialDto>> UpdateAsync(int id, MatchOfficialUpdateDto request);

    Task<Result<bool>> DeleteAsync(int id);
}
