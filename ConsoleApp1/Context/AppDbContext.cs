using ConsoleApp1.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.Context
{
	internal class AppDbContext : DbContext
	{
		protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
		{
			optionsBuilder.UseSqlServer(@"Server=(localdb)\MSSQLLocalDB;Database=OrmIntroMPA101Db;Trusted_connection=true;TrustServerCertificate=true");
			base.OnConfiguring(optionsBuilder);
		}
		public DbSet<Product> Products { get; set; }

		public DbSet<Category> Categories { get; set; }

	}
}
