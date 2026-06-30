import { Component, inject } from '@angular/core';
import { MAT_DIALOG_DATA, MatDialogModule, MatDialogRef } from '@angular/material/dialog';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatListModule } from '@angular/material/list';
import { ImportCropsResult } from '../../../../core/models/crop.model';

@Component({
  selector: 'app-import-result-dialog',
  imports: [MatDialogModule, MatButtonModule, MatIconModule, MatListModule],
  templateUrl: './import-result-dialog.component.html',
  styleUrl: './import-result-dialog.component.scss'
})
export class ImportResultDialogComponent {
  data     = inject<ImportCropsResult>(MAT_DIALOG_DATA);
  dialogRef = inject(MatDialogRef<ImportResultDialogComponent>);
}
