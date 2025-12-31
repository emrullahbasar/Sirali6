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
    public class CreateFooterCommandHandler : IRequestHandler<CreateFooterCommand>
    {
        private readonly IRepository<Footer> _repository;

        public CreateFooterCommandHandler(IRepository<Footer> repository)
        {
            _repository = repository;
        }

        public async Task<Unit> Handle(CreateFooterCommand request, CancellationToken cancellationToken)
        {
            await _repository.CreateAsync(new Footer
            {
                FooterDescription = request.FooterDescription,
                FooterEmail = request.FooterEmail,
                
            });
            return Unit.Value;
        }
    }
}
