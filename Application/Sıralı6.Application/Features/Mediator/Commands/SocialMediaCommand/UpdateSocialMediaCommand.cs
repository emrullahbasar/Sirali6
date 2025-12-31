using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sıralı6.Application.Features.Mediator.Commands.SocialMediaCommand
{
    public class UpdateSocialMediaCommand :IRequest
    {
        public int SocialMediasID { get; set; }
        public string SocialMediaName { get; set; }
        public string SocialMediaUrl { get; set; }
        public string SocialMediaIconUrl { get; set; }

    }
}
