using CarBook.Domain.Entities;
using MediatR;
using Sıralı6.Application.Features.Mediator.Commands.ServiceCommand;
using Sıralı6.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sıralı6.Application.Features.Mediator.Handlers.ServiceHandler
{
    public class CreateServiceCommandHandler : IRequestHandler<CreateServiceCommand>
    {
        private readonly IRepository<Service> _repository;

        public CreateServiceCommandHandler(IRepository<Service> repository)
        {
            _repository = repository;
        }

        public async Task<Unit> Handle(CreateServiceCommand request, CancellationToken cancellationToken)
        {
            await _repository.CreateAsync(new Service
            {               
                 Description = request.Description,
                 IconUrl = request.IconUrl,
                 Title = request.Title,                 
            });
            return Unit.Value;
        }
    }
}
