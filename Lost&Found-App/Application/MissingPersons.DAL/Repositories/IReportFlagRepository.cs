using System;
using System.Collections.Generic;
using System.Text;
using MissingPersons.DAL.Models;

namespace MissingPersons.DAL.Repositories
{
    public interface IReportFlagRepository
    {
        Task<ReportFlag?> GetByIdAsync(int id);
        Task<List<ReportFlag>> GetByReportIdAsync(int reportId);
        Task<List<ReportFlag>> GetByStatusAsync(string status);
        Task<bool> ReportExistsAsync(int reportId);
        Task<bool> UserAlreadyFlaggedAsync(int reportId, int userId);
        Task AddAsync(ReportFlag flag);
        void Update(ReportFlag flag);
        Task<int> SaveChangesAsync();
    }

}
