using Desktop.boredom.api.db;
using Desktop.boredom.api.Helper;
using Desktop.boredom.api.Interfaces;
using Desktop.boredom.api.Models;
using Desktop.boredom.api.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace Desktop.boredom.api.Repositories
{
    public class FolderRepository : IFolderRepository
    {
        private readonly DataContext _context;
        public FolderRepository(DataContext context)
        {
            _context = context;
        }


        public async Task<IEnumerable<Folder>> GetAllAsync(int UserId)
        {
            return await _context.Folders.Where(f => f.UserId == UserId).ToListAsync();
        }

        public async Task<Folder?> GetByIdAsync(int id)
        {
            return await _context.Folders.FindAsync(id);
        }

        public async Task<Folder> AddAsync(Folder folder)
        { 
            _context.Folders.Add(folder);
            await _context.SaveChangesAsync();

            
            var dir = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", folder.Id.ToString());
            if (!Directory.Exists(dir))
            {
                Directory.CreateDirectory(dir);
            }

            return folder;
        }

        public async Task<Folder?> UpdateAsync(Folder folder)
        {
            var existing = await _context.Folders.FindAsync(folder.Id);
            if (existing == null) return null;

            existing.Name = folder.Name;
            existing.CreateDate = folder.CreateDate;

            await _context.SaveChangesAsync();
            return existing;
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var folder = await _context.Folders.FirstOrDefaultAsync(f => f.Guid == id);
            if (folder == null) return false;

            var res = _context.Folders.Remove(folder);
            List<Image> images = _context.Images.Where(f => f.FolderId == folder.Id).ToList();
            if (await _context.SaveChangesAsync() > 0)
            {
                // C:\Users\Jeko\Desktop\boredom\api\wwwroot\uploads\23
                foreach (var image in images)
                {
                    string path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", folder.Id.ToString(), image.Path);
                    
                    if (File.Exists(path))
                    {
                        File.Delete(path);
                    }
                }
                return true;
            }
            return false;
        }

        public async Task<FolderViewModel> GetCurrentFolder(CurrentFolderViewModel model)
        {
            int pageSize = 21;
            var userId = model.UserId;
            var guid = model.Guid;

            FolderViewModel folder = await _context.Folders
                .Select(f => new FolderViewModel
                {
                    Id = f.Id,
                    Name = f.Name,
                    Guid = f.Guid,
                    UserId = f.UserId,
                    Count = f.Images.Count(),
                    Images = f.Images.Select(i => new Image
                    {
                        Id = i.Id,
                    }).ToList()
                     
                })
                .FirstOrDefaultAsync(f => f.UserId == userId && f.Guid == guid)
                ?? throw new Exception("Folder not found");

            folder.Images = await _context.Images.Where(i => i.FolderId == folder.Id).Skip((model.Page - 1) * pageSize).Take(pageSize).ToListAsync();

            folder.FolderSize = FolderHelper.CalculateFolderSize(new List<int> {folder.Id});

            return folder;
        }
    }   
}