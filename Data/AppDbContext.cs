using Microsoft.EntityFrameworkCore;
using RailwayDepot.Models;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace RailwayDepot.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Wagon> Wagons { get; set; }
        public DbSet<Track> Tracks { get; set; }

    }
}