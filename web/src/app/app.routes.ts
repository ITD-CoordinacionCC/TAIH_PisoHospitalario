import { Routes } from '@angular/router';
import { sesionGuard } from './core/sesion.guard';
import { LoginComponent } from './pages/login/login.component';
import { TableroComponent } from './pages/tablero/tablero.component';
import { CamasComponent } from './pages/camas/camas.component';
import { SolicitudesComponent } from './pages/solicitudes/solicitudes.component';
import { PacientesComponent } from './pages/pacientes/pacientes.component';
import { PacienteComponent } from './pages/paciente/paciente.component';
import { HistorialComponent } from './pages/paciente/historial/historial.component';
import { IndicacionesComponent } from './pages/paciente/indicaciones/indicaciones.component';
import { SignosComponent } from './pages/paciente/signos/signos.component';
import { MedicamentosComponent } from './pages/paciente/medicamentos/medicamentos.component';
import { CuidadosComponent } from './pages/paciente/cuidados/cuidados.component';
import { PedidosModulosComponent } from './pages/paciente/pedidos-modulos/pedidos-modulos.component';
import { EgresoComponent } from './pages/paciente/egreso/egreso.component';
import { MedicacionComponent } from './pages/medicacion/medicacion.component';
import { AgendaComponent } from './pages/agenda/agenda.component';
import { PedidosComponent } from './pages/pedidos/pedidos.component';
import { TurnosComponent } from './pages/turnos/turnos.component';

export const routes: Routes = [
  { path: 'login', component: LoginComponent, title: 'Iniciar sesión · Piso' },
  {
    path: '',
    canActivate: [sesionGuard],
    children: [
      { path: '', pathMatch: 'full', redirectTo: 'tablero' },
      { path: 'tablero', component: TableroComponent, title: 'Tablero · Piso' },
      { path: 'camas', component: CamasComponent, title: 'Camas · Piso' },
      { path: 'solicitudes', component: SolicitudesComponent, title: 'Solicitudes de cama · Piso' },
      { path: 'pacientes', component: PacientesComponent, title: 'Pacientes · Piso' },
      {
        path: 'pacientes/:folio',
        component: PacienteComponent,
        title: 'Paciente · Piso',
        children: [
          { path: '', pathMatch: 'full', redirectTo: 'historial' },
          { path: 'historial', component: HistorialComponent },
          { path: 'indicaciones', component: IndicacionesComponent },
          { path: 'signos', component: SignosComponent },
          { path: 'medicamentos', component: MedicamentosComponent },
          { path: 'cuidados', component: CuidadosComponent },
          { path: 'pedidos-modulos', component: PedidosModulosComponent },
          { path: 'egreso', component: EgresoComponent }
        ]
      },
      { path: 'medicacion', component: MedicacionComponent, title: 'Medicación · Piso' },
      { path: 'agenda', component: AgendaComponent, title: 'Agenda médica · Piso' },
      { path: 'pedidos', component: PedidosComponent, title: 'Pedidos a módulos · Piso' },
      { path: 'turnos', component: TurnosComponent, title: 'Turnos · Piso' }
    ]
  },
  { path: '**', redirectTo: '' }
];
