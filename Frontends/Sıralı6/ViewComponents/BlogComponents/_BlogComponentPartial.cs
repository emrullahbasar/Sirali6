using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Sıralı6.Dto.AboutDtos;
using Sıralı6.Dto.BlogDtos;
using System.Net.Http;

namespace Sıralı6.ViewComponents.BlogComponents
{
    public class _BlogComponentPartial:ViewComponent
    {
       private readonly IHttpClientFactory _httpClientFactory;

        public _BlogComponentPartial(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<IViewComponentResult> InvokeAsync(int id)
        {
            ViewBag.blogid = id;
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync($"https://localhost:7267/api/Blogs"+id);
            if (responseMessage.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                var values = JsonConvert.DeserializeObject<ResultBlogDto>(jsonData);
                return View(values);
            }
            return View();
        }
    }
}
