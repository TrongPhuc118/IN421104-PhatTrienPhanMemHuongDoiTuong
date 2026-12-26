using EduHub.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace EduHub.Infrastructure.Persistence;

public class EduHubDbContext(DbContextOptions<EduHubDbContext> options) : DbContext(options)
{
    public DbSet<Member> Members => Set<Member>();
    public DbSet<Club> Clubs => Set<Club>();
    public DbSet<Event> Events => Set<Event>();
    public DbSet<Registration> Registrations => Set<Registration>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Member>(b =>
        {
            b.ToTable("members");
            b.HasKey(m => m.Id);
            b.Property(m => m.StudentId).HasMaxLength(20).IsRequired();
            b.HasIndex(m => m.StudentId).IsUnique();
            b.Property(m => m.FullName).HasMaxLength(150).IsRequired();
            b.Property(m => m.Email).HasMaxLength(200).IsRequired();
            b.HasIndex(m => m.Email).IsUnique();
        });

        modelBuilder.Entity<Club>(b =>
        {
            b.ToTable("clubs");
            b.HasKey(c => c.Id);
            b.Property(c => c.Name).HasMaxLength(150).IsRequired();
            b.Property(c => c.Description).HasMaxLength(1000);
        });

        modelBuilder.Entity<Event>(b =>
        {
            b.ToTable("events");
            b.HasKey(e => e.Id);
            b.Property(e => e.Name).HasMaxLength(200).IsRequired();
            b.Property(e => e.Description).HasMaxLength(2000);
            b.Property(e => e.Location).HasMaxLength(200);
            b.Property(e => e.Capacity).HasDefaultValue(100);
            b.HasOne<Club>()
                .WithMany()
                .HasForeignKey(e => e.ClubId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Registration>(b =>
        {
            b.ToTable("registrations");
            b.HasKey(r => r.Id);
            b.Property(r => r.Status).HasMaxLength(20).IsRequired();
            b.HasOne<Member>()
                .WithMany()
                .HasForeignKey(r => r.MemberId)
                .OnDelete(DeleteBehavior.Cascade);
            b.HasOne<Event>()
                .WithMany()
                .HasForeignKey(r => r.EventId)
                .OnDelete(DeleteBehavior.Cascade);
            b.HasIndex(r => new { r.MemberId, r.EventId }).IsUnique();
        });
    }

    public async Task SeedAsync(CancellationToken ct = default)
    {
        if (await Clubs.AnyAsync(ct))
            return;

        var techClub = Club.Create("Câu lạc bộ Công nghệ", "Nơi chia sẻ kiến thức lập trình và phát triển phần mềm.");
        var musicClub = Club.Create("Câu lạc bộ Âm nhạc", "Giao lưu ca hát, nhạc cụ và tổ chức đêm nhạc sinh viên.");
        var sportClub = Club.Create("Câu lạc bộ Thể thao", "Rèn luyện sức khỏe qua bóng đá, cầu lông và chạy bộ.");
        Clubs.AddRange(techClub, musicClub, sportClub);

        var workshopEvent = Event.Create(
            "Workshop ASP.NET Core & EF Core",
            techClub.Id,
            DateTime.UtcNow.AddDays(7),
            capacity: 2,
            description: "Thực hành xây dựng REST API với Clean Architecture (giới hạn 2 người để demo trường hợp đầy).",
            location: "Phòng B1.02");

        var acousticEvent = Event.Create(
            "Đêm nhạc Acoustic Mùa Thu",
            musicClub.Id,
            DateTime.UtcNow.AddDays(14),
            capacity: 100,
            description: "Chương trình giao lưu âm nhạc dành cho toàn thể sinh viên.",
            location: "Hội trường A");

        Events.AddRange(workshopEvent, acousticEvent);

        var m1 = Member.Create("SV001", "Nguyễn Văn An", "an.nguyen@eduhub.edu.vn");
        var m2 = Member.Create("SV002", "Trần Thị Bình", "binh.tran@eduhub.edu.vn");
        var m3 = Member.Create("SV003", "Lê Hoàng Cường", "cuong.le@eduhub.edu.vn");
        Members.AddRange(m1, m2, m3);

        await SaveChangesAsync(ct);
    }
}
