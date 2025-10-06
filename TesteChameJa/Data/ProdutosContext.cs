using Microsoft.EntityFrameworkCore;
using TesteChameJa.Models;

namespace TesteChameJa.Data
{
    public class ProdutosContext : DbContext
    {
        public ProdutosContext(DbContextOptions<ProdutosContext> options) : base(options)
        {
        }
        public DbSet<Produto> Produtos { get; set; }
    }
}
