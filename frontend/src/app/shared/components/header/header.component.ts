import { Component, EventEmitter, Input, Output } from '@angular/core';

@Component({
  selector: 'app-header',
  standalone: true,
  templateUrl: './header.component.html',
  styleUrl: './header.component.scss'
})
export class HeaderComponent {
  @Input() subtitle = 'Consulta e atualização de dívidas por CPF';
  @Input() username = 'admin';
  @Input() showLogout = true;
  @Output() logout = new EventEmitter<void>();
}
