using Microsoft.EntityFrameworkCore;
using NoCodeRequests.Domain.Entities;
using NoCodeRequests.Domain.Enums;

namespace NoCodeRequests.Infrastructure.Persistence;

public static class DbSeeder
{
    public static async Task SeedAsync(AppDbContext db)
    {
        if (await db.Users.AnyAsync())
            return;

        var now = DateTime.UtcNow;

        var admin = new User
        {
            FullName = "Sistem Yöneticisi",
            Email = "admin@demo.com",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin123!"),
            Role = UserRole.Admin,
            CreatedAt = now
        };

        var employee = new User
        {
            FullName = "Ayşe Yılmaz",
            Email = "calisan@demo.com",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Calisan123!"),
            Role = UserRole.Employee,
            CreatedAt = now
        };

        var manager = new User
        {
            FullName = "Mehmet Demir",
            Email = "yonetici@demo.com",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Yonetici123!"),
            Role = UserRole.Manager,
            CreatedAt = now
        };

        db.Users.AddRange(admin, employee, manager);

        var equipmentForm = new FormDefinition
        {
            Name = "Ekipman Talebi",
            Description = "Çalışanların donanım ve ekipman ihtiyaçlarını talep etmesi için kullanılır.",
            IsActive = true,
            CreatedByUserId = admin.Id,
            CreatedAt = now,
            UpdatedAt = now,
            SchemaJson = """
            {
              "fields": [
                { "key": "employeeName", "label": "Çalışan", "type": "text", "required": true, "order": 1 },
                { "key": "equipmentType", "label": "Ekipman Türü", "type": "select", "required": true, "options": ["Laptop", "Monitör", "Klavye / Mouse", "Kulaklık", "Diğer"], "order": 2 },
                { "key": "neededDate", "label": "İhtiyaç Tarihi", "type": "date", "required": true, "order": 3 },
                { "key": "amount", "label": "Tahmini Tutar (TL)", "type": "number", "required": true, "order": 4 },
                { "key": "description", "label": "Açıklama", "type": "text", "required": false, "order": 5 }
              ]
            }
            """
        };

        db.FormDefinitions.Add(equipmentForm);

        var draftSubmission = new FormSubmission
        {
            FormDefinitionId = equipmentForm.Id,
            SubmittedByUserId = employee.Id,
            Status = SubmissionStatus.Draft,
            CreatedAt = now.AddHours(-6),
            UpdatedAt = now.AddHours(-6),
            DataJson = """{"employeeName":"Ayşe Yılmaz","equipmentType":"Kulaklık","neededDate":"2026-12-28","amount":3500,"description":"Toplantılar için gürültü engelleyici kulaklık"}"""
        };

        var PendingApprovalSubmission = new FormSubmission
        {
            FormDefinitionId = equipmentForm.Id,
            SubmittedByUserId = employee.Id,
            Status = SubmissionStatus.PendingApproval,
            CreatedAt = now.AddDays(-1),
            UpdatedAt = now.AddDays(-1),
            SubmittedAt = now.AddDays(-1),
            DataJson = """{"employeeName":"Ayşe Yılmaz","equipmentType":"Laptop","neededDate":"2026-12-30","amount":55000,"description":"Geliştirme ortamı için 32GB RAM dizüstü bilgisayar"}"""
        };

        var approvedSubmission = new FormSubmission
        {
            FormDefinitionId = equipmentForm.Id,
            SubmittedByUserId = employee.Id,
            Status = SubmissionStatus.Approved,
            CreatedAt = now.AddDays(-3),
            UpdatedAt = now.AddDays(-2),
            SubmittedAt = now.AddDays(-3),
            DataJson = """{"employeeName":"Ayşe Yılmaz","equipmentType":"Monitör","neededDate":"2026-12-25","amount":12500,"description":"27 inç 4K harici monitör"}"""
        };

        db.FormSubmissions.AddRange(draftSubmission, PendingApprovalSubmission, approvedSubmission);

        db.SubmissionHistories.AddRange(
            new SubmissionHistory
            {
                FormSubmissionId = draftSubmission.Id,
                ActorUserId = employee.Id,
                Action = WorkflowAction.Created,
                FromStatus = null,
                ToStatus = SubmissionStatus.Draft,
                Comment = "Taslak oluşturuldu",
                CreatedAt = now.AddHours(-6)
            },
            new SubmissionHistory
            {
                FormSubmissionId = PendingApprovalSubmission.Id,
                ActorUserId = employee.Id,
                Action = WorkflowAction.Submitted,
                FromStatus = SubmissionStatus.Draft,
                ToStatus = SubmissionStatus.PendingApproval,
                Comment = "Onaya gönderildi",
                CreatedAt = now.AddDays(-1)
            },
            new SubmissionHistory
            {
                FormSubmissionId = approvedSubmission.Id,
                ActorUserId = employee.Id,
                Action = WorkflowAction.Submitted,
                FromStatus = SubmissionStatus.Draft,
                ToStatus = SubmissionStatus.PendingApproval,
                Comment = "Onaya gönderildi",
                CreatedAt = now.AddDays(-3)
            },
            new SubmissionHistory
            {
                FormSubmissionId = approvedSubmission.Id,
                ActorUserId = manager.Id,
                Action = WorkflowAction.Approved,
                FromStatus = SubmissionStatus.PendingApproval,
                ToStatus = SubmissionStatus.Approved,
                Comment = "Bütçeye uygun, onaylandı.",
                CreatedAt = now.AddDays(-2)
            }
        );

        await db.SaveChangesAsync();
    }
}