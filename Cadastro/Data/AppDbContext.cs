using System;
using CadastroUsuario.Models;
using Microsoft.EntityFrameworkCore;

namespace CadastroUsuario.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
    : base(options)
    {  
    }

    public DbSet<Cadastro> Cadastrodb { get; set; }
}
