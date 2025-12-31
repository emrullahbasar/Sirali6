using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;

namespace Sıralı6.Application.Features.CQRS.Results.AuthorResult
{
    public class GetAuthorByIdQueryResult
    {
        public int AuthorID { get; set; }
        public string AuthorName { get; set; }
        public string AuthorImageUrl { get; set; }
        public string AuthorDescription { get; set; }
    }
}
