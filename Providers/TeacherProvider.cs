using Microsoft.EntityFrameworkCore;
using OgretmenPerformansTakip.Data;
using OgretmenPerformansTakip.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace OgretmenPerformansTakip.Providers
{
    public class TeacherProvider
    {
        private readonly IUnitOfWork _uow;

        public TeacherProvider(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<List<Teacher>> GetAllAsync()
        {
            return await _uow.Context.Teachers
                                     .AsNoTracking()
                                     .OrderByDescending(t => t.TeacherId)
                                     .ToListAsync();
        }

        public async Task InsertAsync(string firstName, string lastName, string branch, string sicilNo, string userId)
        {
            await _uow.Context.Database.ExecuteSqlRawAsync(
                "EXEC sp_InsertTeacher @FirstName={0}, @LastName={1}, @Branch={2}, @SicilNo={3}, @CreatedBy={4}",
                firstName, lastName, branch, sicilNo, userId);
        }


        public async Task UpdateAsync(int teacherId, string firstName, string lastName, string branch, string sicilNo)
        {
            await _uow.Context.Database.ExecuteSqlRawAsync(
                "EXEC sp_UpdateTeacher @TeacherId={0}, @FirstName={1}, @LastName={2}, @Branch={3}, @SicilNo={4}",
                teacherId, firstName, lastName, branch, sicilNo);
        }

        public async Task DeleteAsync(int teacherId)
        {
            await _uow.Context.Database.ExecuteSqlRawAsync(
                "EXEC sp_DeleteTeacher @TeacherId={0}", teacherId);
        }

        public async Task<List<Teacher>> GetActiveTeachersViaSPAsync()
        {
            return await _uow.Context.Teachers
                                     .FromSqlRaw("EXEC sp_GetActiveTeachers")
                                     .AsNoTracking()
                                     .ToListAsync();
        }

        public async Task<List<Teacher>> GetTeachersDynamicAsync(TeacherParameter parameters)
        {
            var pSearch = string.IsNullOrEmpty(parameters.SearchText) ? (object)DBNull.Value : parameters.SearchText;
            var pBranch = string.IsNullOrEmpty(parameters.Branch) ? (object)DBNull.Value : parameters.Branch;
            var pOrderBy = string.IsNullOrEmpty(parameters.OrderBy) ? (object)DBNull.Value : parameters.OrderBy;

            return await _uow.Context.Teachers
                .FromSqlRaw("EXEC sp_GetTeachers_Dynamic @SearchText={0}, @Branch={1}, @PageNumber={2}, @PageSize={3}, @OrderBy={4}", 
                            pSearch, pBranch, parameters.PageNumber, parameters.PageSize, pOrderBy)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<List<string>> GetBranchesAsync()
        {
            return await _uow.Context.Database
                .SqlQueryRaw<string>("EXEC sp_GetBranches")
                .ToListAsync();
        }
    }
}