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
    public class RemoveSocialMediaCommandHandler : IRequestHandler<RemoveSocialMediaCommand>
    {
        private readonly IRepository<SocialMedias> _repository;

        public RemoveSocialMediaCommandHandler(IRepository<SocialMedias> repository)
        {
            _repository = repository;
        }

        public async Task<Unit> Handle(RemoveSocialMediaCommand request, CancellationToken cancellationToken)
        {
            var value = await _repository.GetByIdAsync(request.Id);
            await _repository.RemoveAsync(value);
            return Unit.Value;
        }
    }
}
