import { CommonModule } from '@angular/common';
import { Component, Input, OnInit, TemplateRef, ViewChild } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { Cliente } from '../modelos/cliente';
import { ClienteService } from '../services/cliente.service';
import { AbstractControl, FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { NgbModal } from '@ng-bootstrap/ng-bootstrap';
import { UsuarioApiService } from '../services/usuarioApi.service';
import { AuthAPI } from '../modelos/authAPI';
import { environment } from '../../environments/environment';

@Component({
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  selector: 'app-cliente-component',
  templateUrl: './cliente.component.html'
})


export class ClienteComponent implements OnInit {
  altaForm: FormGroup;
  enviado = false;
  resultadoPeticion: string;
  @ViewChild("myModalInfo", { static: false }) myModalInfo: TemplateRef<any>;
  usuarioAPI: AuthAPI;
  constructor(private servicioCliente: ClienteService, private formBuilder: FormBuilder,
    private modalService: NgbModal, private servicioLogin: UsuarioApiService) {
    this.usuarioAPI = {
      email: environment.usuarioAPI,
      password: environment.usuarioAPI
    }
  }

  ngOnInit(): void {
    this.altaForm = this.formBuilder.group({
      nombre: ['', Validators.required],
      email: ['', [Validators.required, Validators.email]],
      pass: ['', Validators.required]
    })

    if (sessionStorage.getItem('token') == null) {
      this.servicioLogin.loginAPI(this.usuarioAPI).subscribe(res => {
        if (res.Error != null && res.Error != '')
          console.log("error al ontener token")
      })
    }
  }

  get f(): { [key: string]: AbstractControl } {
    return this.altaForm.controls;
  }


  public Alta() {
    this.enviado = true;
    if (this.altaForm.invalid) {
      console.log("Invalido");
      return;
    }

    console.log("valido");

    let cliente: Cliente =
    {
      nombre: this.altaForm.controls['nombre'].value,
      email: this.altaForm.controls['email'].value,
      pass: this.altaForm.controls['pass'].value
    };

    this.servicioCliente.agregarCliente(cliente).subscribe(res => {
      if (res.Error != null && res.Error != '')
        this.resultadoPeticion = res.Texto;
      else
        this.resultadoPeticion = "Cliente dado de alta correctamente.Inicie sesión";

      this.modalService.open(this.myModalInfo);
    });



  }
}
