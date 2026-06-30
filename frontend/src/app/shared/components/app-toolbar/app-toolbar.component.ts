import { Component, Input, inject } from '@angular/core';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatMenuModule } from '@angular/material/menu';
import { MatDividerModule } from '@angular/material/divider';
import { CoreToolbarComponent } from '../core-toolbar/core-toolbar.component';
import { AuthService } from '../../../core/services/auth.service';
import { SidenavService } from '../../../core/services/sidenav.service';

@Component({
  selector: 'app-toolbar',
  imports: [CoreToolbarComponent, MatButtonModule, MatIconModule, MatMenuModule, MatDividerModule],
  templateUrl: './app-toolbar.component.html',
  styleUrl: './app-toolbar.component.scss',
})
export class AppToolbarComponent {
  @Input() title = '';
  protected auth = inject(AuthService);
  private sidenav = inject(SidenavService);

  protected toggle() { this.sidenav.toggle(); }
}
