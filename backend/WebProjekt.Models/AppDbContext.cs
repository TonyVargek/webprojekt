using Microsoft.EntityFrameworkCore;

namespace WebProjekt.Models;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<UserModel> Users { get; set; } = null!;
    public DbSet<UserLoginModel> UserLogins { get; set; } = null!;
    public DbSet<PostModel> Posts { get; set; } = null!;
    public DbSet<CommentModel> Comments { get; set; } = null!;
    public DbSet<FriendModel> Friends { get; set; } = null!;
    public DbSet<ChatModel> Chats { get; set; } = null!;
    public DbSet<MessageModel> Messages { get; set; } = null!;
    public DbSet<ProgressModel> Progresses { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<FriendModel>(entity =>
        {
            entity.HasOne(f => f.User)
                .WithMany(u => u.Friends)      // collection on UserModel
                .HasForeignKey(f => f.UserId)
                .OnDelete(DeleteBehavior.NoAction);

            entity.HasOne(f => f.UserFriend)
                .WithMany()                    // no collection needed on UserModel
                .HasForeignKey(f => f.UserFriendId)
                .OnDelete(DeleteBehavior.NoAction);
        });
    }
}