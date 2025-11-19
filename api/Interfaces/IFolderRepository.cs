using Desktop.boredom.api.Models;
using Desktop.boredom.api.ViewModels;

namespace Desktop.boredom.api.Interfaces
{
    public interface IFolderRepository
    {
        public Task<IEnumerable<Folder>> GetAllAsync(int UserId);
        public Task<Folder?> GetByIdAsync(int id);
        public Task<Folder> AddAsync(Folder folder);
        public Task<Folder?> UpdateAsync(Folder folder);
        public Task<bool> DeleteAsync(Guid id);
        public Task<FolderViewModel> GetCurrentFolder(CurrentFolderViewModel model);
    }
}