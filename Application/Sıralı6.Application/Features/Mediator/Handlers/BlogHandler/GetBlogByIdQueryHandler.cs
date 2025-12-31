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
    public class GetBlogByIdQueryHandler : IRequestHandler<GetBlogByIdQuery, GetBlogByIdQueryResult>
    {
        private readonly IRepository<Blog> _repository;

        public GetBlogByIdQueryHandler(IRepository<Blog> repository)
        {
            _repository = repository;
        }

        public async Task<GetBlogByIdQueryResult> Handle(GetBlogByIdQuery request, CancellationToken cancellationToken)
        {
            var values = await _repository.GetByIdAsync(request.Id);
            return new GetBlogByIdQueryResult
            {
                BlogID=values.BlogID,
                CoverImageUrl=values.CoverImageUrl,
                Description =values.Description,
                Title=values.Title,
                CreatedTime = values.CreatedTime                
            };
        }
    }
}
