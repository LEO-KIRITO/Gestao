using Gestao.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Gestao.Data;
public class ApplicationDbContext : IdentityDbContext
{
    // Passo 2 : Após criar Model, declarar ela no context
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }
    // Aqui nós declaramos a Model que você acabou de criar!
    public DbSet<Categoria> Categorias { get; set; }
    public DbSet<Local> Locais { get; set; }
    public DbSet<Evento> Eventos { get; set; }

    // Passo 3 :
    // Criar um migration que será responsável por
    // fazer uma estrutura em SQL, baseado nas Models
    // Chamadas:
    // 1. add-migration AddCategoria
    // 2. Update-database
}

