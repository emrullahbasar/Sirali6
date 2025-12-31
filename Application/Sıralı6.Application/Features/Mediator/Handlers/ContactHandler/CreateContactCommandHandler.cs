using CarBook.Domain.Entities;
using MediatR;
using Sıralı6.Application.Features.Mediator.Commands.ContactCommand;
using Sıralı6.Application.Interfaces;
using Sıralı6.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sıralı6.Application.Features.Mediator.Handlers.ContactHandler
{
    public class CreateContactCommandHandler : IRequestHandler<CreateContactCommand>
    {
        private readonly IRepository<Contact>  _repository;

        public CreateContactCommandHandler(IRepository<Contact> repository)
        {
            _repository = repository;
        }

        public async Task<Unit> Handle(CreateContactCommand request, CancellationToken cancellationToken)
        {
            await _repository.CreateAsync(new Contact
            {
                Email = request.Email,
                Message = request.Message,
                Subject = request.Subject,
                Name = request.Name,
                SendDate = request.SendDate,
            });
            return Unit.Value;
        }
    }
}
