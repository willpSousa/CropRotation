import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatCardModule } from '@angular/material/card';
import { MatTableModule } from '@angular/material/table';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatDialogModule, MatDialog } from '@angular/material/dialog';
import { MatSnackBarModule, MatSnackBar } from '@angular/material/snack-bar';
import { FarmService } from '../../../core/services/farm.service';
import { Farm } from '../../../core/models/farm.model';
import { FarmFormDialogComponent } from './farm-form-dialog/farm-form-dialog.component';
import { ConfirmDialogComponent } from '../../../shared/components/confirm-dialog/confirm-dialog.component';
import { AppToolbarComponent } from '../../../shared/components/app-toolbar/app-toolbar.component';

@Component({
  selector: 'app-farms-list',
  imports: [
    CommonModule,
    MatCardModule, MatTableModule, MatButtonModule, MatIconModule,
    MatDialogModule, MatSnackBarModule,
    AppToolbarComponent,
  ],
  templateUrl: './farms-list.component.html',
  styleUrl: './farms-list.component.scss'
})
export class FarmsListComponent implements OnInit {
  private farmService = inject(FarmService);
  private dialog = inject(MatDialog);
  private snack  = inject(MatSnackBar);

  farms   = signal<Farm[]>([]);
  columns = ['name', 'area', 'uf', 'location', 'actions'];

  ngOnInit() {
    this.farmService.getAll().subscribe(f => this.farms.set(f));
  }

  openForm() {
    this.dialog.open(FarmFormDialogComponent, { width: '520px' })
      .afterClosed()
      .subscribe(data => {
        if (!data) return;
        this.farmService.create(data).subscribe(farm => {
          this.farms.update(list => [...list, farm]);
          this.snack.open('Fazenda criada!', 'OK', { duration: 3000 });
        });
      });
  }

  delete(farm: Farm) {
    this.dialog.open(ConfirmDialogComponent, {
      data: { title: 'Excluir fazenda', message: `Deseja excluir a fazenda "${farm.name}"? Esta ação não pode ser desfeita.` },
      width: '400px'
    }).afterClosed().subscribe(confirmed => {
      if (!confirmed) return;
      this.farmService.delete(farm.id).subscribe(() => {
        this.farms.update(list => list.filter(f => f.id !== farm.id));
        this.snack.open('Fazenda excluída.', 'OK', { duration: 3000 });
      });
    });
  }
}
