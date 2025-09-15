using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using _1509_APIEF.Context;
using _1509_APIEF.Models;
using Microsoft.AspNetCore.Mvc;

namespace _1509_APIEF.Controllers
{
    [ApiController]
    [Route("[Controller]")]

    public class ContatosController : ControllerBase
    {
        private readonly AgendaContext _context;

        public ContatosController(AgendaContext context)
        {
            _context = context;
        }
        [HttpPost("CriarContato")]
        public IActionResult Create(Contato contato)
        {
            _context.Add(contato);
            _context.SaveChanges();
            return Ok(contato);
        }


        [HttpGet]
        public IActionResult GET()
        {
            var contatos = _context.contatos.ToList();
            return Ok(contatos);
        }
        
    }
}