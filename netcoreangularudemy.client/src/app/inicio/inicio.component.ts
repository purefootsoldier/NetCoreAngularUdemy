import { Component } from '@angular/core';
import { Router } from '@angular/router'
import { ClienteComponent } from '../cliente/cliente.component';
import { CommonModule } from '@angular/common';
import { ClienteService } from '../services/cliente.service';
import { Cliente } from '../modelos/cliente';
@Component({
  standalone: true,
  imports: [CommonModule, ClienteComponent],
  selector: 'app-inicio-component',
  templateUrl: './inicio.component.html'
})
export class InicioComponent {

  cliente: Cliente;
  logado: boolean;
  constructor(private router: Router, public servicioCliente: ClienteService) {
    this.servicioCliente.cliente.subscribe(res => {
      this.cliente = res;
      if (this.cliente == null || typeof this.cliente.email == "undefined")
        this.logado = false;
      else
        this.logado = true;
    })
}
  public libreria = "Libreria pepito";

  public Navegar() {
    this.router.navigate(['/login'])
  }

  cierreSesion() {
    this.servicioCliente.logout();
    this.router.navigate(['/login']);
    this.logado = false
  }
}
