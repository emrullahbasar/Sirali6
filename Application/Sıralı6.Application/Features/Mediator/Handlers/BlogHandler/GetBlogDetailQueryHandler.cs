using MediatR;
using Sıralı6.Application.Features.Mediator.Queries.BlogQuery;
using Sıralı6.Application.Features.Mediator.Results.BlogResult;
using Sıralı6.Application.Interfaces;
using Sıralı6.Application.Interfaces.BlogInterfaces;
using Sıralı6.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sıralı6.Application.Features.Mediator.Handlers.BlogHandler
{
    public class GetBlogDetailQueryHandler : IRequestHandler<GetBlogDetailQuery, List<GetBlogDetailQueryResult>>
    {
        private readonly IBlogRepository _repository;

        public GetBlogDetailQueryHandler(IBlogRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<GetBlogDetailQueryResult>> Handle(GetBlogDetailQuery request, CancellationToken cancellationToken)
        {
            var values = _repository.GetBlogDetail(request.Id);
            return values.Select(x => new GetBlogDetailQueryResult
            {
                BlogID = x.BlogID,
                Description=x.Description,
                CoverImageUrl=x.CoverImageUrl,
                CreatedTime=x.CreatedTime,
                Title=x.Title
                
            }).ToList();
        }
    }
}
