using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;


namespace Desktop.boredom.api.ViewModels
{
    public class UploadImageViewModel
    {
        [FromForm(Name = "folder_id")] 
        public Guid FolderId { get; set; }

        [FromForm(Name = "files")]
        public List<IFormFile> Files { get; set; } = new List<IFormFile>();
        [FromForm(Name = "resolution")]
        public string Resolution {get;set;} = String.Empty;
        [FromForm(Name = "size")]
        public double Size {get;set;}

         
    }
}