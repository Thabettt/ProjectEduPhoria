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
    public class PersonalizationProfilesController : ControllerBase
    {
        private readonly EduPhoriaContext _context;

        public PersonalizationProfilesController(EduPhoriaContext context)
        {
            _context = context;
        }

        // GET: api/PersonalizationProfiles
        [HttpGet]
        public async Task<ActionResult<IEnumerable<PersonalizationProfile>>> GetPersonalizationProfile()
        {
            return await _context.PersonalizationProfile.ToListAsync();
        }

        // GET: api/PersonalizationProfiles/5
        [HttpGet("{id}")]
        public async Task<ActionResult<PersonalizationProfile>> GetPersonalizationProfile(int id)
        {
            var personalizationProfile = await _context.PersonalizationProfile.FindAsync(id);

            if (personalizationProfile == null)
            {
                return NotFound();
            }

            return personalizationProfile;
        }

        // PUT: api/PersonalizationProfiles/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutPersonalizationProfile(int id, PersonalizationProfile personalizationProfile)
        {
            if (id != personalizationProfile.ProfileId)
            {
                return BadRequest();
            }

            _context.Entry(personalizationProfile).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!PersonalizationProfileExists(id))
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

        // POST: api/PersonalizationProfiles
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<PersonalizationProfile>> PostPersonalizationProfile(PersonalizationProfile personalizationProfile)
        {
            _context.PersonalizationProfile.Add(personalizationProfile);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetPersonalizationProfile", new { id = personalizationProfile.ProfileId }, personalizationProfile);
        }

        // DELETE: api/PersonalizationProfiles/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePersonalizationProfile(int id)
        {
            var personalizationProfile = await _context.PersonalizationProfile.FindAsync(id);
            if (personalizationProfile == null)
            {
                return NotFound();
            }

            _context.PersonalizationProfile.Remove(personalizationProfile);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool PersonalizationProfileExists(int id)
        {
            return _context.PersonalizationProfile.Any(e => e.ProfileId == id);
        }
    }
}
