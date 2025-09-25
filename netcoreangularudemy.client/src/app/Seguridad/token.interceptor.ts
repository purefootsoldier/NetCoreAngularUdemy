import { HttpEvent, HttpHandler, HttpInterceptor, HttpRequest } from "@angular/common/http";
import { Injectable } from "@angular/core";
import { Observable } from "rxjs";
import { UsuarioApiService } from "../services/usuarioApi.service";

@Injectable()
export class TokenInterceptor implements HttpInterceptor {
  constructor(private usuarioAPIService: UsuarioApiService) {

  }

  intercept(peticion: HttpRequest<any>, next: HttpHandler): Observable<HttpEvent<any>> {
    const token = this.usuarioAPIService.tokenAPI;

    // Asegúrate de que el token no sea nulo o 'undefined'
    if (token && token !== '{}' && token !== 'undefined') {
      console.log('Token enviado en el encabezado:', token); // Debug
      peticion = peticion.clone({
        setHeaders: {
          Authorization: `Bearer ${token}`,
          'Content-Type': 'application/json'
        }
      });
    } else {
      console.warn('No se encontró un token válido');
    }

    return next.handle(peticion);
  }
}
