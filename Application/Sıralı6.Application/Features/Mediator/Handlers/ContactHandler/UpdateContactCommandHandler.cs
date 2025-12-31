using CarBook.Domain.Entities;
using MediatR;
using Sıralı6.Application.Features.Mediator.Commands.ContactCommand;
using Sıralı6.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sıralı6.Application.Features.Mediator.Handlers.ContactHandler
{
    public class UpdateContactCommandHandler : IRequestHandler<UpdateContactCommand>
    {
        private readonly IRepository<Contact> _repository;

        public UpdateContactCommandHandler(IRepository<Contact> repository)
        {
            _repository = repository;
        }

        public async Task<Unit> Handle(UpdateContactCommand request, CancellationToken cancellationToken)
        {
            var values = await _repository.GetByIdAsync(request.ContactID);
            values.Email = request.Email;
            values.SendDate = request.SendDate;
            values.Message = request.Message;
            values.Subject = request.Subject;
            values.Name = request.Name;
            await _repository.UpdateAsync(values);
            return Unit.Value;
        }
    }
}
