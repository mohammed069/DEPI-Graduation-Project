using System;
using System.Collections.Generic;
using System.Text;

namespace MissingPersons.BLL.Services
{
    public interface IReportFlagService
    {
        Task<Result<int>> CreateAsync(CreateReportFlagDto dto);
        Task<Result> ReviewAsync(int flagId, int adminId, ReviewReportFlagDto dto);
        Task<Result<List<ReportFlagDto>>> GetByReportAsync(int reportId);
        Task<Result<List<ReportFlagDto>>> GetPendingAsync();
    }

}

