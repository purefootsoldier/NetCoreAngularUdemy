import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { InicioComponent } from './inicio/inicio.component';
import { ClienteComponent } from './cliente/cliente.component';
import { ProductoComponent } from './Productos/Productos.component';
import { LoginComponent } from './Login/Login.component';
import { AutenticacionGuard } from './Seguridad/autenticacion.guard';

const routes: Routes = [
  { path: '', component: InicioComponent },
  { path: 'cliente', component: ClienteComponent },
  { path: 'login', component: LoginComponent },
  { path: 'productos', component: ProductoComponent, canActivate: [AutenticacionGuard] }];
@NgModule({
  imports: [RouterModule.forRoot(routes)],
  exports: [RouterModule]
})
export class AppRoutingModule {
  }
