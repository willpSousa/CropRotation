import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { MatCardModule } from '@angular/material/card';
import { MatTableModule } from '@angular/material/table';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatChipsModule } from '@angular/material/chips';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatTooltipModule } from '@angular/material/tooltip';
import { MatSnackBarModule, MatSnackBar } from '@angular/material/snack-bar';
import { MatDialog } from '@angular/material/dialog';
import { ConfirmDialogComponent } from '../../../shared/components/confirm-dialog/confirm-dialog.component';
import { OptimizationService } from '../../../core/services/optimization.service';
import { OptimizationRun, OptimizationStatus } from '../../../core/models/optimization.model';
import { OptimizationStatusBadgeComponent } from '../../../shared/components/optimization-status-badge/optimization-status-badge.component';
import { AppToolbarComponent } from '../../../shared/components/app-toolbar/app-toolbar.component';

@Component({
  selector: 'app-optimization-list',
  imports: [
    CommonModule, RouterLink,
    MatCardModule, MatTableModule, MatButtonModule, MatIconModule,
    MatChipsModule, MatProgressSpinnerModule, MatSnackBarModule, MatTooltipModule,
    OptimizationStatusBadgeComponent, AppToolbarComponent
  ],
  templateUrl: './optimization-list.component.html',
  styleUrl: './optimization-list.component.scss'
})
export class OptimizationListComponent implements OnInit {
  private optimizationService = inject(OptimizationService);
  private snack = inject(MatSnackBar);
  private dialog = inject(MatDialog);

  private readonly numericToStatus: Record<number, OptimizationStatus> = {
    0: 'Pending',
    1: 'Running',
    2: 'Completed',
    3: 'Failed',
    4: 'InsufficientData',
  };

  /** Normaliza o status para as comparações dos @if de ações. */
  protected normalizeStatus(status: OptimizationStatus | number): OptimizationStatus {
    return typeof status === 'number' ? (this.numericToStatus[status] ?? 'Pending') : status;
  }

  runs    = signal<OptimizationRun[]>([]);
  running = signal<number | null>(null);
  columns = ['name', 'farm', 'target', 'status', 'created', 'actions'];

  ngOnInit() {
    this.optimizationService.getAll().subscribe(r => this.runs.set(r));
  }

  deleteOptimization(run: OptimizationRun) {
    const ref = this.dialog.open(ConfirmDialogComponent, {
      data: {
        title: 'Excluir otimização',
        message: `Deseja excluir a otimização "${run.name}"? Esta ação não pode ser desfeita.`,
        confirmLabel: 'Excluir',
        confirmColor: 'warn'
      }
    });
    ref.afterClosed().subscribe(confirmed => {
      if (!confirmed) return;
      this.optimizationService.delete(run.id).subscribe({
        next: () => {
          this.runs.update(list => list.filter(r => r.id !== run.id));
          this.snack.open('Otimização excluída.', 'OK', { duration: 3000 });
        },
        error: () => this.snack.open('Erro ao excluir otimização.', 'OK', { duration: 4000 })
      });
    });
  }

  runOptimization(run: OptimizationRun) {
    this.running.set(run.id);
    this.runs.update(list => list.map(r => r.id === run.id ? { ...r, status: 'Running' as const } : r));
    this.optimizationService.run(run.id).subscribe({
      next: () => {
        this.running.set(null);
        this.runs.update(list => list.map(r =>
          r.id === run.id ? { ...r, status: 'Completed' as const } : r
        ));
        this.snack.open('Otimização concluída!', 'Ver Resultados', { duration: 5000 });
      },
      error: () => {
        this.running.set(null);
        // Re-busca o run para refletir o status real persistido (pode ser Failed ou InsufficientData)
        this.optimizationService.getById(run.id).subscribe({
          next: updated => this.runs.update(list => list.map(r => r.id === run.id ? updated : r)),
          error: () => this.runs.update(list => list.map(r =>
            r.id === run.id ? { ...r, status: 'Failed' as const } : r
          ))
        });
        this.snack.open('Falha ao executar otimização.', 'OK', { duration: 5000 });
      }
    });
  }
}
