import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { UsuarioService } from './usuario.service';

/** Sin sesión, manda a la pantalla de inicio de sesión. */
export const sesionGuard: CanActivateFn = () =>
  inject(UsuarioService).conSesion() ? true : inject(Router).createUrlTree(['/login']);
