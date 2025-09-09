using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Blog_CleanArchitecture.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Blog_CleanArchitecture.Infrastucture.Data
{
    public class BlogDbContext : DbContext
    {
        public BlogDbContext(DbContextOptions<BlogDbContext> dbContextOptions) : base(dbContextOptions) 
        {
            Database.EnsureCreated();
        }

        public DbSet<Blog> Blogs { get; set; }

    }
}
