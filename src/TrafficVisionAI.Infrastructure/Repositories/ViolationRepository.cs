using Microsoft.EntityFrameworkCore;
using TrafficVisionAI.Application.Features.Violations.Interfaces.Repositories;
using TrafficVisionAI.Domain.Entities;
using TrafficVisionAI.Infrastructure.Persistence;

namespace TrafficVisionAI.Infrastructure.Repositories;

public class ViolationRepository : IViolationRepository
{
    private readonly ApplicationDbContext _context;

    public ViolationRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<Violation>> GetAllAsync()
    {
        return await _context.Violations
            .Include(v => v.Vehicle)
            .Include(v => v.Camera)
            .ToListAsync();
    }

    public async Task<Violation?> GetByIdAsync(Guid id)
    {
        return await _context.Violations
            .Include(v => v.Vehicle)
            .Include(v => v.Camera)
            .FirstOrDefaultAsync(v => v.Id == id);
    }

    public async Task AddAsync(Violation violation)
    {
        await _context.Violations.AddAsync(violation);
    }

    public Task UpdateAsync(Violation violation)
    {
        _context.Violations.Update(violation);
        return Task.CompletedTask;
    }

    public Task DeleteAsync(Violation violation)
    {
        _context.Violations.Remove(violation);
        return Task.CompletedTask;
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}