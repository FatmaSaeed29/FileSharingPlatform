using FileSharingPlatform.Models;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Reflection.Emit;
using File = FileSharingPlatform.Models.File;

namespace FileSharingPlatform.Data
{
    public class AppDbContext: DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> opts) : base(opts) { }

        public DbSet<User> Users { get; set; } = null!;
        public DbSet<Folder> Folders { get; set; } = null!;
        public DbSet<File> Files { get; set; } = null!;
        public DbSet<PublicShareLink> PublicShareLinks { get; set; } = null!;
        public DbSet<AccessLog> AccessLogs { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder mb)
        {
            base.OnModelCreating(mb);

            // Unique email
            mb.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();

            // Unique folder name per parent and owner
            mb.Entity<Folder>()
                .HasIndex(f => new { f.OwnerId, f.ParentFolderId, f.Name })
                .IsUnique();

            // Unique file name per folder and owner
            mb.Entity<File>()
                .HasIndex(f => new { f.OwnerId, f.FolderId, f.Name })
                .IsUnique();

            // Relationships
            mb.Entity<Folder>()
                .HasOne(f => f.User)
                .WithMany(u => u.Folders)
                .HasForeignKey(f => f.OwnerId)
                .OnDelete(DeleteBehavior.Cascade);

            mb.Entity<File>()
                .HasOne(f => f.Owner)
                .WithMany(u => u.Files)
                .HasForeignKey(f => f.OwnerId)
                .OnDelete(DeleteBehavior.Cascade);

            mb.Entity<PublicShareLink>()
                .HasOne(s => s.Owner)
                .WithMany(u => u.ShareLinks)
                .HasForeignKey(s => s.OwnerId)
                .OnDelete(DeleteBehavior.Cascade);

            // AccessLog -> sharelink
            mb.Entity<AccessLog>()
                .HasOne(a => a.ShareLink)
                .WithMany()
                .HasForeignKey(a => a.ShareLinkId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
