using Microsoft.EntityFrameworkCore;
using RegistroReceitas.Models;

namespace RegistroReceitas.Data
{
    public class RegistroReceitasContext(DbContextOptions<RegistroReceitasContext> options) : DbContext(options)
    {
        public DbSet<Receita> Receita { get; set; } = default!;
        public DbSet<Usuario> Usuario { get; set; } = default!;
    }
}
