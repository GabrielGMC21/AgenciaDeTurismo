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
    public class ReservasController : Controller
    {
        private readonly AgenciaDeTurismoContext _context;

        public ReservasController(AgenciaDeTurismoContext context)
        {
            _context = context;
        }

        // GET: Reservas
        public async Task<IActionResult> Index()
        {
            var usuarioId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            var agenciaDeTurismoContext = _context.Reservas
                .Where(r => r.ClienteId == usuarioId)
                .Include(r => r.PacoteTuristico);
            return View(await agenciaDeTurismoContext.ToListAsync());
        }

        // GET: Reservas/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var reserva = await _context.Reservas
                .Include(r => r.PacoteTuristico)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (reserva == null)
            {
                return NotFound();
            }

            return View(reserva);
        }

        // GET: Reservas/Create
        public async Task<IActionResult> Create()
        {
            var usuarioId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            
            var pacotesFuturos = await _context.PacotesTuristicos
                .Where(p => p.DataInicio > DateTime.Now)
                .ToListAsync();

            var pacotesJaReservados = await _context.Reservas
                .Where(r => r.ClienteId == usuarioId)
                .Select(r => r.PacoteTuristicoId)
                .ToListAsync();

            var pacotesDisponiveis = pacotesFuturos
                .Where(p => !pacotesJaReservados.Contains(p.Id))
                .ToList();

            ViewBag.PacoteTuristicoId = new SelectList(pacotesDisponiveis, "Id", "Titulo");
            return View();
        }

        // POST: Reservas/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,NomeReserva,PacoteTuristicoId,DataReserva")] Reserva reserva)
        {
            var usuarioId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            
            if (ModelState.IsValid)
            {
                var pacote = await _context.PacotesTuristicos.FindAsync(reserva.PacoteTuristicoId);
                if (pacote != null)
                {
                    var usuarioTemReserva = await _context.Reservas
                        .AnyAsync(r => r.ClienteId == usuarioId && r.PacoteTuristicoId == reserva.PacoteTuristicoId);
                    
                    if (usuarioTemReserva)
                    {
                        TempData["ErrorMessage"] = "Você já possui uma reserva para este pacote!";
                        return RedirectToAction(nameof(Create));
                    }

                    var totalReservas = await _context.Reservas
                        .Where(r => r.PacoteTuristicoId == reserva.PacoteTuristicoId)
                        .CountAsync();

                    if (totalReservas + 1 > pacote.CapacidadeMaxima)
                    {
                        reserva.CapacityReached += (msg) => Console.WriteLine($"[ALERTA] {msg} - Pacote: {pacote.Titulo}");
                        reserva.VerificarCapacidade(totalReservas + 1, pacote.CapacidadeMaxima);

                        TempData["ErrorMessage"] = $"Capacidade máxima ultrapassada ({pacote.CapacidadeMaxima} participantes).";
                        return RedirectToAction(nameof(Create));
                    }
                }

                reserva.ClienteId = usuarioId;
                
                _context.Add(reserva);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            
            return RedirectToAction(nameof(Create));
        }

        // GET: Reservas/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var reserva = await _context.Reservas.FindAsync(id);
            if (reserva == null)
            {
                return NotFound();
            }
            ViewBag.PacoteTuristicoId = new SelectList(_context.PacotesTuristicos, "Id", "Titulo", reserva.PacoteTuristicoId);
            return View(reserva);
        }

        // POST: Reservas/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,NomeReserva,PacoteTuristicoId,DataReserva")] Reserva reserva)
        {
            if (id != reserva.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(reserva);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ReservaExists(reserva.Id))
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
            ViewBag.PacoteTuristicoId = new SelectList(_context.PacotesTuristicos, "Id", "Titulo", reserva.PacoteTuristicoId);
            return View(reserva);
        }

        // GET: Reservas/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var reserva = await _context.Reservas
                .Include(r => r.PacoteTuristico)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (reserva == null)
            {
                return NotFound();
            }

            return View(reserva);
        }

        // POST: Reservas/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var reserva = await _context.Reservas.FindAsync(id);
            if (reserva != null)
            {
                _context.Reservas.Remove(reserva);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ReservaExists(int id)
        {
            return _context.Reservas.Any(e => e.Id == id);
        }
    }
}
