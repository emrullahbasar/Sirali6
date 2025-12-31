using MediatR;
using Sıralı6.Application.Features.Mediator.Results.AppUserResult;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sıralı6.Application.Features.Mediator.Queries.AppUserQuery
{
    public class GetCheckAppUserQuery:IRequest<GetCheckAppUserQueryResult>
    {
        public string UserName { get; set; }
        public string PassWord { get; set; }
    }
}
