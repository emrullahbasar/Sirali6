using Sıralı6.Application.Features.CQRS.Results.BannerResult;
using Sıralı6.Application.Interfaces;
using Sıralı6.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sıralı6.Application.Features.CQRS.Handlers.BannerHandler
{
    public class GetBannerQueryHandler
    {
        private readonly IRepository<Banner> _repository;

        public GetBannerQueryHandler(IRepository<Banner> repository)
        {
            _repository = repository;
        }
        public async Task<List<GetBannerQueryResult>> Handle ()
        {
            var values= await _repository.GetAllAsync();
            return values.Select(x=> new GetBannerQueryResult
            {
                BannerID = x.BannerID,
                Description = x.Description,
                Title= x.Title,
            }).ToList();
        }
    }
}
