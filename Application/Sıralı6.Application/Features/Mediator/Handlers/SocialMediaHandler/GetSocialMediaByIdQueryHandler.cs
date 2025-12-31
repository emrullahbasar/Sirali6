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
    public class GetSocialMediaByIdQueryHandler : IRequestHandler<GetSocialMediaByIdQuery, GetSocialMediaByIdQueryResult>
    {
        private readonly IRepository<SocialMedias> _repository;

        public GetSocialMediaByIdQueryHandler(IRepository<SocialMedias> repository)
        {
            _repository = repository;
        }

        public async Task<GetSocialMediaByIdQueryResult> Handle(GetSocialMediaByIdQuery request, CancellationToken cancellationToken)
        {
            var values= await _repository.GetByIdAsync(request.Id);
            return new GetSocialMediaByIdQueryResult
            {
                SocialMediaName=values.SocialMediaName,
                SocialMediasID=values.SocialMediasID,
                SocialMediaUrl=values.SocialMediaUrl,
                SocialMediaIconUrl=values.SocialMediaIconUrl,
            };
        }
    }
}
