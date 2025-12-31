using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Sıralı6.Dto.AboutDtos;
using Sıralı6.Dto.SocialMediaDtos;

namespace Sıralı6.ViewComponents.SocialMediaComponents
{
    public class _SocialMediaComponentPartial : ViewComponent
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public _SocialMediaComponentPartial(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<IViewComponentResult>InvokeAsync()
        {
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync("https://localhost:7267/api/SocialMedias");
            if (responseMessage.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                var values = JsonConvert.DeserializeObject<List<SocialMediaDto>>(jsonData);
                return View(values);
            }
            return View();
        }
    }
}
