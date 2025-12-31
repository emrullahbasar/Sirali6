using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sıralı6.Dto.BlogDtos
{
    public class ResultLast3Blogs
    {
        public int blogID { get; set; }
        public string title { get; set; }
        public string coverImageUrl { get; set; }
        public DateTime createdTime { get; set; }
        public string description { get; set; }
    }
}
