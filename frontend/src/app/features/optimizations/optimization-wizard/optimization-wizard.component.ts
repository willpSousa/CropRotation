import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { HttpErrorResponse } from '@angular/common/http';
import { Router, RouterLink } from '@angular/router';
import { ReactiveFormsModule, FormsModule, FormBuilder, Validators } from '@angular/forms';
import { MatCardModule } from '@angular/material/card';
import { MatStepperModule } from '@angular/material/stepper';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatCheckboxModule } from '@angular/material/checkbox';
import { MatListModule } from '@angular/material/list';
import { MatSnackBarModule, MatSnackBar } from '@angular/material/snack-bar';
import { MatProgressBarModule } from '@angular/material/progress-bar';
import { CropService } from '../../../core/services/crop.service';
import { FarmService } from '../../../core/services/farm.service';
import { OptimizationService } from '../../../core/services/optimization.service';
import { CoreToolbarComponent } from '../../../shared/components/core-toolbar/core-toolbar.component';
import { Farm } from '../../../core/models/farm.model';
import { Crop } from '../../../core/models/crop.model';
import { CropMinAreaConstraint } from '../../../core/models/optimization.model';
import { forkJoin } from 'rxjs';

@Component({
  selector: 'app-optimization-wizard',
  imports: [
    CommonModule, ReactiveFormsModule, FormsModule, RouterLink,
    MatCardModule, MatStepperModule, MatButtonModule, MatIconModule,
    MatFormFieldModule, MatInputModule, MatSelectModule, MatCheckboxModule,
    MatListModule, MatSnackBarModule, MatProgressBarModule, CoreToolbarComponent
  ],
  templateUrl: './optimization-wizard.component.html',
  styleUrl: './optimization-wizard.component.scss'
})
export class OptimizationWizardComponent implements OnInit {
  private cropService         = inject(CropService);
  private farmService         = inject(FarmService);
  private optimizationService = inject(OptimizationService);
  private fb     = inject(FormBuilder);
  private router = inject(Router);
  private snack  = inject(MatSnackBar);

  farms    = signal<Farm[]>([]);
  crops    = signal<Crop[]>([]);
  submitting = signal(false);

  selectedCropIds: number[] = [];
  allowMonoculture = false;
  cropMinAreas: Record<number, number | null> = {};

  get selectedCrops(): Crop[] {
    return this.crops().filter(c => this.selectedCropIds.includes(c.id));
  }

  step1 = this.fb.group({
    name:         ['', [Validators.required, Validators.maxLength(200)]],
    farmId:       [null as number | null, Validators.required],
    targetIncome: [400000, [Validators.required, Validators.min(1)]],
    riskSteps:    [10, [Validators.required, Validators.min(2), Validators.max(50)]]
  });

  selectedFarmName = () => {
    const id = this.step1.get('farmId')?.value;
    return this.farms().find(f => f.id === id)?.name ?? '—';
  };

  get selectedFarmArea(): number {
    const id = this.step1.get('farmId')?.value;
    return this.farms().find(f => f.id === id)?.totalAreaHa ?? 0;
  }

  get totalMinArea(): number {
    return Object.values(this.cropMinAreas)
      .filter((v): v is number => v !== null && v > 0)
      .reduce((sum, v) => sum + v, 0);
  }

  get minAreaExceedsFarmArea(): boolean {
    return this.selectedFarmArea > 0 && this.totalMinArea > this.selectedFarmArea;
  }

  ngOnInit() {
    forkJoin({
      farms: this.farmService.getAll(),
      crops: this.cropService.getAll(false)
    }).subscribe(({ farms, crops }) => {
      this.farms.set(farms);
      this.crops.set(crops);
    });
  }

  submit() {
    if (this.step1.invalid || this.selectedCropIds.length < 2) return;
    const { name, farmId, targetIncome, riskSteps } = this.step1.value;

    const minAreaConstraints: CropMinAreaConstraint[] = Object.entries(this.cropMinAreas)
      .filter(([, area]) => area !== null && area! > 0)
      .map(([cropId, area]) => ({ cropId: Number(cropId), minAreaHa: area! }));

    this.submitting.set(true);
    this.optimizationService.create({
      name: name!,
      farmId: farmId!,
      targetIncome: targetIncome!,
      cropIds: [...this.selectedCropIds],
      riskSteps: riskSteps ?? 10,
      allowMonoculture: this.allowMonoculture,
      minAreaConstraints: minAreaConstraints.length > 0 ? minAreaConstraints : undefined
    }).subscribe({
      next: run => {
        this.optimizationService.run(run.id).subscribe({
          next: () => {
            this.submitting.set(false);
            this.snack.open('Otimização concluída!', 'OK', { duration: 3000 });
            this.router.navigate(['/optimizations', run.id, 'results']);
          },
          error: (err: HttpErrorResponse) => {
            this.submitting.set(false);
            const apiMsg: string | undefined = err.error?.errors?.[0];
            const msg = apiMsg ?? 'Otimização criada, mas falhou na execução. Verifique a lista.';
            this.snack.open(msg, 'Fechar', { duration: 12000 });
            this.router.navigate(['/optimizations']);
          }
        });
      },
      error: () => {
        this.submitting.set(false);
        this.snack.open('Falha ao criar otimização.', 'OK', { duration: 4000 });
      }
    });
  }
}
