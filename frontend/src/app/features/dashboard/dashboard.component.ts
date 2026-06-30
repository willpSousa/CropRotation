import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { CropService } from '../../core/services/crop.service';
import { FarmService } from '../../core/services/farm.service';
import { OptimizationService } from '../../core/services/optimization.service';
import { AuthService } from '../../core/services/auth.service';
import { Farm } from '../../core/models/farm.model';
import { Crop } from '../../core/models/crop.model';
import { OptimizationRun } from '../../core/models/optimization.model';
import { OptimizationStatusBadgeComponent } from '../../shared/components/optimization-status-badge/optimization-status-badge.component';
import { AppToolbarComponent } from '../../shared/components/app-toolbar/app-toolbar.component';
import { forkJoin } from 'rxjs';

@Component({
  selector: 'app-dashboard',
  imports: [
    CommonModule, RouterLink,
    MatCardModule, MatButtonModule, MatIconModule, MatProgressSpinnerModule,
    OptimizationStatusBadgeComponent, AppToolbarComponent,
  ],
  templateUrl: './dashboard.component.html',
  styleUrl: './dashboard.component.scss'
})
export class DashboardComponent implements OnInit {
  private cropService         = inject(CropService);
  private farmService         = inject(FarmService);
  private optimizationService = inject(OptimizationService);
  protected auth = inject(AuthService);

  loading   = signal(true);
  farms     = signal<Farm[]>([]);
  crops     = signal<Crop[]>([]);
  runs      = signal<OptimizationRun[]>([]);

  completedRuns = () => this.runs().filter(r => r.status === 'Completed').length;
  totalArea     = () => this.farms().reduce((s, f) => s + f.totalAreaHa, 0);
  recentRuns    = () => this.runs().slice(0, 5);

  ngOnInit() {
    forkJoin({
      farms: this.farmService.getAll(),
      crops: this.cropService.getAll(),
      runs:  this.optimizationService.getAll()
    }).subscribe({
      next: ({ farms, crops, runs }) => {
        this.farms.set(farms);
        this.crops.set(crops);
        this.runs.set(runs);
        this.loading.set(false);
      },
      error: () => this.loading.set(false)
    });
  }
}
