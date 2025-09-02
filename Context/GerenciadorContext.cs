using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DesafioDioApi.Entities;
using Microsoft.EntityFrameworkCore;

namespace DesafioDioApi.Context
{
    public class GerenciadorContext : DbContext
    {
        public GerenciadorContext(DbContextOptions<GerenciadorContext> options) : base(options)
        {

        }

        public DbSet<Tarefa> Tarefas { get; set; }
    }
}