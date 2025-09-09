using Blog_CleanArchitecture.Domain.Entities;
using Blog_CleanArchitecture.Domain.Interface;
using Blog_CleanArchitecture.Infrastucture.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Blog_CleanArchitecture.Infrastucture.Repositories
{
    public class BlogRepository : IBlogRepository
    {
        private readonly BlogDbContext _blogdbContext;

        public BlogRepository(BlogDbContext blogDbContext)
        {
            _blogdbContext = blogDbContext;
        }

        public async Task<Blog> CreateAsync(Blog blog)
        {
            await _blogdbContext.Blogs.AddAsync(blog);
            await _blogdbContext.SaveChangesAsync();
            return blog;
        }

        public async Task<int> DeleteAsync(int id)
        {
            return await _blogdbContext.Blogs.Where(model=> model.Id == id).ExecuteDeleteAsync();   
        }

        public async Task<List<Blog>> GetAllAsycn()
        {
            return await _blogdbContext.Blogs.ToListAsync();
        }

        public async Task<Blog> GetByIdAsycn(int id)
        {
            return await _blogdbContext.Blogs.AsNoTracking().FirstOrDefaultAsync(b => b.Id == id);
        }

        public async Task<int> UpdateAsync(int id, Blog blog)
        {
            return await _blogdbContext.Blogs.Where(model => model.Id == id).ExecuteUpdateAsync(setters => setters
            .SetProperty(m => m.Id, blog.Id)
            .SetProperty(m => m.Name, blog.Name)
            .SetProperty(m => m.Description, blog.Description)
            .SetProperty(m => m.Author, blog.Author)
            .SetProperty(m => m.ImageUrl, blog.ImageUrl));
        }
    }
}
