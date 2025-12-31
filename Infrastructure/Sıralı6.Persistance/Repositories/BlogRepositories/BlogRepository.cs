using Microsoft.EntityFrameworkCore;
using Sıralı6.Application.Interfaces.BlogInterfaces;
using Sıralı6.Domain.Entities;
using Sıralı6.Persistance.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sıralı6.Persistance.Repositories.BlogRepository
{
    public class BlogRepository : IBlogRepository
    {
        private readonly Sıralı6Context _sıralı6Context;

        public BlogRepository(Sıralı6Context sıralı6Context)
        {
            _sıralı6Context = sıralı6Context;
        }

        public List<Blog> GetBlogDetail(int id)
        {
            var values = _sıralı6Context.Blogs.Include(x => x.Author).Where(y => y.BlogID == id).ToList();
            return values;
        }


        public List<Blog> GetLast3Blogs()
        {
            var values = _sıralı6Context.Blogs.OrderByDescending(x=>x.BlogID).Take(1).ToList();
            return values;
        }
    }
}