import { CommonModule, DatePipe } from '@angular/common';
import { Component, inject, OnInit } from '@angular/core';
import { FormBuilder, ReactiveFormsModule } from '@angular/forms';
import { debounceTime, distinctUntilChanged } from 'rxjs';

import { DomainLog } from '../../core/models/api.models';
import { LogsService } from '../../core/services/logs.service';
import { extractApiErrors } from '../../core/utils/api-error';
import { PaginationComponent } from '../../shared/pagination/pagination.component';

@Component({
  selector: 'app-logs-page',
  imports: [CommonModule, ReactiveFormsModule, PaginationComponent, DatePipe],
  templateUrl: './logs-page.component.html',
  styleUrl: './logs-page.component.scss',
})
export class LogsPageComponent implements OnInit {
  private readonly fb = inject(FormBuilder);
  private readonly logsService = inject(LogsService);

  protected readonly searchForm = this.fb.nonNullable.group({
    field: ['user'],
    value: [''],
  });

  protected logs: DomainLog[] = [];
  protected pageNumber = 1;
  protected pageSize = 5;
  protected totalPages = 0;
  protected totalCount = 0;
  protected loading = false;
  protected errors: string[] = [];

  ngOnInit(): void {
    this.loadLogs();

    this.searchForm.valueChanges
      .pipe(debounceTime(400), distinctUntilChanged())
      .subscribe(() => this.loadLogs(1));
  }

  loadLogs(page: number = 1): void {
    if (page < 1) return;
    if (this.totalPages && page > this.totalPages) return;

    this.loading = true;
    this.errors = [];
    this.pageNumber = page;

    const field = this.searchForm.controls.field.value ?? 'user';
    const value = (this.searchForm.controls.value.value ?? '').trim();

    this.logsService.getLogs(page, this.pageSize, field, value).subscribe({
      next: (response) => {
        this.loading = false;
        this.logs = response.items;
        this.totalCount = response.totalCount;
        this.totalPages = response.totalPages || Math.ceil(this.totalCount / this.pageSize);
      },
      error: (error) => {
        this.loading = false;
        this.errors = extractApiErrors(error);
      },
    });
  }

  protected fileName(path?: string | null): string {
    if (!path) return '';

    const normalized = path.replace(/\\/g, '/');
    return normalized.substring(normalized.lastIndexOf('/') + 1);
  }
}
