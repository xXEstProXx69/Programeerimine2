using Microsoft.AspNetCore.Http;

namespace KooliProjekt.WebAPI.Controllers
{
    public class UploadFileRequest
    {
        public IFormFile File { get; set; }
    }
}