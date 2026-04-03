using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using EnrollmentApi.Domain.Entities;
using EnrollmentApi.Domain.Repositories;
using EnrollmentApi.Infrastructure.Data;

namespace EnrollmentApi.Infrastructure.Repositories
{
    public class SessionRepository : ISessionRepository
    {
        private readonly ApplicationDbContext _context;

        public SessionRepository(ApplicationDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public async Task<Session?> GetByIdAsync(int id)
        {
            return await _context.Sessions
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.Id == id);
        }

        public async Task<IEnumerable<Session>> GetAllAsync()
        {
            return await _context.Sessions
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Session> AddAsync(Session session)
        {
            if (session == null)
            {
                throw new ArgumentNullException(nameof(session));
            }

            await _context.Sessions.AddAsync(session);
            await _context.SaveChangesAsync();
            return session;
        }

        public async Task<Session> UpdateAsync(Session session)
        {
            if (session == null)
            {
                throw new ArgumentNullException(nameof(session));
            }

            var existingSession = await _context.Sessions.FindAsync(session.Id);
            if (existingSession == null)
            {
                throw new InvalidOperationException($"Session with Id {session.Id} not found.");
            }

            _context.Entry(existingSession).CurrentValues.SetValues(session);
            await _context.SaveChangesAsync();
            return existingSession;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var session = await _context.Sessions.FindAsync(id);
            if (session == null)
            {
                return false;
            }

            _context.Sessions.Remove(session);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
