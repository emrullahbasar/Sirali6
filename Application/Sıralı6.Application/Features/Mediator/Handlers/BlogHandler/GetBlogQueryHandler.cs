using MediatR;
using Sıralı6.Application.Features.Mediator.Queries.BlogQuery;
using Sıralı6.Application.Features.Mediator.Results.BlogResult;
using Sıralı6.Application.Interfaces;
using Sıralı6.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sıralı6.Application.Features.Mediator.Handlers.BlogHandler
{
    public class GetBlogQueryHandler : IRequestHandler<GetBlogQuery, List<GetBlogQueryResult>>
    {
        private readonly IRepository<Blog> _repository;

        public GetBlogQueryHandler(IRepository<Blog> repository)
        {
            _repository = repository;
        }

        public async Task<List<GetBlogQueryResult>> Handle(GetBlogQuery request, CancellationToken cancellationToken)
        {
            var values = await _repository.GetAllAsync();
            return values.Select(x => new GetBlogQueryResult
            {
                BlogID = x.BlogID,
                CoverImageUrl = x.CoverImageUrl,
                CreatedTime = x.CreatedTime,
                Description = x.Description,
                Title = x.Title
            }).ToList();
        }
    }
}
