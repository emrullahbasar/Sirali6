using MediatR;
using Sıralı6.Application.Features.Mediator.Queries.SocialMediaQuery;
using Sıralı6.Application.Features.Mediator.Results.SocialMediaResult;
using Sıralı6.Application.Interfaces;
using Sıralı6.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sıralı6.Application.Features.Mediator.Handlers.SocialMediaHandler
{
    public class GetSocialMediaQueryHandler : IRequestHandler<GetSocialMediaQuery, List<GetSocialMediaQueryResult>>
    {
        private readonly IRepository<SocialMedias> _repository;

        public GetSocialMediaQueryHandler(IRepository<SocialMedias> repository)
        {
            _repository = repository;
        }

        public async Task<List<GetSocialMediaQueryResult>> Handle(GetSocialMediaQuery request, CancellationToken cancellationToken)
        {
            var values = await _repository.GetAllAsync();
            return values.Select(x=> new GetSocialMediaQueryResult
            {
                SocialMediaName=x.SocialMediaName,
                SocialMediasID=x.SocialMediasID,
                SocialMediaUrl=x.SocialMediaUrl,
                SocialMediaIconUrl=x.SocialMediaIconUrl,
            }).ToList();
        }
    }
}
