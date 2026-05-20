import { Component, Input } from '@angular/core';
import { NgClass } from '@angular/common';

@Component({
  selector: 'app-alert',
  standalone: true,
  imports: [NgClass],
  template: `<div class="alert" [ngClass]="type">{{ message }}</div>`,
  styles: [`
    .alert { padding: .75rem 1rem; border-radius: 6px; margin: .5rem 0; }
    .info { background: #e8f4fd; color: #0b5394; }
    .error { background: #fde8e8; color: #9b1c1c; }
  `]
})
export class AlertComponent {
  @Input() message = '';
  @Input() type: 'info' | 'error' = 'info';
}
