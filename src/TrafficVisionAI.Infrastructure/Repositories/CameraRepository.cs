using Microsoft.EntityFrameworkCore;
using TrafficVisionAI.Application.Features.Cameras.Interfaces.Repositories;
using TrafficVisionAI.Domain.Entities;
using TrafficVisionAI.Infrastructure.Persistence;

namespace TrafficVisionAI.Infrastructure.Repositories;

public class CameraRepository : ICameraRepository
{
    private readonly ApplicationDbContext _context;

    public CameraRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<Camera>> GetAllAsync()
    {
        return await _context.Cameras.ToListAsync();
    }

    public async Task<Camera?> GetByIdAsync(Guid id)
    {
        return await _context.Cameras.FindAsync(id);
    }

    public async Task AddAsync(Camera camera)
    {
        await _context.Cameras.AddAsync(camera);
    }

    public Task UpdateAsync(Camera camera)
    {
        _context.Cameras.Update(camera);
        return Task.CompletedTask;
    }

    public Task DeleteAsync(Camera camera)
    {
        _context.Cameras.Remove(camera);
        return Task.CompletedTask;
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}           