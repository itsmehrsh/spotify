using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Spotify.Core.Entities;

namespace Spotify.Core.Data;

public class AppDbContext
    : IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        modelBuilder.Entity<Album>()
            .HasOne<Artist>()
            .WithMany()
            .HasForeignKey(x => x.ArtistId)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<Song>()
            .HasOne<Artist>()
            .WithMany()
            .HasForeignKey(x => x.ArtistId)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<Song>()
            .HasOne<Genre>()
            .WithMany()
            .HasForeignKey(x => x.GenreId)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<Song>()
            .HasOne<Album>()
            .WithMany()
            .HasForeignKey(x => x.AlbumId)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.NoAction);
        
        modelBuilder.Entity<Playlist>()
            .HasOne<ApplicationUser>()
            .WithMany()
            .HasForeignKey(x => x.OwnerId)
            .OnDelete(DeleteBehavior.NoAction);
        
        modelBuilder.Entity<PlaylistSong>()
            .HasKey(x => new { x.PlaylistId, x.SongId });

        modelBuilder.Entity<PlaylistSong>()
            .HasOne<Playlist>()
            .WithMany()
            .HasForeignKey(x => x.PlaylistId)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<PlaylistSong>()
            .HasOne<Song>()
            .WithMany()
            .HasForeignKey(x => x.SongId)
            .OnDelete(DeleteBehavior.NoAction);
        
        modelBuilder.Entity<FavoriteSong>()
            .HasKey(x => new { x.UserId, x.SongId });

        modelBuilder.Entity<FavoriteSong>()
            .HasOne<ApplicationUser>()
            .WithMany()
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<FavoriteSong>()
            .HasOne<Song>()
            .WithMany()
            .HasForeignKey(x => x.SongId)
            .OnDelete(DeleteBehavior.NoAction);
        
        modelBuilder.Entity<ListeningEvent>()
            .HasOne<ApplicationUser>()
            .WithMany()
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<ListeningEvent>()
            .HasOne<Song>()
            .WithMany()
            .HasForeignKey(x => x.SongId)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<ListeningEvent>()
            .HasIndex(x => new { x.UserId, x.StartedAtUtc });
        
        modelBuilder.Entity<Comment>()
            .HasOne<ApplicationUser>()
            .WithMany()
            .HasForeignKey(x => x.AuthorId)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<Comment>()
            .HasOne<Song>()
            .WithMany()
            .HasForeignKey(x => x.SongId)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<Comment>()
            .HasOne<Album>()
            .WithMany()
            .HasForeignKey(x => x.AlbumId)
            .OnDelete(DeleteBehavior.NoAction);
        
        modelBuilder.Entity<Comment>()
            .ToTable(table => table.HasCheckConstraint(
                "CK_Comment_Target",
                """
                ([SongId] IS NOT NULL AND [AlbumId] IS NULL)
                OR
                ([SongId] IS NULL AND [AlbumId] IS NOT NULL)
                """
            ));
    }

    public DbSet<Artist> Artists => Set<Artist>();
    public DbSet<Album> Albums => Set<Album>();
    public DbSet<Song> Songs => Set<Song>();
    public DbSet<Genre> Genres => Set<Genre>();
    public DbSet<Playlist> Playlists => Set<Playlist>();
    public DbSet<PlaylistSong> PlaylistSongs => Set<PlaylistSong>();
    public DbSet<FavoriteSong> FavoriteSongs => Set<FavoriteSong>();
    public DbSet<ListeningEvent> ListeningEvents => Set<ListeningEvent>();
    public DbSet<Comment> Comments => Set<Comment>();
}