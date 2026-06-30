import { Component, OnInit, inject, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { MatCardModule } from '@angular/material/card';
import { MatTableModule } from '@angular/material/table';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatChipsModule } from '@angular/material/chips';
import { MatSnackBarModule, MatSnackBar } from '@angular/material/snack-bar';
import { MatDialog, MatDialogModule } from '@angular/material/dialog';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatTooltipModule } from '@angular/material/tooltip';
import { CropService } from '../../../core/services/crop.service';
import { Crop } from '../../../core/models/crop.model';
import { ImportResultDialogComponent } from './import-result-dialog/import-result-dialog.component';
import { CropFormDialogComponent } from './crop-form-dialog/crop-form-dialog.component';
import { CropDeleteDialogComponent } from './crop-delete-dialog/crop-delete-dialog.component';
import { AppToolbarComponent } from '../../../shared/components/app-toolbar/app-toolbar.component';

@Component({
  selector: 'app-crops-list',
  imports: [
    RouterLink,
    MatCardModule, MatTableModule, MatButtonModule, MatIconModule,
    MatChipsModule, MatSnackBarModule, MatDialogModule,
    MatProgressSpinnerModule, MatTooltipModule,
    AppToolbarComponent,
  ],
  templateUrl: './crops-list.component.html',
  styleUrl: './crops-list.component.scss'
})
export class CropsListComponent implements OnInit {
  private cropService = inject(CropService);
  private snack  = inject(MatSnackBar);
  private dialog = inject(MatDialog);

  crops     = signal<Crop[]>([]);
  importing = signal(false);
  columns   = ['code', 'name', 'description', 'actions'];


  ngOnInit() {
    this.cropService.getAll(false).subscribe(c => this.crops.set(c));
  }

  openForm() {
    this.dialog.open(CropFormDialogComponent, { width: '460px' })
      .afterClosed()
      .subscribe(data => {
        if (!data) return;
        this.cropService.create(data).subscribe(crop => {
          this.crops.update(list => [...list, crop]);
          this.snack.open('Cultura criada!', 'OK', { duration: 3000 });
        });
      });
  }

  onFileSelected(event: Event) {
    const file = (event.target as HTMLInputElement).files?.[0];
    if (!file) return;
    (event.target as HTMLInputElement).value = '';

    this.importing.set(true);
    this.cropService.importFromExcel(file).subscribe({
      next: result => {
        this.importing.set(false);
        this.cropService.getAll(false).subscribe(c => this.crops.set(c));
        this.dialog.open(ImportResultDialogComponent, { data: result, minWidth: 400 });
      },
      error: () => {
        this.importing.set(false);
        this.snack.open('Erro ao importar planilha.', 'OK', { duration: 4000 });
      }
    });
  }

  deleteCrop(crop: Crop) {
    this.dialog.open(CropDeleteDialogComponent, {
      data: { cropName: crop.name, cropCode: crop.code }
    }).afterClosed().subscribe(confirmed => {
      if (!confirmed) return;
      this.cropService.delete(crop.id).subscribe(() => {
        this.crops.update(list => list.filter(c => c.id !== crop.id));
        this.snack.open(`Cultura "${crop.name}" excluída.`, 'OK', { duration: 3000 });
      });
    });
  }

  downloadTemplate() {
    this.cropService.downloadImportTemplate().subscribe(blob => {
      const url = URL.createObjectURL(blob);
      const a = document.createElement('a');
      a.href = url;
      a.download = 'template_culturas.xlsx';
      a.click();
      URL.revokeObjectURL(url);
    });
  }
}
