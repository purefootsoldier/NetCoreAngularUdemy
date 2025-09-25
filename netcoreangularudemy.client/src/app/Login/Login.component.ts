import { Component, OnInit, TemplateRef, ViewChild } from "@angular/core";
import { ClienteService } from "../services/cliente.service";
import { UsuarioApiService } from "../services/usuarioApi.service";
import { AuthAPI } from "../modelos/authAPI";
import { environment } from "../../environments/environment";
import { AbstractControl, FormBuilder, FormGroup, ReactiveFormsModule, Validators } from "@angular/forms";
import { UsuarioAPI } from "../modelos/usuarioAPI";
import { NgbModal } from "@ng-bootstrap/ng-bootstrap";
import { Cliente } from "../modelos/cliente";
import { CommonModule } from "@angular/common";
import { Router } from "@angular/router";
import { catchError, throwError } from "rxjs";

@Component({
  standalone: true,
  selector: 'app-Login-component',
  templateUrl: './Login.component.html',
  imports: [ReactiveFormsModule, CommonModule],
  
})

export class LoginComponent implements OnInit {
  usuarioAPI: AuthAPI;
  loginForm: FormGroup;
  enviado = false;
  resultadoPeticion: string;
  @ViewChild("myModalInfo", { static: false }) myModalInfo: TemplateRef<any>;

  constructor(private servicioLogin: UsuarioApiService, private formBuilder: FormBuilder,
    private modalService: NgbModal, private servicioCliente: ClienteService, private router: Router) {
    this.usuarioAPI =
    {
      email: environment.usuarioAPI,
      password: environment.passAPI
    }
  }

  ngOnInit() {

    this.loginForm = this.formBuilder.group({
      email: ['', [Validators.required, Validators.email]],
      pass: ['', Validators.required]
    })

    //Login API
    if (sessionStorage.getItem('token') == null) {
      this.servicioLogin.loginAPI(this.usuarioAPI).subscribe(res => {
        if (res.Error != null && res.Error != '')
          this.resultadoPeticion = res.Texto;
      })
    }
  }

  get f(): { [key: string]: AbstractControl } {
    return this.loginForm.controls;
  }

  Login() {
    this.enviado = true;
    if (this.loginForm.invalid) {
      console.log("Invalido");
      return;
    }

    let cliente: Cliente =
    {
      email: this.loginForm.controls['email'].value,
      pass: this.loginForm.controls['pass'].value
    };

    this.servicioCliente.loginCliente(cliente).subscribe(
      res => {
        if (res.Error != null && res.Error != '') {
          this.resultadoPeticion = res.Texto;
          this.modalService.open(this.myModalInfo);
        }
        else
          this.router.navigate(['/productos']);

      }),
      catchError(err => {
        console.error('Error en la petición:', err);
        return throwError(() => new Error('Error en la petición al servidor'));
      })

  }

}
