using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SporSalonuRandevuSistemi.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class SeedDefaultEmailTemplate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            var now = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ss.fffffffZ");
            
            var defaultTemplateBody = @"<!DOCTYPE html>
<html>
<head>
    <meta charset=""utf-8"">
    <style>
        body { font-family: Arial, sans-serif; line-height: 1.6; color: #333; }
        .container { max-width: 600px; margin: 0 auto; padding: 20px; }
        .header { background-color: #4CAF50; color: white; padding: 20px; text-align: center; }
        .content { padding: 20px; background-color: #f9f9f9; }
        .appointment-details { background-color: white; padding: 15px; margin: 15px 0; border-left: 4px solid #4CAF50; }
        .footer { text-align: center; padding: 20px; font-size: 12px; color: #666; }
    </style>
</head>
<body>
    <div class=""container"">
        <div class=""header"">
            <h1>Randevu Hatırlatma</h1>
        </div>
        <div class=""content"">
            <p>Merhaba {{CustomerName}},</p>
            <p>Yarın randevunuz bulunmaktadır. Detaylar aşağıdadır:</p>
            
            <div class=""appointment-details"">
                <p><strong>Tarih ve Saat:</strong> {{AppointmentDate}}</p>
                <p><strong>Eğitmen:</strong> {{TrainerName}}</p>
                <p><strong>Salon:</strong> {{RoomName}}</p>
            </div>
            
            <p>Randevunuza zamanında gelmenizi rica ederiz.</p>
            <p>İyi günler dileriz!</p>
        </div>
        <div class=""footer"">
            <p>{{TenantName}}</p>
            <p>{{TenantEmail}} | {{TenantPhone}}</p>
        </div>
    </div>
</body>
</html>";

            // Temporarily disable foreign key constraint check
            migrationBuilder.Sql("ALTER TABLE [EmailTemplates] NOCHECK CONSTRAINT [FK_EmailTemplates_Tenants_TenantId];");
            
            // Insert default template with TenantId = 0 (system-wide default)
            migrationBuilder.Sql($@"
                INSERT INTO [EmailTemplates] ([TenantId], [Subject], [BodyTemplate], [IsDefault], [CreatedAt], [UpdatedAt])
                VALUES (0, N'Randevu Hatırlatma', N'{defaultTemplateBody.Replace("'", "''")}', 1, '{now}', '{now}');
            ");
            
            // Re-enable foreign key constraint check
            migrationBuilder.Sql("ALTER TABLE [EmailTemplates] CHECK CONSTRAINT [FK_EmailTemplates_Tenants_TenantId];");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DELETE FROM [EmailTemplates] WHERE [TenantId] = 0 AND [IsDefault] = 1;");
        }
    }
}
