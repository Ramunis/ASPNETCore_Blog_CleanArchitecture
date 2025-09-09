using Blog_CleanArchitecture.Domain.Entities;
using Blog_CleanArchitecture.Domain.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;

namespace Blog_CleanArchitecture.Application.Services
{
    public class BlogService : IBlogService
    {
        private readonly IBlogRepository _blogRepository;
        public BlogService(IBlogRepository blogRepository) 
        {
            _blogRepository = blogRepository;
        }
        public async Task<Blog> CreateAsync(Blog blog)
        {
            return await _blogRepository.CreateAsync(blog);
        }

        public async Task<int> DeleteAsync(int id)
        {
            return await _blogRepository.DeleteAsync(id);
        }

        public async Task<List<Blog>> GetAllAsycn()
        {
            return await _blogRepository.GetAllAsycn();
        }

        public async Task<Blog> GetByIdAsycn(int id)
        {
            return await _blogRepository.GetByIdAsycn(id);
        }

        public async Task<int> UpdateAsync(int id, Blog blog)
        {
            return await _blogRepository.UpdateAsync(id, blog);
        }
    }
}
