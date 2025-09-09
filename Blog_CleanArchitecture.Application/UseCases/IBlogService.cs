using Blog_CleanArchitecture.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Blog_CleanArchitecture.Application.Services
{
    public interface IBlogService
    {
        Task<List<Blog>> GetAllAsycn();

        Task<Blog> GetByIdAsycn(int id);

        Task<Blog> CreateAsync(Blog blog);

        Task<int> UpdateAsync(int id, Blog blog);

        Task<int> DeleteAsync(int id);
    }
}
