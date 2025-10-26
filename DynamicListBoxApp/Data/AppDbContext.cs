using DynamicListBoxApp.Models;
using Microsoft.EntityFrameworkCore;

namespace DynamicListBoxApp.Data
{
	public class AppDbContext : DbContext
	{
		public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

		public DbSet<ListItem> ListItems { get; set; }
	}
}
