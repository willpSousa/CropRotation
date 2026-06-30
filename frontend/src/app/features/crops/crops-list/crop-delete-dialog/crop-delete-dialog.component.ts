import { Component, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MAT_DIALOG_DATA, MatDialogModule, MatDialogRef } from '@angular/material/dialog';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatIconModule } from '@angular/material/icon';

export interface CropDeleteDialogData {
  cropName: string;
  cropCode: string;
}

@Component({
  selector: 'app-crop-delete-dialog',
  imports: [
    FormsModule,
    MatDialogModule, MatButtonModule,
    MatFormFieldModule, MatInputModule, MatIconModule
  ],
  templateUrl: './crop-delete-dialog.component.html',
  styleUrl: './crop-delete-dialog.component.scss'
})
export class CropDeleteDialogComponent {
  readonly ref  = inject(MatDialogRef<CropDeleteDialogComponent>);
  readonly data = inject<CropDeleteDialogData>(MAT_DIALOG_DATA);

  typed = signal('');
}
