import { Component, Input } from '@angular/core';
import { MatToolbarModule } from '@angular/material/toolbar';

@Component({
  selector: 'core-toolbar',
  imports: [MatToolbarModule],
  templateUrl: './core-toolbar.component.html',
  styleUrl: './core-toolbar.component.scss',
})
export class CoreToolbarComponent {
  @Input() title = '';
}
