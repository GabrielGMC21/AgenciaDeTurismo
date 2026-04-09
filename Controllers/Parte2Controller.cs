using System.Linq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using AgenciaDeTurismo.Data;
using AgenciaDeTurismo.Models;
using Microsoft.AspNetCore.Authorization;

namespace AgenciaDeTurismo.Controllers
{
    public class Parte2Controller : Controller
    {
        private readonly IWebHostEnvironment _environment;
        private readonly AgenciaDeTurismoContext _context;

        public Parte2Controller(IWebHostEnvironment environment, AgenciaDeTurismoContext context)
        {
            _environment = environment;
            _context = context;
        }

        [HttpGet]
        public IActionResult ViewNotes(string? selectedFile = null)
        {
            var filesPath = Path.Combine(_environment.WebRootPath, "files");
            
            if (!Directory.Exists(filesPath))
            {
                Directory.CreateDirectory(filesPath);
            }

            var arquivos = Directory.GetFiles(filesPath, "*.txt")
                .Select(f => Path.GetFileName(f))
                .OrderByDescending(f => f)
                .ToList();

            string? conteudo = null;

            if (!string.IsNullOrEmpty(selectedFile))
            {
                var filePath = Path.Combine(filesPath, Path.GetFileName(selectedFile));
                
                if (System.IO.File.Exists(filePath))
                {
                    conteudo = System.IO.File.ReadAllText(filePath);
                }
            }

            ViewBag.Arquivos = arquivos;
            ViewBag.ArquivoSelecionado = selectedFile;
            ViewBag.Conteudo = conteudo;

            return View();
        }

        [HttpPost]
        public IActionResult ViewNotes(string titulo, string conteudo)
        {
            if (string.IsNullOrWhiteSpace(titulo) || string.IsNullOrWhiteSpace(conteudo))
            {
                return RedirectToAction("ViewNotes");
            }

            var filesPath = Path.Combine(_environment.WebRootPath, "files");
            
            if (!Directory.Exists(filesPath))
            {
                Directory.CreateDirectory(filesPath);
            }

            string nomeArquivo = $"{DateTime.Now:yyyyMMdd_HHmmss}_{titulo}.txt";
            string filePath = Path.Combine(filesPath, nomeArquivo);

            System.IO.File.WriteAllText(filePath, conteudo);

            return RedirectToAction("ViewNotes", new { selectedFile = nomeArquivo });
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> CreateReserva()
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

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateReserva([Bind("NomeReserva,PacoteTuristicoId,DataReserva")] Reserva reserva)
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
                        return RedirectToAction(nameof(CreateReserva));
                    }

                    var totalReservas = await _context.Reservas
                        .Where(r => r.PacoteTuristicoId == reserva.PacoteTuristicoId)
                        .CountAsync();

                    if (totalReservas + 1 > pacote.CapacidadeMaxima)
                    {
                        reserva.CapacityReached += (msg) => Console.WriteLine($"[ALERTA] {msg} - Pacote: {pacote.Titulo}");
                        reserva.VerificarCapacidade(totalReservas + 1, pacote.CapacidadeMaxima);

                        TempData["ErrorMessage"] = $"Capacidade máxima atingida ({pacote.CapacidadeMaxima} participantes). Nenhuma vaga disponível!";
                        return RedirectToAction(nameof(CreateReserva));
                    }
                }

                reserva.ClienteId = usuarioId;
                
                _context.Add(reserva);
                await _context.SaveChangesAsync();

                reserva.PacoteTuristico = await _context.PacotesTuristicos.FindAsync(reserva.PacoteTuristicoId);

                ViewBag.CreatedReserva = reserva;
                ViewBag.PacoteTuristicoId = new SelectList(new List<PacoteTuristico>(), "Id", "Titulo");
                return View(reserva);
            }
            
            return RedirectToAction(nameof(CreateReserva));
        }

        [HttpGet]
        [Authorize]

        public IActionResult CreatePacoteTuristico()
        {
            ViewBag.Destinos = new SelectList(_context.Destinos, "Id", "Nome");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public async Task<IActionResult> CreatePacoteTuristico([Bind("Titulo,DataInicio,CapacidadeMaxima,Preco")] PacoteTuristico pacote, 
            int[]? DestinosIds)
        {
            if (ModelState.IsValid)
            {
                if (DestinosIds != null && DestinosIds.Length > 0)
                {
                    var destinos = await _context.Destinos
                        .Where(d => DestinosIds.Contains(d.Id))
                        .ToListAsync();
                    pacote.Destinos = destinos;
                }

                _context.Add(pacote);
                await _context.SaveChangesAsync();

                pacote = await _context.PacotesTuristicos
                    .Include(p => p.Destinos)
                    .FirstOrDefaultAsync(p => p.Id == pacote.Id);

                ViewBag.CreatedPacote = pacote;
                ViewBag.Destinos = new SelectList(_context.Destinos, "Id", "Nome");
                return View(pacote);
            }
            
            ViewBag.Destinos = new SelectList(_context.Destinos, "Id", "Nome");
            return View(pacote);
        }

        [HttpGet]
        [Authorize]
        public async Task<IActionResult> PacoteTuristicoDetails(int? id)
        {
            if (id == null)
            {
                ViewBag.ErroSemId = true;
                return View();
            }

            var pacote = await _context.PacotesTuristicos
                .Include(p => p.Destinos)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (pacote == null)
            {
                return NotFound();
            }

            return View(pacote);
        }
    }
}
