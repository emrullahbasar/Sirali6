using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Sıralı6.Dto.BlogDtos;

namespace Sıralı6.WebUI.ViewComponents.BlogComponents
{
    public class _GetBlogDetailComponentPartial: ViewComponent
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public _GetBlogDetailComponentPartial(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }
        public async Task<IViewComponentResult> InvokeAsync(int id)
        {
            var cliten = _httpClientFactory.CreateClient();
            var responseMessage = await cliten.GetAsync($"https://localhost:7267/api/Blogs/GetBlogDetail?id=" + id
);
            if (responseMessage.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                var values = JsonConvert.DeserializeObject<List<GetBlogById>>(jsonData);
                return View(values);
            }

            return View();
        }
    }

}
