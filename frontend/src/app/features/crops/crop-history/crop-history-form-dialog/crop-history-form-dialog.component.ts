import { Component, inject } from '@angular/core';
import { ReactiveFormsModule, FormBuilder, Validators } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MAT_DIALOG_DATA, MatDialogModule, MatDialogRef } from '@angular/material/dialog';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { CropHistoricalData } from '../../../../core/models/crop.model';
import { BRAZILIAN_UFS } from '../crop-history.component';

@Component({
  selector: 'app-crop-history-form-dialog',
  imports: [
    ReactiveFormsModule,
    MatDialogModule, MatButtonModule,
    MatFormFieldModule, MatInputModule, MatSelectModule
  ],
  templateUrl: './crop-history-form-dialog.component.html',
  styleUrl: './crop-history-form-dialog.component.scss'
})
export class CropHistoryFormDialogComponent {
  private fb = inject(FormBuilder);
  readonly ref = inject(MatDialogRef<CropHistoryFormDialogComponent>);
  readonly editData = inject<CropHistoricalData | null>(MAT_DIALOG_DATA, { optional: true });

  readonly ufs = BRAZILIAN_UFS;
  readonly isEditMode = !!this.editData;

  private defaultSafra(): string {
    const y = new Date().getFullYear();
    return `${y}/${y + 1}`;
  }

  form = this.fb.group({
    year:         [this.editData?.year ?? new Date().getFullYear(), [Validators.required, Validators.min(1900)]],
    safra:        [this.editData?.safra ?? this.defaultSafra(), [Validators.required, Validators.maxLength(20)]],
    uf:           [this.editData?.uf ?? '', [Validators.required]],
    yieldKgPerHa: [this.editData?.yieldKgPerHa ?? null as number | null, [Validators.required, Validators.min(0)]],
    pricePerKg:   [this.editData?.pricePerKg ?? null as number | null, [Validators.required, Validators.min(0)]],
    costPerHa:    [this.editData?.costPerHa ?? null as number | null, [Validators.required, Validators.min(0)]]
  });

  submit() {
    if (this.form.invalid) return;
    const { year, safra, uf, yieldKgPerHa, pricePerKg, costPerHa } = this.form.value;
    if (this.isEditMode) {
      this.ref.close({ safra: safra!, yieldKgPerHa: yieldKgPerHa!, pricePerKg: pricePerKg!, costPerHa: costPerHa! });
    } else {
      this.ref.close({ year: year!, safra: safra!, uf: uf!, yieldKgPerHa: yieldKgPerHa!, pricePerKg: pricePerKg!, costPerHa: costPerHa! });
    }
  }
}
