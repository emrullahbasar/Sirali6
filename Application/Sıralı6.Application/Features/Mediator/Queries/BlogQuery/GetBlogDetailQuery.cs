using MediatR;
using Sıralı6.Application.Features.Mediator.Results.BlogResult;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sıralı6.Application.Features.Mediator.Queries.BlogQuery
{
    public class GetBlogDetailQuery : IRequest<List<GetBlogDetailQueryResult>>
    {
        public int Id { get; set; }

        public GetBlogDetailQuery(int id)
        {
            Id = id;
        }
    }
}
