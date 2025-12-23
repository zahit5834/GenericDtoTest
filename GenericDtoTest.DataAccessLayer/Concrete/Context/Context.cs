using GenericDtoTest.EntityLayer.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GenericDtoTest.DataAccessLayer.Concrete.Context
{
    public class Context : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("server=.;database=GenericDtoTestDb;integrated security=true;trust server certificate=true");
        }

        public DbSet<Hero> Heroes { get; set; }
        public DbSet<Gallery> Galleries { get; set; }
        public DbSet<Project> Projects { get; set; }
    }
}
