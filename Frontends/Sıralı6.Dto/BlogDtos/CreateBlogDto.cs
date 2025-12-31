using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sıralı6.Dto.BlogDtos
{
    public class CreateBlogDto
    {
        public string Title { get; set; }
        public string CoverImageUrl { get; set; }
        public string Description { get; set; }
    }
}
