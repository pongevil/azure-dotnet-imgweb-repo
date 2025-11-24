using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;

namespace Web.Pages
{
    public class IndexModel : PageModel
    {
        private HttpClient _httpClient;
        private Options _options;

        public IndexModel(HttpClient httpClient, Options options)
        {
            _httpClient = httpClient;
            _options = options;
        }

        [BindProperty]
        public List<string> ImageList { get; private set; }

        [BindProperty]
        public IFormFile Upload { get; set; }

        public async Task OnGetAsync()
        {
            var imagesUrl = _options.ApiUrl;

            string imagesJson = await _httpClient.GetStringAsync(imagesUrl);

            IEnumerable<string> imagesList = JsonConvert.DeserializeObject<IEnumerable<string>>(imagesJson);

            this.ImageList = imagesList.ToList<string>();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            const long MaxFileSize = 10 * 1024 * 1024; // 10 MB

            if (Upload != null && Upload.Length > 0)
            {
                if (Upload.Length > MaxFileSize)
                {
                    ModelState.AddModelError("Upload", "File size must be less than 10 MB.");
                    // populate ImageList so the page can render existing images
                    await OnGetAsync();
                    return Page();
                }

                var imagesUrl = _options.ApiUrl;

                using (var multipart = new MultipartFormDataContent())
                using (var fileContent = new StreamContent(Upload.OpenReadStream()))
                {
                    fileContent.Headers.ContentType = new MediaTypeHeaderValue(Upload.ContentType);
                    // "file" is the form field name; Upload.FileName is the original file name
                    multipart.Add(fileContent, "file", Upload.FileName);

                    var response = await _httpClient.PostAsync(imagesUrl, multipart);
                    // optionally handle response here
                    if(!response.IsSuccessStatusCode)
                    {
                        // Handle error response as needed     
                        ModelState.AddModelError(string.Empty, "File upload failed.");
                        await OnGetAsync();
                        return Page();
                    }
                }
            }

            return RedirectToPage("/Index");
        }
    }
}