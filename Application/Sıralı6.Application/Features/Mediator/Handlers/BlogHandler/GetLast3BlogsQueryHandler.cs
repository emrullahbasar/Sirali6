using MediatR;
using Sıralı6.Application.Features.Mediator.Queries.BlogQuery;
using Sıralı6.Application.Features.Mediator.Results.BlogResult;
using Sıralı6.Application.Interfaces.BlogInterfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sıralı6.Application.Features.Mediator.Handlers.BlogHandler
{
    public class GetLast3BlogsQueryHandler : IRequestHandler<GetLast3BlogsByIdQuery, List<GetLast3BlogsQueryResult>>
    {
        private readonly IBlogRepository _repository;

        public GetLast3BlogsQueryHandler(IBlogRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<GetLast3BlogsQueryResult>> Handle(GetLast3BlogsByIdQuery request, CancellationToken cancellationToken)
        {
            var values = _repository.GetLast3Blogs();
            return values.Select(x => new GetLast3BlogsQueryResult
            {
                BlogID = x.BlogID,
                CoverImageUrl= x.CoverImageUrl,
                CreatedTime = x.CreatedTime,
                Description = x.Description,
                Title= x.Title,
            }).ToList();
        }
    }
}
