using MediatR;
using Sıralı6.Application.Features.Mediator.Commands.SocialMediaCommand;
using Sıralı6.Application.Interfaces;
using Sıralı6.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sıralı6.Application.Features.Mediator.Handlers.SocialMediaHandler
{
    public class CreateSocialMediaCommandHandler : IRequestHandler<CreateSocialMediaCommand>
    {
        private readonly IRepository<SocialMedias> _repository;

        public CreateSocialMediaCommandHandler(IRepository<SocialMedias> repository)
        {
            _repository = repository;
        }

        public async Task<Unit> Handle(CreateSocialMediaCommand request, CancellationToken cancellationToken)
        {
            await _repository.CreateAsync(new SocialMedias
            {
                SocialMediaName = request.SocialMediaName,
                SocialMediaUrl = request.SocialMediaUrl,
                SocialMediaIconUrl=request.SocialMediaIconUrl,
            });
            return Unit.Value;
        }
    }
}
