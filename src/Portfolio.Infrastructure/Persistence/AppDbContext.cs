using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Portfolio.Domain.Entities;

namespace Portfolio.Infrastructure.Persistence;

public class AppDbContext : IdentityDbContext<ApplicationUser>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Setting> Settings => Set<Setting>();
    public DbSet<SocialLink> SocialLinks => Set<SocialLink>();
    public DbSet<HeroRole> HeroRoles => Set<HeroRole>();

    public DbSet<SkillCategory> SkillCategories => Set<SkillCategory>();
    public DbSet<Skill> Skills => Set<Skill>();

    public DbSet<Experience> Experiences => Set<Experience>();
    public DbSet<Education> Education => Set<Education>();
    public DbSet<Certification> Certifications => Set<Certification>();

    public DbSet<Service> Services => Set<Service>();
    public DbSet<ServiceFeature> ServiceFeatures => Set<ServiceFeature>();
    public DbSet<ServiceProcess> ServiceProcess => Set<ServiceProcess>();
    public DbSet<ServiceImage> ServiceImages => Set<ServiceImage>();

    public DbSet<PortfolioCategory> PortfolioCategories => Set<PortfolioCategory>();
    public DbSet<Project> Projects => Set<Project>();
    public DbSet<ProjectImage> ProjectImages => Set<ProjectImage>();
    public DbSet<ProjectFeature> ProjectFeatures => Set<ProjectFeature>();

    public DbSet<Testimonial> Testimonials => Set<Testimonial>();
    public DbSet<Faq> Faqs => Set<Faq>();
    public DbSet<Contact> Contacts => Set<Contact>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        // Required for Identity schema configuration.
        base.OnModelCreating(builder);

        // -------- Unique constraints --------
        builder.Entity<Service>()
            .HasIndex(s => s.Slug)
            .IsUnique();

        builder.Entity<Project>()
            .HasIndex(p => p.Slug)
            .IsUnique();

        builder.Entity<PortfolioCategory>()
            .HasIndex(c => c.FilterSlug)
            .IsUnique();

        // -------- Relationships + cascade rules --------
        // Deleting a category is blocked while projects reference it (Restrict),
        // so you don't silently lose projects. Child collections of a project/service
        // cascade-delete with their parent.

        builder.Entity<Skill>()
            .HasOne(s => s.Category)
            .WithMany(c => c.Skills)
            .HasForeignKey(s => s.CategoryId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<ServiceFeature>()
            .HasOne(f => f.Service)
            .WithMany(s => s.Features)
            .HasForeignKey(f => f.ServiceId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<ServiceProcess>()
            .HasOne(p => p.Service)
            .WithMany(s => s.ProcessSteps)
            .HasForeignKey(p => p.ServiceId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<ServiceImage>()
            .HasOne(i => i.Service)
            .WithMany(s => s.Images)
            .HasForeignKey(i => i.ServiceId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<Project>()
            .HasOne(p => p.Category)
            .WithMany(c => c.Projects)
            .HasForeignKey(p => p.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<ProjectImage>()
            .HasOne(i => i.Project)
            .WithMany(p => p.Images)
            .HasForeignKey(i => i.ProjectId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<ProjectFeature>()
            .HasOne(f => f.Project)
            .WithMany(p => p.Features)
            .HasForeignKey(f => f.ProjectId)
            .OnDelete(DeleteBehavior.Cascade);

        // -------- Seed the single settings row --------
        builder.Entity<Setting>().HasData(new Setting
        {
            Id = 1,
            SiteName = "Your Name",
            Tagline = "Full-Stack Software Engineer",
            Bio = "Short bio goes here.",
            Quote = "Building meaningful digital experiences through creative code.",
            Location = "Cairo, Egypt",
            Email = "you@example.com",
            YearsExperience = 6,
            ProjectsCompleted = 50,
            HappyClients = 30
        });
    }
}