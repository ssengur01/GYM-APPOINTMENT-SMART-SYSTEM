using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using SporSalonuRandevuSistemi.Infrastructure.Models;

namespace SporSalonuRandevuSistemi.Infrastructure.Data;

public partial class SporSalonuRandevuDbContext : DbContext
{
    public SporSalonuRandevuDbContext(DbContextOptions<SporSalonuRandevuDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<EmailTemplate> EmailTemplates { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
