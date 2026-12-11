import { Component, inject } from '@angular/core';
import { Router, RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { NotificacionService } from './core/notificacion.service';
import { UsuarioService } from './core/usuario.service';
import { Catalogos } from './core/catalogos';

@Component({
  selector: 'app-root',
  imports: [RouterOutlet, RouterLink, RouterLinkActive],
  templateUrl: './app.component.html',
  styleUrl: './app.component.css'
})
export class AppComponent {
  protected readonly usuarios = inject(UsuarioService);
  protected readonly notificacion = inject(NotificacionService);
  private readonly router = inject(Router);

  protected readonly menu = [
    { ruta: '/tablero', texto: 'Tablero', icono: '▦' },
    { ruta: '/camas', texto: 'Camas', icono: '🛏' },
    { ruta: '/solicitudes', texto: 'Solicitudes de cama', icono: '📥' },
    { ruta: '/pacientes', texto: 'Pacientes', icono: '👤' },
    { ruta: '/medicacion', texto: 'Medicación', icono: '💊' },
    { ruta: '/agenda', texto: 'Agenda médica', icono: '📅' },
    { ruta: '/pedidos', texto: 'Pedidos a módulos', icono: '📦' },
    { ruta: '/turnos', texto: 'Turnos', icono: '🔁' }
  ];

  protected nombreRol(rol: string): string {
    return Catalogos.roles.find((r) => r.valor === rol)?.nombre ?? rol;
  }

  protected salir(): void {
    this.usuarios.cerrar();
    this.router.navigate(['/login']);
  }
}
