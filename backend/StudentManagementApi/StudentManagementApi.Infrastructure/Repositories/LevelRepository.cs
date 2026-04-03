using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using StudentManagementApi.Domain.Entities;
using StudentManagementApi.Domain.Repositories;
using StudentManagementApi.Infrastructure.Data;

namespace StudentManagementApi.Infrastructure.Repositories
{
    public class LevelRepository : ILevelRepository
    {
        private readonly ApplicationDbContext _context;

        public LevelRepository(ApplicationDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public async Task<Level?> GetByIdAsync(int id)
        {
            return await _context.Levels
                .AsNoTracking()
                .FirstOrDefaultAsync(l => l.Id == id);
        }

        public async Task<IEnumerable<Level>> GetAllAsync()
        {
            return await _context.Levels
                .AsNoTracking()
                .OrderBy(l => l.Id)
                .ToListAsync();
        }

        public async Task<Level> AddAsync(Level level)
        {
            if (level == null)
            {
                throw new ArgumentNullException(nameof(level));
            }

            if (level.CreationDate == null)
            {
                level.CreationDate = DateTime.UtcNow;
            }

            await _context.Levels.AddAsync(level);
            await _context.SaveChangesAsync();

            return level;
        }

        public async Task<Level> UpdateAsync(Level level)
        {
            if (level == null)
            {
                throw new ArgumentNullException(nameof(level));
            }

            var existingLevel = await _context.Levels
                .FirstOrDefaultAsync(l => l.Id == level.Id);

            if (existingLevel == null)
            {
                throw new InvalidOperationException($"Level with ID {level.Id} not found.");
            }

            existingLevel.LevelName = level.LevelName;
            // Note: CreationDate is typically not updated

            _context.Levels.Update(existingLevel);
            await _context.SaveChangesAsync();

            return existingLevel;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var level = await _context.Levels
                .FirstOrDefaultAsync(l => l.Id == id);

            if (level == null)
            {
                return false;
            }

            _context.Levels.Remove(level);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}
