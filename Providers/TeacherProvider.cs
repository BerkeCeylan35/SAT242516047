using Microsoft.EntityFrameworkCore;
using OgretmenPerformansTakip.Data;
using OgretmenPerformansTakip.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Providers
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
            // Sıralamayı ters yapalım ki yeni eklenen en üstte görünsün
            return await _uow.Context.Teachers
                                     .AsNoTracking()
                                     .OrderByDescending(t => t.TeacherId)
                                     .ToListAsync();
        }

        public async Task InsertAsync(string firstName, string lastName, string branch, string sicilNo, string userId)
        {
            // MADDE 11: Ekleme işlemi için SP kullanımı
            // sp_InsertTeacher prosedürünü çağırıyoruz.
            await _uow.Context.Database.ExecuteSqlRawAsync(
                "EXEC sp_InsertTeacher @FirstName={0}, @LastName={1}, @Branch={2}, @SicilNo={3}, @CreatedBy={4}",
                firstName, lastName, branch, sicilNo, userId);
        }


        public async Task UpdateAsync(int teacherId, string firstName, string lastName, string branch, string sicilNo)
        {
            // MADDE 11: Güncelleme işlemi için SP kullanımı
            // sp_UpdateTeacher prosedürünün veritabanında oluşturulmuş olması gerekir.
            await _uow.Context.Database.ExecuteSqlRawAsync(
                "EXEC sp_UpdateTeacher @TeacherId={0}, @FirstName={1}, @LastName={2}, @Branch={3}, @SicilNo={4}",
                teacherId, firstName, lastName, branch, sicilNo);
        }

        public async Task DeleteAsync(int teacherId)
        {
            // MADDE 11: Silme (Soft Delete) işlemi için SP kullanımı
            // sp_DeleteTeacher prosedürünün veritabanında oluşturulmuş olması gerekir.
            await _uow.Context.Database.ExecuteSqlRawAsync(
                "EXEC sp_DeleteTeacher @TeacherId={0}", teacherId);
        }

        // STORED PROCEDURE ÇAĞIRAN METOT
        public async Task<List<Teacher>> GetActiveTeachersViaSPAsync()
        {
            // Entity Framework, dönen sonucu otomatik olarak Teacher nesnesine çevirir.
            // DİKKAT: Sütun isimleri Teacher sınıfındakiyle birebir aynı olmalı (zaten SELECT * dedik, aynıdır)
            return await _uow.Context.Teachers
                                     .FromSqlRaw("EXEC sp_GetActiveTeachers")
                                     .AsNoTracking()
                                     .ToListAsync();
        }
    }
}