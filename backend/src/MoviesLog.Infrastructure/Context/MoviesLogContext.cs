using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using MoviesLog.Domain.Entities;

namespace MoviesLog.Infrastructure.Context
{
    public class MoviesLogContext : DbContext
    {
        public MoviesLogContext(DbContextOptions<MoviesLogContext> options) : base(options) { }
        public DbSet<User> Users { get; set; } = null!;
        public DbSet<Genre> Genres { get; set; } = null!;
        public DbSet<Movie> Movies { get; set; } = null!;
        public DbSet<Watchlist> Watchlist { get; set; } = null!;
        public DbSet<History> History { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>().HasIndex(u => u.Email).IsUnique();
            modelBuilder.Entity<Genre>().HasIndex(g => g.GenreName).IsUnique();
            modelBuilder.Entity<Movie>().HasOne(m => m.Genre).WithMany(g => g.Movies).HasForeignKey(m => m.GenreId).OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<Watchlist>().HasOne(w => w.User).WithMany(u => u.Watchlists).HasForeignKey(w => w.UserId).OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<Watchlist>().HasOne(w => w.Movie).WithMany(m => m.Watchlist).HasForeignKey(w => w.MovieId).OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<History>().HasOne(h => h.User).WithMany(u => u.Histories).HasForeignKey(h => h.UserId).OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<History>().HasOne(h => h.Movie).WithMany(m => m.Histories).HasForeignKey(h => h.MovieId).OnDelete(DeleteBehavior.Cascade);
            base.OnModelCreating(modelBuilder);
        }
    }
}
