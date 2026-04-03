using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using AdminApi.Domain.Entities;
using AdminApi.Domain.Repositories;
using AdminApi.Infrastructure.Data;

namespace AdminApi.Infrastructure.Repositories
{
    public class NewsRepository : INewsRepository
    {
        private readonly ApplicationDbContext _context;

        public NewsRepository(ApplicationDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public async Task<News?> GetByIdAsync(int id)
        {
            return await _context.News.FindAsync(id);
        }

        public async Task<IEnumerable<News>> GetAllAsync()
        {
            return await _context.News.ToListAsync();
        }

        public async Task<News> AddAsync(News news)
        {
            if (news == null)
            {
                throw new ArgumentNullException(nameof(news));
            }

            await _context.News.AddAsync(news);
            await _context.SaveChangesAsync();
            return news;
        }

        public async Task<News> UpdateAsync(News news)
        {
            if (news == null)
            {
                throw new ArgumentNullException(nameof(news));
            }

            var existingNews = await _context.News.FindAsync(news.Id);
            if (existingNews == null)
            {
                throw new InvalidOperationException($"News with ID {news.Id} not found.");
            }

            _context.Entry(existingNews).CurrentValues.SetValues(news);
            await _context.SaveChangesAsync();
            return existingNews;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var news = await _context.News.FindAsync(id);
            if (news == null)
            {
                return false;
            }

            _context.News.Remove(news);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}