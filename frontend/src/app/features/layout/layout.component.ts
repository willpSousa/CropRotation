import { AfterViewInit, Component, ViewChild, inject } from '@angular/core';
import { MatListModule } from '@angular/material/list';
import { MatSidenav, MatSidenavModule } from '@angular/material/sidenav';
import { MatIconModule } from '@angular/material/icon';
import { RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { AuthService } from '../../core/services/auth.service';
import { SidenavService } from '../../core/services/sidenav.service';

@Component({
  selector: 'app-root',
  templateUrl: './layout.component.html',
  styleUrl: './layout.component.scss',
  imports: [
    RouterOutlet, RouterLink, RouterLinkActive,
    MatSidenavModule, MatListModule, MatIconModule,
  ],
})
export class LayoutComponent implements AfterViewInit {
  @ViewChild('sidenav') private sidenav!: MatSidenav;

  protected auth = inject(AuthService);
  private sidenavService = inject(SidenavService);

  ngAfterViewInit() {
    this.sidenavService.toggle$.subscribe(() => this.sidenav.toggle());
  }
}
