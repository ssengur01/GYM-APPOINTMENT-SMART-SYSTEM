using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace SporSalonuRandevuSistemi.Infrastructure.Models;

[Index("TenantId", Name = "IX_EmailTemplates_TenantId", IsUnique = true)]
[Index("TenantId1", Name = "IX_EmailTemplates_TenantId1")]
public partial class EmailTemplate
{
    [Key]
    public int Id { get; set; }

    public int TenantId { get; set; }

    [StringLength(500)]
    public string Subject { get; set; } = null!;

    public string BodyTemplate { get; set; } = null!;

    public bool IsDefault { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public int? TenantId1 { get; set; }
}
