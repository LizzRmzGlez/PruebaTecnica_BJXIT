import { Component } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { Router } from '@angular/router';

interface IniciarSesion {
  IdLogin: number,
  Nombre: string,
  Correo: string,
  Contrasena: string,
  IdRol: number,
  Eliminado: boolean,
  Bloqueado: boolean
}


@Component({
  selector: 'app-login',
  templateUrl: './login.component.html',
  styleUrl: './login.component.css'
})
export class LoginComponent {
  loginForm: FormGroup;
  title = 'bsc_api.client';

  constructor(private http: HttpClient, private fb: FormBuilder, private router: Router) {
    this.loginForm = this.fb.group({
      correo: ['', Validators.required],
      contrasena: ['', Validators.required]
    });
  }
  handleSubmit() {
    if (this.loginForm.valid) {
      const datos = this.loginForm.value;
      this.http.post < IniciarSesion[]>('https://localhost:7087/Logins/iniciaSesion', datos).subscribe(
        (response ) => {
          console.log('Respuesta del servidor:', response);
          if (response && response.length > 0) {
            const idRol = response[0].IdRol;
            const idUsuario = response[0].IdLogin;
            console.log('id de rol', idRol);
            localStorage.setItem('IdRol', idRol.toString());
            localStorage.setItem('IdLogin', idUsuario.toString());
            this.router.navigate(['/dashboard']);
          } else {
            console.warn('La respuesta está vacía o no contiene datos válidos');
          }
        },
        (error) => {
          console.error('Error al iniciar sesión:', error);
        }
      );
    } else {
      console.warn('Formulario inválido');
    }
  }
}
