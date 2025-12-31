using FluentValidation;
using Sıralı6.Application.Features.Mediator.Commands.BlogCommand;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sıralı6.Application.Validators.BlogValidators
{
    public class CreateBlogValidator:AbstractValidator<CreateBlogCommand>
    {
        public CreateBlogValidator()
        {
            RuleFor(x => x.Title).NotEmpty().WithMessage("Lütfen Blogun Başlığını Boş Geçmeyin");
            RuleFor(x => x.CoverImageUrl).NotEmpty().WithMessage("En Az 1 Fotoğraf Yükleyiniz Giriniz");
            RuleFor(x => x.Description).NotEmpty().WithMessage("Blogun Metin Kısmını Boş Bırakmayınız");
        }
    }
}
