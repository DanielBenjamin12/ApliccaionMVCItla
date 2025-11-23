using ApliccaionMVCItla.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace ApliccaionMVCItla.Data
{
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext(options)
    {
        public DbSet<Alumnos> Alumnos { get; set; }
        public DbSet<Carreras> Carreras { get; set; }
    }
}
