import { Component, OnInit, inject, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { DatePipe } from '@angular/common';
import { FormDefinitionService } from '../../core/services/form-definition.service';
import { FormSummary } from '../../core/models/form-summary.model';

@Component({
  selector: 'app-admin-forms-list',
  imports: [RouterLink, DatePipe],
  templateUrl: './admin-forms-list.html',
  styleUrl: './admin-forms-list.scss'
})
export class AdminFormsList implements OnInit {
  private readonly formService = inject(FormDefinitionService);

  readonly forms = signal<FormSummary[]>([]);
  readonly loading = signal(true);
  readonly errorMessage = signal<string | null>(null);

  ngOnInit(): void {
    this.formService.getAll().subscribe({
      next: (data) => {
        this.forms.set(data);
        this.loading.set(false);
      },
      error: () => {
        this.errorMessage.set('Form listesi yüklenemedi.');
        this.loading.set(false);
      }
    });
  }
}