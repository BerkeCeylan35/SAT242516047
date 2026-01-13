﻿using Microsoft.EntityFrameworkCore;
using OgretmenPerformansTakip.Data;
using OgretmenPerformansTakip.Models;

namespace OgretmenPerformansTakip.Providers
{
    public class PerformanceProvider
    {
        private readonly IUnitOfWork _uow;

        public PerformanceProvider(IUnitOfWork uow)
        {
            _uow = uow;
        }

        // Bir öğretmene ait puanları getir
        public async Task<List<TeacherPerformance>> GetByTeacherIdAsync(int teacherId)
        {
            return await _uow.Context.TeacherPerformances
                                     .Include(p => p.Criteria) // Kriter ismini de çek
                                     .Where(p => p.TeacherId == teacherId)
                                     .AsNoTracking()
                                     .ToListAsync();
        }

        // Puanları Kaydet veya Güncelle
        public async Task SaveScoreAsync(int teacherId, int criteriaId, int score)
        {
            // Bu öğretmenin bu kriterden daha önce notu var mı?
            var existing = await _uow.Context.TeacherPerformances
                                     .FirstOrDefaultAsync(p => p.TeacherId == teacherId && p.CriteriaId == criteriaId);

            if (existing != null)
            {
                // Varsa güncelle
                existing.Score = score;
            }
            else
            {
                // Yoksa yeni ekle
                var newPerf = new TeacherPerformance
                {
                    TeacherId = teacherId,
                    CriteriaId = criteriaId,
                    Score = score
                };
                await _uow.Context.TeacherPerformances.AddAsync(newPerf);
            }

            await _uow.SaveAsync();
        }
    }
}