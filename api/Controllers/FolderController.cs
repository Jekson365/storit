using Desktop.boredom.api.Interfaces;
using Desktop.boredom.api.Models;
using Desktop.boredom.api.ViewModels;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace Desktop.boredom.api.Controllers
{
    [ApiController]
    [Route("/api/folder")]
    public class FolderController : ControllerBase
    {
        private readonly IFolderRepository _folderRepository;

        public FolderController(IFolderRepository folderRepository)
        {
            _folderRepository = folderRepository;
        }

        [HttpPost("byuser/{UserId}")]
        public async Task<ActionResult<Folder>> GetAll([FromRoute] int UserId)
        {
            var folders = await _folderRepository.GetAllAsync(UserId);
            return Ok(folders);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Folder>> GetById(int id)
        {
            var folder = await _folderRepository.GetByIdAsync(id);
            if (folder == null) return NotFound();
            return Ok(folder);
        }

        [HttpPost]
        public async Task<ActionResult<Folder>> Create([FromBody] Folder folder)
        {
            folder.CreateDate = DateTime.Now;
            var newFolder = await _folderRepository.AddAsync(folder);
            
            return CreatedAtAction(nameof(GetById), new { id = newFolder.Id }, newFolder);
        }
        [HttpPost("current_folder")]
        public async Task<IActionResult> GetCurrentFolder([FromBody] CurrentFolderViewModel model)
        {
            var result = await _folderRepository.GetCurrentFolder(model);
            
            return Ok(result);
        }
        [HttpPut("{id}")]
        public async Task<ActionResult<Folder>> Update(int id, Folder folder)
        {
            if (id != folder.Id) return BadRequest();

            var updated = await _folderRepository.UpdateAsync(folder);
            if (updated == null) return NotFound();

            return Ok(updated);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var deleted = await _folderRepository.DeleteAsync(id);
            if (!deleted) return NotFound();

            return NoContent();
        }
    }
}