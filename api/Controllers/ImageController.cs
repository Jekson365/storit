using System.Threading.Tasks;
using Desktop.boredom.api.Interfaces;
using Desktop.boredom.api.Models;
using Desktop.boredom.api.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ActionConstraints;

namespace Desktop.boredom.api.Controllers
{
    [ApiController]
    [Route("/api/image")]
    public class ImageController : ControllerBase
    {
        private readonly IIMageRepository _iMageRepository;
        public ImageController(IIMageRepository imageRepository)
        {
            _iMageRepository = imageRepository;
        }
        [HttpPost]
        public async Task<IActionResult> UploadImage([FromForm] UploadImageViewModel model)
        {
            var result = await _iMageRepository.UploadImages(model);

            return Ok(result);
        }
        [HttpPost("current_image")]
        public async Task<IActionResult> GetCurrentImage([FromBody] int Id)
        {
            Image image = await _iMageRepository.GetCurrentImage(Id);

            return Ok(image);
        }
    }
}