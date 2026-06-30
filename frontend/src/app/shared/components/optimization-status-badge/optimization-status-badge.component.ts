import { Component, input, computed } from '@angular/core';
import { OptimizationStatus } from '../../../core/models/optimization.model';

const NUMERIC_TO_STATUS: Record<number, OptimizationStatus> = {
  0: 'Pending',
  1: 'Running',
  2: 'Completed',
  3: 'Failed',
  4: 'InsufficientData',
};

const STATUS_LABELS: Record<OptimizationStatus, string> = {
  Pending:          'Pendente',
  Running:          'Executando',
  Completed:        'Concluída',
  Failed:           'Falhou',
  InsufficientData: 'Dados insuficientes',
};

@Component({
  selector: 'app-optimization-status-badge',
  templateUrl: './optimization-status-badge.component.html',
  styleUrl: './optimization-status-badge.component.scss',
})
export class OptimizationStatusBadgeComponent {
  /** Aceita tanto o enum como string quanto como número (retrocompatibilidade). */
  status = input.required<OptimizationStatus | number>();

  protected normalized = computed<OptimizationStatus>(() => {
    const s = this.status();
    return typeof s === 'number' ? (NUMERIC_TO_STATUS[s] ?? 'Pending') : s;
  });

  protected label    = computed(() => STATUS_LABELS[this.normalized()]);
  protected cssClass = computed(() => `status-badge status-${this.normalized().toLowerCase()}`);
}
