using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sıralı6.Application.Features.Mediator.Commands.SocialMediaCommand
{
    public class CreateSocialMediaCommand :IRequest
    {
        public string SocialMediaName { get; set; }
        public string SocialMediaUrl { get; set; }
        public string SocialMediaIconUrl { get; set; }

    }
}
