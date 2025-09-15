using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using _1509_APIEF.Models;
using Microsoft.EntityFrameworkCore;

namespace _1509_APIEF.Context
{
    public class AgendaContext : DbContext
    {
        public AgendaContext(DbContextOptions<AgendaContext> options)
        : base(options) { }

        public DbSet<Contato> contatos{ get; set; }
    }
}