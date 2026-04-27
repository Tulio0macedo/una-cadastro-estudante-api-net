using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CadastroEstudanteApi.Data;
using CadastroEstudanteApi.models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CadastroEstudanteApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EstudantesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public EstudantesController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/estudantes
        [HttpGet]
        public async Task<IActionResult> GetEstudantes()
        {
            var estudantes = await _context.Estudantes.ToListAsync();
            return Ok(estudantes);
        }

        // GET: api/estudantes/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetEstudante(int id)
        {
            var estudante = await _context.Estudantes.FindAsync(id);

            if (estudante == null)
                return NotFound();

            return Ok(estudante);
        }

        // POST: api/estudantes
        [HttpPost]
        public async Task<ActionResult> PostEstudante([FromBody] Estudante estudante)
        {
            _context.Estudantes.Add(estudante);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetEstudante), new { id = estudante.Id }, estudante);
        }

        // PUT: api/estudantes/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutEstudante(int id, [FromBody] Estudante estudante)
        {
            if (id != estudante.Id)
                return BadRequest();

            _context.Entry(estudante).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}