using Sıralı6.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sıralı6.Application.Features.Mediator.Results.BlogResult
{
    public class GetBlogDetailQueryResult
    {
        public int BlogID { get; set; }
        public string Title { get; set; }
        public string CoverImageUrl { get; set; }
        public DateTime CreatedTime { get; set; }
        public string Description { get; set; }
    }
}
