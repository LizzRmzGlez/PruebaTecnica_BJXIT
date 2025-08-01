
import { Component, OnInit } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { AbstractControl, ValidationErrors } from '@angular/forms';


interface Usuarios {
  IdLogin: number,
  Nombre: string,
  Correo: string,
  Contrasena: string,
  IdRol: number,
  eliminado?: boolean,
  bloqueado?: boolean
}
function contrasenaValidator(control: AbstractControl): ValidationErrors | null {
  const value = control.value || '';
  const tieneLetra = /[a-zA-Z]/.test(value);
  const tieneNumero = /[0-9]/.test(value);
  const esValida = tieneLetra && tieneNumero && value.length >= 8;

  return esValida ? null : { contraseñaInvalida: true };
}


@Component({
  selector: 'app-usuarios',
  templateUrl: './usuarios.component.html',
  styleUrls: ['./usuarios.component.css']
})
export class UsuariosComponent implements OnInit { 
  usuarios: Usuarios[] = [];
  inserProdForm: FormGroup;
  mostrarModal = false;
  IdRol = Number(localStorage.getItem('IdRol'));

  constructor(private http: HttpClient, private fb: FormBuilder, private router: Router) {
    this.inserProdForm = this.fb.group({
      nombre: ['', Validators.required],
      correo: ['', Validators.required],
      contrasena: ['', [Validators.required, contrasenaValidator]],
      idRol: [ null, Validators.required]
    });
  }

  obtenerUsuarios(): void {
    if (this.IdRol == 1) { 
      this.http.get<Usuarios[]>('https://localhost:7087/Logins').subscribe(
        (response) => {
          console.log('Respuesta del servidor:', response);
          this.usuarios = response;
          this.router.navigate(['/usuarios']);
        },
        (error) => {
          console.error('Error al obtener Usuarios:', error);
        }
      );
    } else {
      alert('No tienes permiso para consultar Usuarios')
      this.router.navigate(['/dashboard']);
    }
  }

  insertaUsuario(): void {
    const nuevoUsuario: Usuarios = {
      ...this.inserProdForm.value
    };
    if (this.IdRol == 1) {
      this.http.post('https://localhost:7087/Logins/insertar', nuevoUsuario, { responseType:'text' }).subscribe(
        (response) => {
          console.log('Respuesta del servidor:', response);
          alert('Usuario insertado');
          this.mostrarModal = false;
          this.router.navigate(['/usuarios']);
        },
        (error) => {
          console.error('Error al insertar usuario:', error);
        }
      );
    } else {
      alert('No tiene permisos para insertar Usuarios');
      this.router.navigate(['/usuarios']);
    }
  }

  ngOnInit(): void {
    this.obtenerUsuarios();
  }
}
