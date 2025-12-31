using CarBook.Domain.Entities;
using Sıralı6.Application.Features.CQRS.Queries.TagCloudQuery;
using Sıralı6.Application.Features.CQRS.Results.TagCloudResult;
using Sıralı6.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sıralı6.Application.Features.CQRS.Handlers.TagCloudHandler
{
    public class GetTagCloudByIdQueryHandler
    {
        private readonly IRepository<TagCloud> _repository;

        public GetTagCloudByIdQueryHandler(IRepository<TagCloud> repository)
        {
            _repository = repository;
        }
        public async Task<GetTagCloudByIdQueryResult> Handle(GetTagCloudByIdQuery query)
        {
            var values = await _repository.GetByIdAsync(query.Id);
            return new GetTagCloudByIdQueryResult
            {
                Title = values.Title,
                TagCloudID = values.TagCloudID,
            };
        }
    }
}
