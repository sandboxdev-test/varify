using Microsoft.EntityFrameworkCore;
using Varify.Application.Abstractions.Services;
using Varify.Application.Common;
using Varify.Application.DTOs.MatchOfficials;
using Varify.Domain.Entities;
using Varify.Domain.Enums;
using Varify.Infrastructure.Persistence;

namespace Varify.Infrastructure.Services;

public class MatchOfficialService : IMatchOfficialService
{
    private readonly VarifyDbContext _context;

    public MatchOfficialService(VarifyDbContext context)
    {
        _context = context;
    }

    public async Task<Result<List<MatchOfficialDto>>> GetAllAsync()
    {
        var officials = await _context.MatchOfficials
            .AsNoTracking()
            .OrderBy(x => x.FullName)
            .Select(x => new MatchOfficialDto
            {
                Id = x.Id,
                FullName = x.FullName,
                Type = x.Type
            })
            .ToListAsync();

        return Result<List<MatchOfficialDto>>.Ok(officials);
    }

    public async Task<Result<List<MatchOfficialDto>>> GetByTypeAsync(MatchOfficialType type)
    {
        var officials = await _context.MatchOfficials
            .AsNoTracking()
            .Where(x => x.Type == type)
            .OrderBy(x => x.FullName)
            .Select(x => new MatchOfficialDto
            {
                Id = x.Id,
                FullName = x.FullName,
                Type = x.Type
            })
            .ToListAsync();

        return Result<List<MatchOfficialDto>>.Ok(officials);
    }

    public async Task<Result<MatchOfficialDto>> GetByIdAsync(int id)
    {
        var official = await _context.MatchOfficials
            .AsNoTracking()
            .Where(x => x.Id == id)
            .Select(x => new MatchOfficialDto
            {
                Id = x.Id,
                FullName = x.FullName,
                Type = x.Type
            })
            .FirstOrDefaultAsync();

        if (official is null)
        {
            return Result<MatchOfficialDto>.Fail("Görevli bulunamadı.");
        }

        return Result<MatchOfficialDto>.Ok(official);
    }

    public async Task<Result<MatchOfficialDto>> CreateAsync(MatchOfficialCreateDto request)
    {
        var fullName = request.FullName?.Trim();

        if (string.IsNullOrWhiteSpace(fullName))
        {
            return Result<MatchOfficialDto>.Fail("İsim zorunludur.");
        }

        if (fullName.Length > 100)
        {
            return Result<MatchOfficialDto>.Fail("İsim en fazla 100 karakter olabilir.");
        }

        var duplicateExists = await _context.MatchOfficials
            .AsNoTracking()
            .AnyAsync(x => x.Type == request.Type && x.FullName.ToLower() == fullName.ToLower());

        if (duplicateExists)
        {
            return Result<MatchOfficialDto>.Fail("Bu isimde bir görevli zaten kayıtlı.");
        }

        var official = new MatchOfficial
        {
            FullName = fullName,
            Type = request.Type,
            CreatedAt = DateTime.UtcNow
        };

        await _context.MatchOfficials.AddAsync(official);
        await _context.SaveChangesAsync();

        return Result<MatchOfficialDto>.Ok(
            new MatchOfficialDto { Id = official.Id, FullName = official.FullName, Type = official.Type },
            "Görevli eklendi.");
    }

    public async Task<Result<MatchOfficialDto>> UpdateAsync(int id, MatchOfficialUpdateDto request)
    {
        var fullName = request.FullName?.Trim();

        if (string.IsNullOrWhiteSpace(fullName))
        {
            return Result<MatchOfficialDto>.Fail("İsim zorunludur.");
        }

        if (fullName.Length > 100)
        {
            return Result<MatchOfficialDto>.Fail("İsim en fazla 100 karakter olabilir.");
        }

        var official = await _context.MatchOfficials
            .FirstOrDefaultAsync(x => x.Id == id);

        if (official is null)
        {
            return Result<MatchOfficialDto>.Fail("Görevli bulunamadı.");
        }

        var duplicateExists = await _context.MatchOfficials
            .AsNoTracking()
            .AnyAsync(x =>
                x.Id != id &&
                x.Type == request.Type &&
                x.FullName.ToLower() == fullName.ToLower());

        if (duplicateExists)
        {
            return Result<MatchOfficialDto>.Fail("Bu isimde başka bir görevli zaten kayıtlı.");
        }

        official.FullName = fullName;
        official.Type = request.Type;
        official.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return Result<MatchOfficialDto>.Ok(
            new MatchOfficialDto { Id = official.Id, FullName = official.FullName, Type = official.Type },
            "Görevli güncellendi.");
    }

    public async Task<Result<bool>> DeleteAsync(int id)
    {
        var official = await _context.MatchOfficials
            .FirstOrDefaultAsync(x => x.Id == id);

        if (official is null)
        {
            return Result<bool>.Fail("Görevli bulunamadı.");
        }

        _context.MatchOfficials.Remove(official);
        await _context.SaveChangesAsync();

        return Result<bool>.Ok(true, "Görevli silindi.");
    }
}
