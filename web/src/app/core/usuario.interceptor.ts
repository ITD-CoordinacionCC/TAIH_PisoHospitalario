import { HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { UsuarioService } from './usuario.service';

/** Agrega X-Personal-Uuid para que la API sepa quién hace cada registro. */
export const usuarioInterceptor: HttpInterceptorFn = (req, next) => {
  const usuario = inject(UsuarioService).usuario();
  return next(usuario ? req.clone({ setHeaders: { 'X-Personal-Uuid': usuario.personalUuid } }) : req);
};
