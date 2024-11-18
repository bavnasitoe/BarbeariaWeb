using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using BarbeariaWeb.Models;

namespace BarbeariaWeb.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        public DbSet<BarbeariaWeb.Models.Utilizador> Utilizador { get; set; } = default!;
        public DbSet<BarbeariaWeb.Models.Corte> Corte { get; set; } = default!;
        public DbSet<BarbeariaWeb.Models.Barbearia> Barbearia { get; set; } = default!;
        public DbSet<BarbeariaWeb.Models.Fila> Fila { get; set; } = default!;
        public DbSet<BarbeariaWeb.Models.Imagem> Imagem { get; set; } = default!;
    }
}
