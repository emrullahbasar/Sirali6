using MediatR;
using Sıralı6.Application.Features.Mediator.Queries.AppUserQuery;
using Sıralı6.Application.Features.Mediator.Results.AppUserResult;
using Sıralı6.Application.Interfaces;
using Sıralı6.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sıralı6.Application.Features.Mediator.Handlers.AppUserHandler
{
    public class GetCheckAppUserQueryHandler : IRequestHandler<GetCheckAppUserQuery, GetCheckAppUserQueryResult>
    {
        private readonly IRepository<AppUser> _appUserRepository;
        private readonly IRepository<AppRole> _appRoleRepository;

        public GetCheckAppUserQueryHandler(IRepository<AppRole> appRoleRepository, IRepository<AppUser> appUserRepository)
        {
            _appRoleRepository = appRoleRepository;
            _appUserRepository = appUserRepository;
        }

        public async Task<GetCheckAppUserQueryResult> Handle(GetCheckAppUserQuery request, CancellationToken cancellationToken)
        {
            var values = new GetCheckAppUserQueryResult();
            var user= await _appUserRepository.GetByFilterAsync(x=>x.UserName==request.UserName&& x.Password==request.PassWord);
            if (user == null)
            {
                values.IsExist = false;
            }
            else
            {
                values.IsExist= true;
                values.UserName=user.UserName;
                values.Role = (await _appRoleRepository.GetByFilterAsync(x => x.AppRoleId == user.AppRoleId))?.AppRoleName;
                values.Id = user.AppRoleId; 

            }
            return values;
        }
    }
}
