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
    public class UpdateSocialMediaCommandHandler : IRequestHandler<UpdateSocialMediaCommand>
    {
        private readonly IRepository<SocialMedias> _repository;

        public UpdateSocialMediaCommandHandler(IRepository<SocialMedias> repository)
        {
            _repository = repository;
        }

        public async Task<Unit> Handle(UpdateSocialMediaCommand request, CancellationToken cancellationToken)
        {
            var values = await _repository.GetByIdAsync(request.SocialMediasID);
            values.SocialMediaName = request.SocialMediaName;
            values.SocialMediaUrl = request.SocialMediaUrl;
            values.SocialMediaIconUrl = request.SocialMediaIconUrl;
            await _repository.UpdateAsync(values);
            return Unit.Value;

        }
    }
}
