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
    public class UpdateServiceCommandHandler : IRequestHandler<UpdateServiceCommand>
    {
        private readonly IRepository<Service> _repository;

        public UpdateServiceCommandHandler(IRepository<Service> repository)
        {
            _repository = repository;
        }

        public async Task<Unit> Handle(UpdateServiceCommand request, CancellationToken cancellationToken)
        {
            var values = await _repository.GetByIdAsync(request.ServiceID);
            values.Description = request.Description;
            values.Title = request.Title;
            values.IconUrl = request.IconUrl;
            await _repository.UpdateAsync(values);
            return Unit.Value;
        }
    }
}
