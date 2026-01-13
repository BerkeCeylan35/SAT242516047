﻿using Microsoft.EntityFrameworkCore;
using OgretmenPerformansTakip.Data;
using OgretmenPerformansTakip.Models;

namespace OgretmenPerformansTakip.Providers
{
    public class PerformanceCriterionProvider
    {
        private readonly IUnitOfWork _uow;

        public PerformanceCriterionProvider(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<List<PerformanceCriterion>> GetAllAsync()
        {
            return await _uow.Context.PerformanceCriteria
                                     .AsNoTracking()
                                     .OrderBy(c => c.CriteriaName) // İsim sırasına göre gelsin
                                     .ToListAsync();
        }

        public async Task InsertAsync(string name)
        {
            var newCriteria = new PerformanceCriterion
            {
                CriteriaName = name
            };

            await _uow.Context.PerformanceCriteria.AddAsync(newCriteria);
            await _uow.SaveAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var criteria = await _uow.Context.PerformanceCriteria.FindAsync(id);
            if (criteria != null)
            {
                _uow.Context.PerformanceCriteria.Remove(criteria);
                await _uow.SaveAsync();
            }
        }
    }
}