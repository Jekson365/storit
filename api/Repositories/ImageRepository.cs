using Desktop.boredom.api.db;
using Desktop.boredom.api.Enums;
using Desktop.boredom.api.Helper;
using Desktop.boredom.api.Interfaces;
using Desktop.boredom.api.Models;
using Desktop.boredom.api.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace Desktop.boredom.api.Repositories
{
    public class ImageRepository : IIMageRepository
    {
        private readonly DataContext _db;
        private readonly ImageHelper _imageHelper;
        public ImageRepository(DataContext db, ImageHelper imageHelper)
        {
            _db = db;
            _imageHelper = imageHelper;
        }

        public async Task<Image> GetCurrentImage(int Id)
        {
            return await _db.Images.FirstOrDefaultAsync(x => x.Id == Id);
        }

        public async Task<Folder> UploadImages(UploadImageViewModel model)
        {
            Folder? folder = await _db.Folders.Include(f => f.User).FirstOrDefaultAsync(f => f.Guid == model.FolderId);
            if (folder == null) return new Folder();

            var uploadsDir = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", folder.Id.ToString());
            if (!Directory.Exists(uploadsDir))
                Directory.CreateDirectory(uploadsDir);

            var lowUploadDir = Path.Combine(uploadsDir, "low");
            if (!Directory.Exists(lowUploadDir))
                Directory.CreateDirectory(lowUploadDir);

            foreach (var file in model.Files)
            {
                var fileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
                var filePath = Path.Combine(uploadsDir, fileName);
                var lowFilePath = Path.Combine(lowUploadDir, fileName);


                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                long ImageSize = new FileInfo(filePath).Length / (1024 * 1024);
                
                ImagePropsView props = GetImageProps(filePath);

                // if (HasSpace(folder.User) == false)
                // {
                //     return new Folder();
                // }

                _imageHelper.ReduceImageQuality(fileName, filePath, folder.Id);

                var image = new Image
                {
                    FolderId = folder.Id,
                    Path = fileName,
                    Size = props.Size,
                    Resolution = props.Resolution,
                    CreatedAt = DateTime.Now
                };

                _db.Images.Add(image);
            }

            await _db.SaveChangesAsync();

            return new Folder
            {
                Name = folder.Name
            };
        }

        private ImagePropsView GetImageProps(string path)
        {
            using (var img = System.Drawing.Image.FromFile(path))
            {
                return new ImagePropsView
                {
                    Size = new FileInfo(path).Length,
                    Resolution = $"{img.Width}x{img.Height}"
                };
            }
        }
        private bool HasSpace(User user)
        {
            List<int> UserFolderIds = user.Folders.Select(f => f.Id).ToList();
            double UserSpace = FolderHelper.CalculateFolderSize(UserFolderIds);

            return FolderHelper.CheckUserLimit(UserSpace, user.PacketId);
        }
    } 

    public class ImagePropsView
    {
        public double Size {get;set;}
        public string Resolution {get;set;}
    }
}