import { Component, OnInit } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { Router } from '@angular/router';

interface Producto {
  idProducto: number,
  nombre:string,
  clave: string,
  cantidad: number,
  eliminado: boolean
}

@Component({
  selector: 'app-productos',
  templateUrl: './productos.component.html',
  styleUrls: ['./productos.component.css']
})

export class ProductosComponent implements OnInit {
  productos: Producto[] = [];
  inserProdForm: FormGroup;
  mostrarModal = false;

  IdRol = Number(localStorage.getItem('IdRol'));
  constructor(private http: HttpClient, private fb: FormBuilder, private router: Router) {
    this.inserProdForm = this.fb.group({
      nombre: ['', Validators.required],
      clave: ['', Validators.required],
      cantidad: [ , Validators.required]
    });
  }

  obtenerProductos(): void {
    if (this.IdRol == 2) {
      this.http.get<Producto[]>('https://localhost:7087/Productos/buscarAll').subscribe(
        (response) => {
          console.log('Respuesta del servidor:', response);
          this.productos = response;
        },
        (error) => {
          console.error('Error al iniciar sesión:', error);
        }
      );
    } else {
      alert('No tienes permiso para consultar productos')
      this.router.navigate(['/dashboard']);
    }
    
  }

  insertaProducto(): void {
    const nuevoProducto: Producto = {
      ...this.inserProdForm.value,
      eliminado: false  
    };
    if (this.IdRol == 2) {
      this.http.post<Producto>('https://localhost:7087/Productos', nuevoProducto).subscribe(
        (response) => {
          console.log('Respuesta del servidor:', response);
          alert('Producto insertado');
          this.productos.push(response);
          this.mostrarModal = false;
        },
        (error) => {
          console.error('Error al iniciar sesión:', error);
        }
      );
    } else {
      alert('No tiene permisos para insertar productos');
      this.router.navigate(['/productos']);
    }
  }


  
  ngOnInit(): void
  {
    this.obtenerProductos();
  }
}
