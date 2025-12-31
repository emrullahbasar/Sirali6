using Sıralı6.Application.Features.CQRS.Commands.AuthorCommand;
using Sıralı6.Application.Interfaces;
using Sıralı6.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sıralı6.Application.Features.CQRS.Handlers.AuthorHandler
{
    public class UpdateAuthorCommandHandler
    {
       private readonly IRepository<Author> _repository;

        public UpdateAuthorCommandHandler(IRepository<Author> repository)
        {
            _repository = repository;
        }
        public async Task Handle(UpdateAuthorCommand command)
        {
            var values = await _repository.GetByIdAsync(command.AuthorID);
            values.AuthorDescription = command.AuthorDescription;
            values.AuthorImageUrl = command.AuthorImageUrl;
            values.AuthorName = command.AuthorName;
            await _repository.UpdateAsync(values);
        }
    }
}
