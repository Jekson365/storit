using Desktop.boredom.api.Models;
using Desktop.boredom.api.ViewModels;

namespace Desktop.boredom.api.Interfaces
{
    public interface IIMageRepository
    {
        public Task<Folder> UploadImages(UploadImageViewModel model);
        public Task<Image> GetCurrentImage(int Id);
    }
}