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
    public class UserLogRepository : IUserLogRepository
    {
        private readonly ApplicationDbContext _context;

        public UserLogRepository(ApplicationDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public async Task<UserLog?> GetByIdAsync(int id)
        {
            return await _context.UserLogs.FindAsync(id);
        }

        public async Task<IEnumerable<UserLog>> GetAllAsync()
        {
            return await _context.UserLogs.ToListAsync();
        }

        public async Task<UserLog> AddAsync(UserLog userLog)
        {
            if (userLog == null)
            {
                throw new ArgumentNullException(nameof(userLog));
            }

            await _context.UserLogs.AddAsync(userLog);
            await _context.SaveChangesAsync();
            return userLog;
        }

        public async Task<UserLog> UpdateAsync(UserLog userLog)
        {
            if (userLog == null)
            {
                throw new ArgumentNullException(nameof(userLog));
            }

            var existingUserLog = await _context.UserLogs.FindAsync(userLog.Id);
            if (existingUserLog == null)
            {
                throw new InvalidOperationException($"UserLog with Id {userLog.Id} not found.");
            }

            _context.Entry(existingUserLog).CurrentValues.SetValues(userLog);
            await _context.SaveChangesAsync();
            return existingUserLog;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var userLog = await _context.UserLogs.FindAsync(id);
            if (userLog == null)
            {
                return false;
            }

            _context.UserLogs.Remove(userLog);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
