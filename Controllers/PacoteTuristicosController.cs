using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using AgenciaDeTurismo.Data;
using AgenciaDeTurismo.Models;
using Microsoft.AspNetCore.Authorization;

namespace AgenciaDeTurismo.Controllers
{
    [Authorize]
    public class PacoteTuristicosController : Controller
    {
        private readonly AgenciaDeTurismoContext _context;

        public PacoteTuristicosController(AgenciaDeTurismoContext context)
        {
            _context = context;
        }

        // GET: PacoteTuristicos
        public async Task<IActionResult> Index()
        {
            return View(await _context.PacotesTuristicos.Where(p => !p.IsDeleted).ToListAsync());
        }

        // GET: PacoteTuristicos/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var pacoteTuristico = await _context.PacotesTuristicos
                .Include(p => p.Destinos)
                .FirstOrDefaultAsync(m => m.Id == id && !m.IsDeleted);
            if (pacoteTuristico == null)
            {
                return NotFound();
            }

            return View(pacoteTuristico);
        }

        // GET: PacoteTuristicos/Create
        public IActionResult Create()
        {
            ViewBag.Destinos = new MultiSelectList(_context.Destinos, "Id", "Nome");
            return View();
        }

        // POST: PacoteTuristicos/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Titulo,DataInicio,CapacidadeMaxima,Preco")] PacoteTuristico pacoteTuristico, int[] DestinosIds)
        {
            if (ModelState.IsValid)
            {
                _context.Add(pacoteTuristico);
                await _context.SaveChangesAsync();

                if (DestinosIds != null && DestinosIds.Length > 0)
                {
                    var destinos = await _context.Destinos
                        .Where(d => DestinosIds.Contains(d.Id))
                        .ToListAsync();
                    pacoteTuristico.Destinos = destinos;
                    _context.Update(pacoteTuristico);
                    await _context.SaveChangesAsync();
                }

                return RedirectToAction(nameof(Index));
            }
            ViewBag.Destinos = new MultiSelectList(_context.Destinos, "Id", "Nome");
            return View(pacoteTuristico);
        }

        // GET: PacoteTuristicos/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var pacoteTuristico = await _context.PacotesTuristicos
                .Include(p => p.Destinos)
                .FirstOrDefaultAsync(m => m.Id == id && !m.IsDeleted) ;
            if (pacoteTuristico == null)
            {
                return NotFound();
            }

            var destinosSelecionados = pacoteTuristico.Destinos.Select(d => d.Id).ToArray();
            ViewBag.Destinos = new MultiSelectList(_context.Destinos, "Id", "Nome", destinosSelecionados);
            return View(pacoteTuristico);
        }

        // POST: PacoteTuristicos/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Titulo,DataInicio,CapacidadeMaxima,Preco")] PacoteTuristico pacoteTuristico, int[] DestinosIds)
        {
            if (id != pacoteTuristico.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var pacoteExistente = await _context.PacotesTuristicos
                        .Include(p => p.Destinos)
                        .FirstOrDefaultAsync(p => p.Id == id && !p.IsDeleted);

                    if (pacoteExistente == null)
                    {
                        return NotFound();
                    }

                    pacoteExistente.Titulo = pacoteTuristico.Titulo;
                    pacoteExistente.DataInicio = pacoteTuristico.DataInicio;
                    pacoteExistente.CapacidadeMaxima = pacoteTuristico.CapacidadeMaxima;
                    pacoteExistente.Preco = pacoteTuristico.Preco;

                    pacoteExistente.Destinos.Clear();
                    if (DestinosIds != null && DestinosIds.Length > 0)
                    {
                        var destinos = await _context.Destinos
                            .Where(d => DestinosIds.Contains(d.Id))
                            .ToListAsync();
                        pacoteExistente.Destinos = destinos;
                    }

                    _context.Update(pacoteExistente);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!PacoteTuristicoExists(pacoteTuristico.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }

            var destinosSelecionados = await _context.PacotesTuristicos
                .Where(p => p.Id == id)
                .SelectMany(p => p.Destinos)
                .Select(d => d.Id)
                .ToArrayAsync();
            ViewBag.Destinos = new MultiSelectList(_context.Destinos, "Id", "Nome", destinosSelecionados);
            return View(pacoteTuristico);
        }

        // GET: PacoteTuristicos/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var pacoteTuristico = await _context.PacotesTuristicos
                .FirstOrDefaultAsync(m => m.Id == id);
            if (pacoteTuristico == null)
            {
                return NotFound();
            }

            return View(pacoteTuristico);
        }

        // POST: PacoteTuristicos/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var pacoteTuristico = await _context.PacotesTuristicos.FindAsync(id);
            if (pacoteTuristico != null)
            {
                pacoteTuristico.IsDeleted = true;
                _context.Update(pacoteTuristico);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool PacoteTuristicoExists(int id)
        {
            return _context.PacotesTuristicos.Any(e => e.Id == id);
        }
    }
}
