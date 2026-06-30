import { Component, inject } from '@angular/core';
import { ReactiveFormsModule, FormBuilder, Validators } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatDialogModule, MatDialogRef } from '@angular/material/dialog';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';

@Component({
  selector: 'app-crop-form-dialog',
  imports: [
    ReactiveFormsModule,
    MatDialogModule, MatButtonModule,
    MatFormFieldModule, MatInputModule
  ],
  templateUrl: './crop-form-dialog.component.html',
  styleUrl: './crop-form-dialog.component.scss'
})
export class CropFormDialogComponent {
  private fb = inject(FormBuilder);
  readonly ref = inject(MatDialogRef<CropFormDialogComponent>);

  form = this.fb.group({
    name:        ['', [Validators.required, Validators.maxLength(200)]],
    code:        ['', [Validators.required, Validators.maxLength(10)]],
    description: ['']
  });

  submit() {
    if (this.form.invalid) return;
    const { name, code, description } = this.form.value;
    this.ref.close({ name: name!, code: code!, description: description ?? undefined });
  }
}
