using MediatR;
using Sıralı6.Application.Features.Mediator.Results.SocialMediaResult;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sıralı6.Application.Features.Mediator.Queries.SocialMediaQuery
{
    public class GetSocialMediaQuery : IRequest <List<GetSocialMediaQueryResult>>
    {

    }
}
