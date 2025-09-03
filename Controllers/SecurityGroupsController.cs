using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AugAI.Data;
using AugAI.Models;

namespace AugAI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SecurityGroupsController : ControllerBase
    {
        private readonly AugAIDbContext _context;

        public SecurityGroupsController(AugAIDbContext context)
        {
            _context = context;
        }

        // GET: api/SecurityGroups
        [HttpGet]
        public async Task<ActionResult<IEnumerable<SecurityGroup>>> GetSecurityGroups()
        {
            return await _context.SecurityGroups.ToListAsync();
        }

        // GET: api/SecurityGroups/5
        [HttpGet("{id}")]
        public async Task<ActionResult<SecurityGroup>> GetSecurityGroup(int id)
        {
            var securityGroup = await _context.SecurityGroups.FindAsync(id);

            if (securityGroup == null)
            {
                return NotFound();
            }

            return securityGroup;
        }

        // PUT: api/SecurityGroups/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutSecurityGroup(int id, SecurityGroup securityGroup)
        {
            if (id != securityGroup.sqId)
            {
                return BadRequest();
            }

            _context.Entry(securityGroup).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!SecurityGroupExists(id))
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

        // POST: api/SecurityGroups
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<SecurityGroup>> PostSecurityGroup(SecurityGroup securityGroup)
        {
            _context.SecurityGroups.Add(securityGroup);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetSecurityGroup", new { id = securityGroup.sqId }, securityGroup);
        }

        // DELETE: api/SecurityGroups/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteSecurityGroup(int id)
        {
            var securityGroup = await _context.SecurityGroups.FindAsync(id);
            if (securityGroup == null)
            {
                return NotFound();
            }

            _context.SecurityGroups.Remove(securityGroup);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool SecurityGroupExists(int id)
        {
            return _context.SecurityGroups.Any(e => e.sqId == id);
        }
    }
}
