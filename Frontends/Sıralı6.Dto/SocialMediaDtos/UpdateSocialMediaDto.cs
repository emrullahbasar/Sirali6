using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sıralı6.Dto.SocialMediaDtos
{
    public class UpdateSocialMediaDto
    {
        public int SocialMediasID { get; set; }
        public string SocialMediaName { get; set; }
        public string SocialMediaUrl { get; set; }
        public string SocialMediaIconUrl { get; set; }
    }
}
