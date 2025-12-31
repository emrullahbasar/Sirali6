using CarBook.Domain.Entities;
using Sıralı6.Application.Features.CQRS.Commands.TagCloudCommand;
using Sıralı6.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sıralı6.Application.Features.CQRS.Handlers.TagCloudHandler
{
    public class UpdateTagCloudCommandHandler
    {
        private readonly IRepository<TagCloud> _repository;

        public UpdateTagCloudCommandHandler(IRepository<TagCloud> repository)
        {
            _repository = repository;
        }
        public async Task Handle(UpdateTagCloudCommand command)
        {
            var values = await _repository.GetByIdAsync(command.TagCloudID);
            values.Title = command.Title;
            await _repository.UpdateAsync(values);
        }
    }
}
