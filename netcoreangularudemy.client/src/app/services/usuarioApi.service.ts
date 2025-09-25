import { HttpClient } from "@angular/common/http";
import { Injectable } from "@angular/core";
import { BehaviorSubject, Observable, map } from "rxjs";
import { AuthAPI } from "../modelos/authAPI";
import { Resultado } from "../modelos/resultado";
import { UsuarioAPI } from "../modelos/usuarioAPI";
@Injectable(
  {
    providedIn: 'root'
  })

export class UsuarioApiService {
  url: string = 'https://localhost:7008/API/UsuarioAPI/';
  private tokenAPISubject: BehaviorSubject<string>

  public get tokenAPI(): string {
    return this.tokenAPISubject.value;
  }


  constructor(private peticion: HttpClient) {

    this.tokenAPISubject = new BehaviorSubject(JSON.parse(sessionStorage.getItem('token') || '{}'));
  }

  loginAPI(autenticacion: AuthAPI): Observable<Resultado> {

    return this.peticion.post<Resultado>(this.url, autenticacion).pipe(
      map(result => {
        if (result.Error == null || result.Error == '') {
          const token: string = (result.objetoGenerico as UsuarioAPI).token;
          localStorage.setItem('token', JSON.stringify(token));
          this.tokenAPISubject.next(token)
        }
        return result;
      })
    );
  }


}
