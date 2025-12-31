using Sıralı6.Application.Features.CQRS.Queries.BannerQuery;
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
    public class GetBannerByIdQueryHandler
    {
        private readonly IRepository<Banner> _repository;

        public GetBannerByIdQueryHandler(IRepository<Banner> repository)
        {
            _repository = repository;
        }
        public async Task<GetBannerByIdQueryResult>Handle(GetBannerByIdQuery query)
        {
            var values= await _repository.GetByIdAsync(query.Id);
            return new GetBannerByIdQueryResult
            {
                Description=values.Description,
                BannerID=values.BannerID,
                Title=values.Title,   
            };
        }       
    }
}
