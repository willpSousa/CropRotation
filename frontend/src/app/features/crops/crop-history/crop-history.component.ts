import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { MatCardModule } from '@angular/material/card';
import { MatTableModule } from '@angular/material/table';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatSnackBarModule, MatSnackBar } from '@angular/material/snack-bar';
import { MatDialog, MatDialogModule } from '@angular/material/dialog';
import { MatChipsModule } from '@angular/material/chips';
import { BaseChartDirective } from 'ng2-charts';
import { ChartData, ChartOptions } from 'chart.js';
import { CropService } from '../../../core/services/crop.service';
import { CoreToolbarComponent } from '../../../shared/components/core-toolbar/core-toolbar.component';
import { Crop, CropHistoricalData, RotationYieldAdjustment } from '../../../core/models/crop.model';
import { ConfirmDialogComponent, ConfirmDialogData } from '../../../shared/components/confirm-dialog/confirm-dialog.component';
import { forkJoin } from 'rxjs';
import { CropHistoryFormDialogComponent } from './crop-history-form-dialog/crop-history-form-dialog.component';
import { RotationAdjustmentFormDialogComponent, RotationAdjustmentDialogData } from './rotation-adjustment-form-dialog/rotation-adjustment-form-dialog.component';

export const BRAZILIAN_UFS = [
  'AC','AL','AP','AM','BA','CE','DF','ES','GO',
  'MA','MT','MS','MG','PA','PB','PR','PE','PI',
  'RJ','RN','RS','RO','RR','SC','SP','SE','TO'
];

@Component({
  selector: 'app-crop-history',
  imports: [
    CommonModule, RouterLink,
    MatCardModule, MatTableModule, MatButtonModule, MatIconModule,
    MatSnackBarModule, MatDialogModule, MatChipsModule,
    BaseChartDirective, CoreToolbarComponent
  ],
  templateUrl: './crop-history.component.html',
  styleUrl: './crop-history.component.scss'
})
export class CropHistoryComponent implements OnInit {
  private cropService = inject(CropService);
  private route  = inject(ActivatedRoute);
  private dialog = inject(MatDialog);
  private snack  = inject(MatSnackBar);

  crop        = signal<Crop | null>(null);
  allCrops    = signal<Crop[]>([]);
  history     = signal<CropHistoricalData[]>([]);
  adjustments = signal<RotationYieldAdjustment[]>([]);

  historyColumns    = ['safra', 'uf', 'yield', 'price', 'cost', 'netReturn', 'actions'];
  adjustmentColumns = ['precedingCrop', 'yieldFactor', 'actions'];

  chartData = computed(() => {
    const sorted = [...this.history()].sort((a, b) => a.year - b.year);
    return {
      labels: sorted.map(h => h.safra),
      datasets: [
        {
          label: 'Receita Bruta (R$/ha)',
          data: sorted.map(h => h.yieldKgPerHa * h.pricePerKg),
          borderColor: '#4caf50',
          backgroundColor: 'rgba(76,175,80,0.1)',
          fill: true,
          tension: 0.3
        },
        {
          label: 'Custo (R$/ha)',
          data: sorted.map(h => h.costPerHa),
          borderColor: '#f44336',
          backgroundColor: 'rgba(244,67,54,0.05)',
          fill: false,
          tension: 0.3
        }
      ]
    } as ChartData;
  });

  chartOptions: ChartOptions = {
    responsive: true,
    plugins: { legend: { display: true } },
    scales: { y: { beginAtZero: false } }
  };

  private get cropId(): number {
    return Number(this.route.snapshot.paramMap.get('id'));
  }

  precedingCropName(adj: RotationYieldAdjustment): string {
    if (adj.precedingCropId === null) return 'Qualquer cultura';
    const c = this.allCrops().find(x => x.id === adj.precedingCropId);
    return c ? `${c.name} (${c.code})` : `ID ${adj.precedingCropId}`;
  }

  ngOnInit() {
    forkJoin({
      crop:        this.cropService.getById(this.cropId),
      history:     this.cropService.getHistory(this.cropId),
      adjustments: this.cropService.getRotationAdjustments(this.cropId),
      allCrops:    this.cropService.getAll(false)
    }).subscribe(({ crop, history, adjustments, allCrops }) => {
      this.crop.set(crop);
      this.history.set(history);
      this.adjustments.set(adjustments);
      this.allCrops.set(allCrops);
    });
  }

  // --- History ---

  openAddHistoryDialog() {
    const ref = this.dialog.open(CropHistoryFormDialogComponent, { width: '480px' });
    ref.afterClosed().subscribe(result => {
      if (!result) return;
      this.cropService.addHistory(this.cropId, result).subscribe(entry => {
        this.history.update(list => [...list, entry].sort((a, b) => a.year - b.year));
        this.snack.open('Safra adicionada!', 'OK', { duration: 3000 });
      });
    });
  }

  openEditHistoryDialog(entry: CropHistoricalData) {
    const ref = this.dialog.open(CropHistoryFormDialogComponent, { width: '480px', data: entry });
    ref.afterClosed().subscribe(result => {
      if (!result) return;
      this.cropService.updateHistory(this.cropId, entry.id, result).subscribe(updated => {
        this.history.update(list => list.map(h => h.id === entry.id ? updated : h).sort((a, b) => a.year - b.year));
        this.snack.open('Safra atualizada!', 'OK', { duration: 3000 });
      });
    });
  }

  confirmDeleteHistory(entry: CropHistoricalData) {
    const ref = this.dialog.open(ConfirmDialogComponent, {
      data: {
        title: 'Excluir Safra',
        message: `Deseja excluir os dados da safra ${entry.safra} (${entry.uf})?`,
        confirmLabel: 'Excluir',
        confirmColor: 'warn'
      } satisfies ConfirmDialogData
    });
    ref.afterClosed().subscribe(confirmed => {
      if (!confirmed) return;
      this.cropService.deleteHistory(this.cropId, entry.id).subscribe(() => {
        this.history.update(list => list.filter(h => h.id !== entry.id));
        this.snack.open('Safra excluída!', 'OK', { duration: 3000 });
      });
    });
  }

  // --- Rotation Adjustments ---

  openAddAdjustmentDialog() {
    const ref = this.dialog.open(RotationAdjustmentFormDialogComponent, {
      width: '520px',
      data: { allCrops: this.allCrops(), currentCropId: this.cropId } satisfies RotationAdjustmentDialogData
    });
    ref.afterClosed().subscribe(result => {
      if (!result) return;
      this.cropService.addRotationAdjustment(this.cropId, result).subscribe(adj => {
        this.adjustments.update(list => [...list, adj]);
        this.snack.open('Ajuste de rotação adicionado!', 'OK', { duration: 3000 });
      });
    });
  }

  openEditAdjustmentDialog(adj: RotationYieldAdjustment) {
    const ref = this.dialog.open(RotationAdjustmentFormDialogComponent, {
      width: '520px',
      data: { allCrops: this.allCrops(), currentCropId: this.cropId, editData: adj } satisfies RotationAdjustmentDialogData
    });
    ref.afterClosed().subscribe(result => {
      if (!result) return;
      this.cropService.updateRotationAdjustment(this.cropId, adj.id, result).subscribe(updated => {
        this.adjustments.update(list => list.map(a => a.id === adj.id ? updated : a));
        this.snack.open('Ajuste atualizado!', 'OK', { duration: 3000 });
      });
    });
  }

  confirmDeleteAdjustment(adj: RotationYieldAdjustment) {
    const precedingLabel = this.precedingCropName(adj);
    const ref = this.dialog.open(ConfirmDialogComponent, {
      data: {
        title: 'Excluir Ajuste de Rotação',
        message: `Deseja excluir o ajuste para a cultura precedente "${precedingLabel}"?`,
        confirmLabel: 'Excluir',
        confirmColor: 'warn'
      } satisfies ConfirmDialogData
    });
    ref.afterClosed().subscribe(confirmed => {
      if (!confirmed) return;
      this.cropService.deleteRotationAdjustment(this.cropId, adj.id).subscribe(() => {
        this.adjustments.update(list => list.filter(a => a.id !== adj.id));
        this.snack.open('Ajuste excluído!', 'OK', { duration: 3000 });
      });
    });
  }
}
