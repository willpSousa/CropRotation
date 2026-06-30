import { Component, inject } from '@angular/core';
import { ReactiveFormsModule, FormBuilder, Validators } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MAT_DIALOG_DATA, MatDialogModule, MatDialogRef } from '@angular/material/dialog';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatTooltipModule } from '@angular/material/tooltip';
import { MatIconModule } from '@angular/material/icon';
import { Crop, RotationYieldAdjustment } from '../../../../core/models/crop.model';

export interface RotationAdjustmentDialogData {
  allCrops: Crop[];
  currentCropId: number;
  editData?: RotationYieldAdjustment;
}

@Component({
  selector: 'app-rotation-adjustment-form-dialog',
  imports: [
    ReactiveFormsModule,
    MatDialogModule, MatButtonModule, MatIconModule,
    MatFormFieldModule, MatInputModule, MatSelectModule, MatTooltipModule
  ],
  templateUrl: './rotation-adjustment-form-dialog.component.html',
  styleUrl: './rotation-adjustment-form-dialog.component.scss'
})
export class RotationAdjustmentFormDialogComponent {
  private fb   = inject(FormBuilder);
  readonly ref  = inject(MatDialogRef<RotationAdjustmentFormDialogComponent>);
  readonly data = inject<RotationAdjustmentDialogData>(MAT_DIALOG_DATA);

  readonly isEditMode  = !!this.data.editData;
  readonly otherCrops  = this.data.allCrops.filter(c => c.id !== this.data.currentCropId);

  form = this.fb.group({
    precedingCropId: [this.data.editData?.precedingCropId ?? null as number | null],
    yieldFactor:     [this.data.editData?.yieldFactor ?? 1.10, [Validators.required, Validators.min(0.01), Validators.max(5)]]
  });

  submit() {
    if (this.form.invalid) return;
    const { precedingCropId, yieldFactor } = this.form.value;
    this.ref.close({
      precedingCropId: precedingCropId ?? null,
      yieldFactor:     yieldFactor!
    });
  }
}
