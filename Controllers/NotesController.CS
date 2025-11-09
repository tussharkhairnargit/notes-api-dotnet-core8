using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using noteapp.models;
using noteapp.models.Data;
using noteapp.models.Entities;

namespace noteapp.Controllers
{
    [Route("api/[controller]")]  //notes
    [ApiController]
    public class NotesController : ControllerBase
    {
        private ApplicationDbContext applicationDbContext;

        public NotesController(ApplicationDbContext dbContext)
        {
            this.applicationDbContext = dbContext;
        }

        [HttpGet]
        public IActionResult GetAllNotes()
        {
            // var allNotes = applicationDbContext.Notes.ToList();
            // return Ok(allNotes);

            return Ok(applicationDbContext.Notes.ToList());
        }

        [HttpPost]
        public IActionResult AddNote(AddNoteDTO addNoteDTO)
        {
            var noteEntity = new Note()
            {
                Content = addNoteDTO.Content,
                Title = addNoteDTO.Title
            };

            applicationDbContext.Add(noteEntity);
            applicationDbContext.SaveChanges();
            return Ok(noteEntity.Id);
        }


        [HttpGet]
        [Route("{id:guid}")]
        public IActionResult GetNoteByID(Guid id)
        {
            var note = applicationDbContext.Notes.Find(id);

            if (note is null)
            {
                return NotFound("Not found record for the id " + id);
            }

            return Ok(note);
        }


        [HttpPut]
        [Route("{id:guid}")]
        public IActionResult updateNote(Guid id, UpdateNoteDTO updateNoteDTO)
        {
            var note = applicationDbContext.Notes.Find(id);
            if (note is null)
            {
                return NotFound();
            }

            note.Title = updateNoteDTO.Title;
            note.Content = updateNoteDTO.Content;

            applicationDbContext.Update(note);
            applicationDbContext.SaveChanges();
            return Ok(note);
        }

        [HttpDelete]
        [Route("{id:guid}")]
        public IActionResult DeleteNote(Guid id)
        {
            var note = applicationDbContext.Notes.Find(id);
            if (note is null)
            {
                return NotFound();
            }
            applicationDbContext.Remove(note);
            applicationDbContext.SaveChanges();
            return Ok();
        }

    }
    
}
