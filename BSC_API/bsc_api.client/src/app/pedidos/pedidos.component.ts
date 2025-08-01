
import { Component, OnInit } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { Router } from '@angular/router';

interface Pedidos {
  noPedido: number,
  usuario: string,
  cliente: string,
  producto: string,
  clave: string,
  cantidad: number,
  fecha: Date
}

@Component({
  selector: 'app-Pedidos',
  templateUrl: './Pedidos.component.html',
  styleUrls: ['./Pedidos.component.css']
})
export class PedidosComponent implements OnInit {
  Pedidos: Pedidos[] = [];
  inserProdForm: FormGroup;
  mostrarModal = false;
  mostrarBoton = false;
  IdRol = Number(localStorage.getItem('IdRol'));
  IdUsuarioMov = Number(localStorage.getItem('IdLogin'));

  constructor(private http: HttpClient, private fb: FormBuilder, private router: Router) {
    this.inserProdForm = this.fb.group({
      "cantidad": [, Validators.required],
      "idUsuarioMov": [this.IdUsuarioMov, Validators.required],
      "cliente": ['', Validators.required], 
      "idProducto": [, Validators.required]
    });
  }

  obtenerPedidos(): void {
    if (this.IdRol == 2 || this.IdRol == 3) { 
      this.http.get<Pedidos[]>('https://localhost:7087/Pedido/ListarPedidos').subscribe(
        (response) => {
          console.log('Respuesta del servidor:', response);
          this.Pedidos = response;
          this.mostrarBoton = this.IdRol == 3 ? true : false;
        },
        (error) => {
          console.error('Error al obtener Pedidos:', error);
        }
      );
    } else {
      alert('No tienes permiso para consultar Pedidos')
      this.router.navigate(['/dashboard']);
    }
  }

  insertarPerdido(): void {
    const nuevoPedido: Pedidos = {
      ...this.inserProdForm.value
    };
    if (this.IdRol == 3) { 
      this.http.post('https://localhost:7087/Pedido', nuevoPedido, {
        observe: 'response'
      }).subscribe(
        (response) => {
            if (response.status == 200) {
              console.log('Respuesta del servidor:', response);
              alert('Pedido insertado');
              this.router.navigate(['/pedidos']);
            }
            else {
              console.log('Respuesta:', response)
              alert('Error al insertar');
            }
          this.mostrarModal = false;
        },
        (error) => {
          alert('Error al insertar ' + error.error);
          console.error('Error al iniciar sesión:', error);
        }
      );
    } else {
      alert('No tiene permisos para insertar Pedidos');
      this.router.navigate(['/Pedidos']);
    }
  }

  ngOnInit(): void {
    this.obtenerPedidos();
  }
}
