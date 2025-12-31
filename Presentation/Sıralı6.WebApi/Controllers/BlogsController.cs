using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Sıralı6.Application.Features.Mediator.Commands.BlogCommand;
using Sıralı6.Application.Features.Mediator.Queries.BlogQuery;
using Sıralı6.Application.Validators.BlogValidators;


[Route("api/[controller]")]
[ApiController]
public class BlogsController : ControllerBase
{
    private readonly IMediator _mediator;

    public BlogsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> GetBlog()
    {
        var values = await _mediator.Send(new GetBlogQuery());
        return Ok(values);
    }
    [HttpGet("{id}")]
    public async Task<IActionResult> GetBlogById(int id)
    {
        var values = await _mediator.Send(new GetBlogByIdQuery(id));
        return Ok(values);
    }
    [HttpPost]
    public async Task<IActionResult> CreateBlog(CreateBlogCommand command)
    {
        CreateBlogValidator validation = new CreateBlogValidator();
        var validationRules=validation.Validate(command);
        if(!validationRules.IsValid)
        {
            return BadRequest(validationRules.Errors);
        }
        await _mediator.Send(command);
        return Ok("Blog Başarıyla Eklendi");
    }
    [HttpDelete]
    public async Task<IActionResult> RemoveBlog(int id)
    {
        await _mediator.Send(new RemoveBlogCommand(id));
        return Ok("Blog Başarıyla Silindi");
    }
    [HttpPut]
    public async Task<IActionResult> UpdateBlog(UpdateBlogCommand command)
    {
        await _mediator.Send(command);
        return Ok("Blog Başarıyla Güncellendi");
    }

    [HttpGet("GetBlogDetail")]
    public async Task<IActionResult> GetBlogDetail(int id)
    {
        var values = await _mediator.Send(new GetBlogDetailQuery(id));
        return Ok(values);

    }
    [HttpGet("GetLast3BlogsList")]
    public async Task<IActionResult> GetLast3Blogs()
    {
        var values = await _mediator.Send(new GetLast3BlogsByIdQuery());
        return Ok(values);
    }

}
