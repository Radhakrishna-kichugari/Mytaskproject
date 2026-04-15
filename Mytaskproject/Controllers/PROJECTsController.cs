using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Mytaskproject.Data;
using Mytaskproject.MYDATA;

namespace Mytaskproject.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PROJECTsController : ControllerBase
    {
        private readonly MYDBC _context;

        public PROJECTsController(MYDBC context)
        {
            _context = context;
        }

        // GET: api/PROJECTs
        [HttpGet]
        public async Task<ActionResult<IEnumerable<PROJECT>>> GetPROJECTS()
        {
            return await _context.PROJECTS.ToListAsync();
        }

        // GET: api/PROJECTs/5
        [HttpGet("{id}")]
        public async Task<ActionResult<PROJECT>> GetPROJECT(int id)
        {
            var pROJECT = await _context.PROJECTS.FindAsync(id);

            if (pROJECT == null)
            {
                return NotFound();
            }

            return pROJECT;
        }

        // PUT: api/PROJECTs/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutPROJECT(int id, PROJECT pROJECT)
        {
            if (id != pROJECT.ProjectId)
            {
                return BadRequest();
            }

            _context.Entry(pROJECT).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!PROJECTExists(id))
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

        // POST: api/PROJECTs
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<PROJECT>> PostPROJECT(PROJECT pROJECT)
        {
            _context.PROJECTS.Add(pROJECT);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetPROJECT", new { id = pROJECT.ProjectId }, pROJECT);
        }

        // DELETE: api/PROJECTs/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePROJECT(int id)
        {
            var pROJECT = await _context.PROJECTS.FindAsync(id);
            if (pROJECT == null)
            {
                return NotFound();
            }

            _context.PROJECTS.Remove(pROJECT);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool PROJECTExists(int id)
        {
            return _context.PROJECTS.Any(e => e.ProjectId == id);
        }
    }
}
