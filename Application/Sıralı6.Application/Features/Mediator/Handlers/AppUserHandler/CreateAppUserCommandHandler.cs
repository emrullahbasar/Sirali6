using MediatR;
using Sıralı6.Application.Enums;
using Sıralı6.Application.Features.Mediator.Commands.AppUserCommand;
using Sıralı6.Application.Interfaces;
using Sıralı6.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sıralı6.Application.Features.Mediator.Handlers.AppUserHandler
{
    public class CreateAppUserCommandHandler : IRequestHandler<CreateAppUserCommand>
    {
        private readonly IRepository<AppUser> _repository;

        public CreateAppUserCommandHandler(IRepository<AppUser> repository)
        {
            _repository = repository;
        }

        public async Task<Unit> Handle(CreateAppUserCommand request, CancellationToken cancellationToken)
        {
            await _repository.CreateAsync(new AppUser
            {
                UserName = request.UserName,
                Password = request.PassWord,
                AppRoleId = (int)RolesType.Kullanıcı,
                Email = request.Email,
                Name = request.UserName,
                SurName = request.UserName            

            });
            return Unit.Value;
        }
    }
}
