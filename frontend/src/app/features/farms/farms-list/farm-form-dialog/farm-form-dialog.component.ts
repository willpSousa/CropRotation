import { Component, inject } from '@angular/core';
import { ReactiveFormsModule, FormBuilder, Validators } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatDialogModule, MatDialogRef } from '@angular/material/dialog';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { BRAZILIAN_UFS } from '../../../crops/crop-history/crop-history.component';

@Component({
  selector: 'app-farm-form-dialog',
  imports: [
    ReactiveFormsModule,
    MatDialogModule, MatButtonModule,
    MatFormFieldModule, MatInputModule, MatSelectModule
  ],
  templateUrl: './farm-form-dialog.component.html',
  styleUrl: './farm-form-dialog.component.scss'
})
export class FarmFormDialogComponent {
  private fb = inject(FormBuilder);
  readonly ref = inject(MatDialogRef<FarmFormDialogComponent>);
  readonly ufs = BRAZILIAN_UFS;

  form = this.fb.group({
    name:        ['', [Validators.required, Validators.maxLength(200)]],
    totalAreaHa: [null as number | null, [Validators.required, Validators.min(0.1)]],
    uf:          ['', [Validators.required]],
    location:    ['']
  });

  submit() {
    if (this.form.invalid) return;
    const { name, totalAreaHa, uf, location } = this.form.value;
    this.ref.close({ name: name!, totalAreaHa: totalAreaHa!, uf: uf!, location: location ?? undefined });
  }
}
