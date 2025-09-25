import { Component, OnInit } from "@angular/core";
import { ProductoService } from "../services/producto.service";
import { CommonModule } from "@angular/common";
import { UsuarioApiService } from "../services/usuarioApi.service";
import { AuthAPI } from "../modelos/authAPI";
import { environment } from "../../environments/environment";

@Component({
  standalone: true,
  imports: [CommonModule],
  selector: 'app-Productos-component',
  templateUrl: './Productos.component.html'

})
export class ProductoComponent implements OnInit {

  public listaProductos!: any[];
  usuarioAPI: AuthAPI;
  constructor(private servicioProducto: ProductoService, private servicioLogin:UsuarioApiService) {
    this.usuarioAPI = {
      email: environment.usuarioAPI,
      password: environment.passAPI
    }
  }

  ngOnInit(): void {
    this.dameProductos();
    if (sessionStorage.getItem('token') == null) {
      this.servicioLogin.loginAPI(this.usuarioAPI).subscribe(res => {
        if (res.Error != null && res.Error != '')
          console.log("error al obtener token")
      })
    }
  }

  dameProductos() {
    this.servicioProducto.dameProductos().subscribe(res => {
      this.listaProductos = res.objetoGenerico;
      console.log(res);
    });
  }
}
