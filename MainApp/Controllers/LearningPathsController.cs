using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MainApp.Models;

namespace MainApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LearningPathsController : ControllerBase
    {
        private readonly EduPhoriaContext _context;

        public LearningPathsController(EduPhoriaContext context)
        {
            _context = context;
        }

        // GET: api/LearningPaths
        [HttpGet]
        public async Task<ActionResult<IEnumerable<LearningPath>>> GetLearningPath()
        {
            return await _context.LearningPath.ToListAsync();
        }

        // GET: api/LearningPaths/5
        [HttpGet("{id}")]
        public async Task<ActionResult<LearningPath>> GetLearningPath(int id)
        {
            var learningPath = await _context.LearningPath.FindAsync(id);

            if (learningPath == null)
            {
                return NotFound();
            }

            return learningPath;
        }

        // PUT: api/LearningPaths/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutLearningPath(int id, LearningPath learningPath)
        {
            if (id != learningPath.PathId)
            {
                return BadRequest();
            }

            _context.Entry(learningPath).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!LearningPathExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // POST: api/LearningPaths
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<LearningPath>> PostLearningPath(LearningPath learningPath)
        {
            _context.LearningPath.Add(learningPath);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetLearningPath", new { id = learningPath.PathId }, learningPath);
        }

        // DELETE: api/LearningPaths/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteLearningPath(int id)
        {
            var learningPath = await _context.LearningPath.FindAsync(id);
            if (learningPath == null)
            {
                return NotFound();
            }

            _context.LearningPath.Remove(learningPath);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool LearningPathExists(int id)
        {
            return _context.LearningPath.Any(e => e.PathId == id);
        }
    }
}
