using MediatR;
using Sıralı6.Application.Features.Mediator.Commands.FooterCommand;
using Sıralı6.Application.Interfaces;
using Sıralı6.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sıralı6.Application.Features.Mediator.Handlers.FooterHandler
{
    public class RemoveFooterCommandHandler : IRequestHandler<RemoveFooterCommand>
    {
        private readonly IRepository<Footer> _repository;

        public RemoveFooterCommandHandler(IRepository<Footer> repository)
        {
            _repository = repository;
        }

        public async Task<Unit> Handle(RemoveFooterCommand request, CancellationToken cancellationToken)
        {
            var value = await _repository.GetByIdAsync(request.Id);
            await _repository.RemoveAsync(value);
            return Unit.Value;
        }
    }
}
