import { Component, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { Catalogos } from '../../core/catalogos';
import { UsuarioService } from '../../core/usuario.service';

/** CU 1: iniciar sesión. Mientras Seguridad no esté conectado, se elige el nombre, el rol y el personalUuid. */
@Component({
  selector: 'app-login',
  imports: [FormsModule],
  templateUrl: './login.component.html',
  styleUrl: './login.component.css'
})
export class LoginComponent {
  private readonly usuarios = inject(UsuarioService);
  private readonly router = inject(Router);

  protected readonly roles = Catalogos.roles;
  protected forma = { nombre: '', rol: 'HOS_ENFERMERO', personalUuid: crypto.randomUUID() };

  protected entrar(): void {
    if (!this.forma.nombre.trim()) return;
    this.usuarios.iniciar({ ...this.forma, nombre: this.forma.nombre.trim() });
    this.router.navigate(['/tablero']);
  }
}
