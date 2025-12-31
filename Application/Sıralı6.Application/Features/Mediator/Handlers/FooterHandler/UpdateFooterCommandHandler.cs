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
    public class UpdateFooterCommandHandler : IRequestHandler<UpdateFooterCommand>
    {
        private readonly IRepository<Footer> _repository;

        public UpdateFooterCommandHandler(IRepository<Footer> repository)
        {
            _repository = repository;
        }

        public async Task<Unit> Handle(UpdateFooterCommand request, CancellationToken cancellationToken)
        {
            var values = await _repository.GetByIdAsync(request.FooterID);
            values.FooterDescription = request.FooterDescription;
            values.FooterID = request.FooterID;
            await _repository.UpdateAsync(values);
            return Unit.Value;
        }
    }
}
