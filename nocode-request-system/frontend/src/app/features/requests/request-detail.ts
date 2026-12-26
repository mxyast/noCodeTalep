import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { DatePipe } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { HttpErrorResponse } from '@angular/common/http';
import { AuthService } from '../../core/services/auth.service';
import { SubmissionService } from '../../core/services/submission.service';
import { SubmissionDetail } from '../../core/models/submission-detail.model';
import { StatusBadge } from '../../shared/status-badge/status-badge';

@Component({
  selector: 'app-request-detail',
  imports: [RouterLink, DatePipe, FormsModule, StatusBadge],
  templateUrl: './request-detail.html',
  styleUrl: './request-detail.scss'
})
export class RequestDetail implements OnInit {
  readonly auth = inject(AuthService);
  private readonly route = inject(ActivatedRoute);
  private readonly submissionService = inject(SubmissionService);

  readonly submission = signal<SubmissionDetail | null>(null);
  readonly loading = signal(true);
  readonly acting = signal(false);
  readonly errorMessage = signal<string | null>(null);
  readonly actionMessage = signal<string | null>(null);

  decisionComment = '';

  readonly sortedFields = computed(() => {
    const fields = this.submission()?.fields ?? [];
    return [...fields].sort((a, b) => a.order - b.order);
  });

  readonly canManageApproval = computed(() => {
    const sub = this.submission();
    return this.auth.isManager() && sub?.status === 'PendingApproval';
  });

  readonly canEditDraft = computed(() => {
    const sub = this.submission();
    return sub?.status === 'Draft' && sub.submittedByUserId === this.auth.user()?.id;
  });

  ngOnInit(): void {
    const id = this.route.snapshot.paramMap.get('id');
    if (!id) {
      this.errorMessage.set('Geçersiz talep kimliği.');
      this.loading.set(false);
      return;
    }

    this.submissionService.getById(id).subscribe({
      next: (data) => {
        this.submission.set(data);
        this.loading.set(false);
      },
      error: (err: HttpErrorResponse) => {
        this.errorMessage.set(err.error?.detail ?? 'Talep detayı yüklenemedi.');
        this.loading.set(false);
      }
    });
  }

  getFieldValue(key: string): string {
    const val = this.submission()?.data?.[key];
    if (val === null || val === undefined || val === '') return '-';
    return String(val);
  }

  getActionLabel(action: string): string {
    switch (action) {
      case 'Created': return 'Oluşturuldu';
      case 'Updated': return 'Güncellendi';
      case 'Submitted': return 'Onaya Gönderildi';
      case 'Approved': return 'Onaylandı';
      case 'Rejected': return 'Reddedildi';
      default: return action;
    }
  }

  onApprove(): void {
    const sub = this.submission();
    if (!sub) return;

    this.acting.set(true);
    this.errorMessage.set(null);
    this.actionMessage.set(null);

    this.submissionService.approve(sub.id, { comment: this.decisionComment.trim() || null }).subscribe({
      next: (updated) => {
        this.submission.set(updated);
        this.decisionComment = '';
        this.acting.set(false);
        this.actionMessage.set('Talep başarıyla onaylandı.');
      },
      error: (err: HttpErrorResponse) => {
        this.acting.set(false);
        this.errorMessage.set(err.error?.detail ?? 'Onay işlemi başarısız oldu.');
      }
    });
  }

  onReject(): void {
    const sub = this.submission();
    if (!sub) return;

    if (!this.decisionComment.trim()) {
      this.errorMessage.set('Reddetme işlemi için red nedeni (açıklama) girmelisiniz.');
      return;
    }

    this.acting.set(true);
    this.errorMessage.set(null);
    this.actionMessage.set(null);

    this.submissionService.reject(sub.id, { comment: this.decisionComment.trim() }).subscribe({
      next: (updated) => {
        this.submission.set(updated);
        this.decisionComment = '';
        this.acting.set(false);
        this.actionMessage.set('Talep reddedildi.');
      },
      error: (err: HttpErrorResponse) => {
        this.acting.set(false);
        this.errorMessage.set(err.error?.detail ?? 'Reddetme işlemi başarısız oldu.');
      }
    });
  }
}