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
    public class CreateAuthorCommandHandler
    {
        private readonly IRepository<Author> _repository;

        public CreateAuthorCommandHandler(IRepository<Author> repository)
        {
            _repository = repository;
        }
        public async Task Handle(CreateAuthorCommand command)
        {
            await _repository.CreateAsync(new Author
            {  
                AuthorDescription = command.AuthorDescription,
                AuthorName = command.AuthorName,
                AuthorImageUrl = command.AuthorImageUrl,
            });
        }
    }
}
