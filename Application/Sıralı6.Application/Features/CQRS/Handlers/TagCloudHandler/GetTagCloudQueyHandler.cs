using CarBook.Domain.Entities;
using Sıralı6.Application.Features.CQRS.Results.TagCloudResult;
using Sıralı6.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sıralı6.Application.Features.CQRS.Handlers.TagCloudHandler
{
    public class GetTagCloudQueyHandler
    {
        private readonly IRepository<TagCloud> _repository;

        public GetTagCloudQueyHandler(IRepository<TagCloud> repository)
        {
            _repository = repository;
        }
        public async Task<List<GetTagCloudQueryResult>> Handle()
        {
            var values = await _repository.GetAllAsync();
            return values.Select(x => new GetTagCloudQueryResult
            {
                TagCloudID = x.TagCloudID,
                Title = x.Title
            }).ToList();
        }
    }
}
