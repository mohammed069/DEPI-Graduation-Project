using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using MissingPersons.DAL.Models;

namespace MissingPersons.DAL.Repositories;

public class ReportFlagRepository : IReportFlagRepository
{
    private readonly LostFoundContext _context;
    
    public ReportFlagRepository(LostFoundContext context)
    {
        _context = context;
    }

    public async Task<ReportFlag?> GetByIdAsync(int id)
    {
        return await _context.ReportFlags.FirstOrDefaultAsync(f => f.Id == id);
    }

    public async Task<List<ReportFlag>> GetByReportIdAsync(int reportId)
    {
        return await _context.ReportFlags
            .AsNoTracking()
            .Where(f => f.ReportId == reportId)
            .OrderByDescending(f => f.Id)
            .ToListAsync();
    }

    public async Task<List<ReportFlag>> GetByStatusAsync(string status)
    {
        return await _context.ReportFlags
            .AsNoTracking()
            .Where(f => f.Status == status)
            .OrderBy(f => f.Id)
            .ToListAsync();
    }

    public async Task<bool> ReportExistsAsync(int reportId)
    {
        return await _context.Reports.AnyAsync(r => r.Id == reportId && r.IsDeleted != true);
    }

    public async Task<bool> UserAlreadyFlaggedAsync(int reportId, int userId)
    {
        return await _context.ReportFlags
            .AnyAsync(f => f.ReportId == reportId && f.ReportedByUserId == userId);
    }

    public async Task AddAsync(ReportFlag flag)
    {
        await _context.ReportFlags.AddAsync(flag);
    }

    public void Update(ReportFlag flag)
    {
        _context.ReportFlags.Update(flag);
    }

    public async Task<int> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync();
    }
}
