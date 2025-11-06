using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<EventRow> Events => Set<EventRow>();
    public DbSet<OutboxRow> Outbox => Set<OutboxRow>();
    public DbSet<PostReadModel> PostReadModels => Set<PostReadModel>();
    public DbSet<CommentReadModel> Comments => Set<CommentReadModel>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<EventRow>().HasKey(x => x.Sequence);
        modelBuilder.Entity<EventRow>().Property(x => x.Sequence).ValueGeneratedOnAdd();
        modelBuilder.Entity<EventRow>().HasIndex(x => new { x.AggregateId });
        modelBuilder.Entity<PostReadModel>().HasKey(x => x.PostId);
        modelBuilder.Entity<CommentReadModel>().HasKey(x => x.CommentId);
    }
}

public class EventRow
{
    public long Sequence { get; set; }
    public Guid AggregateId { get; set; }
    public long Version { get; set; }
    public string Type { get; set; } = default!;
    public string Data { get; set; } = default!; // JSON
    public DateTime CreatedAt { get; set; }
}

public class OutboxRow
{
    public long Id { get; set; }
    public string Topic { get; set; } = default!;
    public string Payload { get; set; } = default!;
    public DateTime CreatedAt { get; set; }
    public DateTime? PublishedAt { get; set; }
}

public class PostReadModel
{
    public Guid PostId { get; set; }
    public string Caption { get; set; } = string.Empty;
    public string? JpegUrl { get; set; }
    public int CommentCount { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public class CommentReadModel
{
    public Guid CommentId { get; set; }
    public Guid PostId { get; set; }
    public Guid AccountId { get; set; }
    public string Content { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
