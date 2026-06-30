import { Component, OnInit, inject, signal, computed } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatTableModule } from '@angular/material/table';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatDividerModule } from '@angular/material/divider';
import { MatChipsModule } from '@angular/material/chips';
import { BaseChartDirective } from 'ng2-charts';
import { ChartData, ChartOptions } from 'chart.js';
import { OptimizationService } from '../../../core/services/optimization.service';
import { CoreToolbarComponent } from '../../../shared/components/core-toolbar/core-toolbar.component';
import { EfficientFrontier, FrontierPoint, OptimizationSolution } from '../../../core/models/optimization.model';
import { forkJoin } from 'rxjs';

@Component({
  selector: 'app-optimization-results',
  imports: [
    CommonModule, RouterLink,
    MatCardModule, MatButtonModule, MatIconModule, MatTableModule,
    MatProgressSpinnerModule, MatDividerModule, MatChipsModule,
    BaseChartDirective, CoreToolbarComponent
  ],
  templateUrl: './optimization-results.component.html',
  styleUrl: './optimization-results.component.scss'
})
export class OptimizationResultsComponent implements OnInit {
  private optimizationService = inject(OptimizationService);
  private route = inject(ActivatedRoute);

  loading        = signal(true);
  loadingDetail  = signal(false);
  frontier       = signal<EfficientFrontier | null>(null);
  selectedSolution = signal<OptimizationSolution | null>(null);

  solutionColumns   = ['num', 'income', 'risk', 'mad', 'select'];
  allocationColumns = ['rotation', 'area', 'nrPerHa', 'total'];

  scatterOptions: ChartOptions<'scatter'> = {
    responsive: true,
    plugins: {
      legend: { display: false },
      tooltip: {
        callbacks: {
          label: (ctx) => {
            const p = ctx.raw as { x: number; y: number };
            return `Risco h: ${p.x.toLocaleString()} | Receita: R$${p.y.toLocaleString()}`;
          }
        }
      }
    },
    scales: {
      x: { title: { display: true, text: 'Medida de Risco (h)' } },
      y: { title: { display: true, text: 'Receita Total (R$)' } }
    }
  };

  allocationChartOptions: ChartOptions<'doughnut'> = {
    responsive: true,
    plugins: { legend: { position: 'bottom', labels: { boxWidth: 12 } } }
  };

  scatterData = computed<ChartData<'scatter'>>(() => {
    const points = this.frontier()?.points ?? [];
    return {
      datasets: [{
        label: 'Fronteira Eficiente',
        data: points.map(p => ({ x: p.riskMeasureH, y: p.totalIncome })),
        backgroundColor: points.map((_, i) =>
          this.selectedSolution()?.solutionNumber === i + 1
            ? '#1565c0'
            : 'rgba(33,150,243,0.7)'
        ),
        pointRadius: 7,
        pointHoverRadius: 10
      }]
    };
  });

  allocationChartData = computed<ChartData<'doughnut'> | null>(() => {
    const sol = this.selectedSolution();
    if (!sol) return null;
    return {
      labels: sol.allocations.map(a => `${a.cropYear1Name}→${a.cropYear2Name}`),
      datasets: [{
        data: sol.allocations.map(a => a.areaHa),
        backgroundColor: [
          '#4caf50','#2196f3','#ff9800','#9c27b0','#f44336','#00bcd4','#795548'
        ]
      }]
    };
  });

  ngOnInit() {
    const runId = Number(this.route.snapshot.paramMap.get('id'));
    this.optimizationService.getEfficientFrontier(runId).subscribe({
      next: f => {
        this.frontier.set(f);
        this.loading.set(false);
        if (f.points.length > 0) this.loadSolution(f.points[0]);
      },
      error: () => this.loading.set(false)
    });
  }

  loadSolution(point: FrontierPoint) {
    this.loadingDetail.set(true);
    this.optimizationService.getSolution(point.id).subscribe({
      next: s => {
        this.selectedSolution.set(s);
        this.loadingDetail.set(false);
      },
      error: () => this.loadingDetail.set(false)
    });
  }

  onChartClick(event: { event?: unknown; active?: { index?: number }[] }) {
    const points = this.frontier()?.points ?? [];
    const idx = event.active?.[0]?.index;
    if (idx != null && points[idx]) this.loadSolution(points[idx]);
  }
}
