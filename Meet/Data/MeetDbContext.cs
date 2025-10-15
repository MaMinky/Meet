using Meet.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace Meet.Data
{
    public class MeetDbContext : DbContext
    {
        public MeetDbContext(DbContextOptions<MeetDbContext> options)
            : base(options)
        {
        }

        // Định nghĩa các DbSet tương ứng với các bảng SQL
        public DbSet<User> Users { get; set; } = null!;
        public DbSet<Class> Classes { get; set; } = null!;
        public DbSet<Enrollment> Enrollments { get; set; } = null!;
        public DbSet<Assignment> Assignments { get; set; } = null!;
        public DbSet<Message> Messages { get; set; } = null!;
        public DbSet<Attachment> Attachments { get; set; } = null!;
        public DbSet<VideoCall> VideoCalls { get; set; } = null!;
        public DbSet<Friendship> Friendships { get; set; } = null!;


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Thiết lập Khóa chính kép (Composite Key) cho bảng Enrollments
            // Mặc dù bạn có EnrollmentID, ràng buộc UNIQUE (ClassID, UserID) nên được thêm
            modelBuilder.Entity<Enrollment>()
                .HasIndex(e => new { e.ClassID, e.UserID })
                .IsUnique();

            // Cấu hình quan hệ cho bảng Message
            modelBuilder.Entity<Message>()
                .HasOne(m => m.Sender)
                .WithMany(u => u.SentMessages)
                .HasForeignKey(m => m.SenderID)
                .OnDelete(DeleteBehavior.Restrict); // Giữ người gửi

            modelBuilder.Entity<Message>()
                .HasOne(m => m.Receiver)
                .WithMany(u => u.ReceivedMessages)
                .HasForeignKey(m => m.ReceiverID)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Restrict); // Giữ người nhận

            // Cấu hình quan hệ phức tạp cho bảng Friendship
            modelBuilder.Entity<Friendship>()
                .HasOne(f => f.User1)
                .WithMany(u => u.Friendships1)
                .HasForeignKey(f => f.User1ID)
                .OnDelete(DeleteBehavior.Restrict); // Không xóa User nếu còn Friendship

            modelBuilder.Entity<Friendship>()
                .HasOne(f => f.User2)
                .WithMany(u => u.Friendships2)
                .HasForeignKey(f => f.User2ID)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Friendship>()
                .HasIndex(f => new { f.User1ID, f.User2ID })
                .IsUnique();

            // Cấu hình quan hệ cho Teacher trong Class
            modelBuilder.Entity<Class>()
                .HasOne(c => c.Teacher)
                .WithMany(u => u.ClassesTaught)
                .HasForeignKey(c => c.TeacherID)
                .OnDelete(DeleteBehavior.Restrict); // Không xóa Teacher nếu lớp vẫn tồn tại

            // Thiết lập ClassCode là Unique
            modelBuilder.Entity<Class>()
                .HasIndex(c => c.ClassCode)
                .IsUnique();
        }
    }
}
